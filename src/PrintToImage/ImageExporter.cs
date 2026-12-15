using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Graphics.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;
using Windows.UI;
using PrintToImage.Shared;

namespace PrintToImage
{
    internal static class ImageExporter
    {
        internal static async Task ExportAsync(PdfDocument document, StorageFolder folder, string name,
            string extension, int dpi, IProgress<int> progress, CancellationToken cancellation)
        {
            if (extension != "png" && extension != "jpg") throw new ArgumentException("Unsupported output format.");
            for (uint i = 0; i < document.PageCount; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                using (var page = document.GetPage(i))
                using (var rendered = new InMemoryRandomAccessStream())
                {
                    var size = OutputRules.Pixels(page.Size.Width, page.Size.Height, dpi);
                    await page.RenderToStreamAsync(rendered, new PdfPageRenderOptions
                    {
                        DestinationWidth = size.Item1, DestinationHeight = size.Item2,
                        BackgroundColor = Colors.White
                    }).AsTask(cancellation);
                    rendered.Seek(0);
                    var decoder = await BitmapDecoder.CreateAsync(rendered);
                    var pixels = await decoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore,
                        new BitmapTransform(), ExifOrientationMode.IgnoreExifOrientation, ColorManagementMode.DoNotColorManage);
                    cancellation.ThrowIfCancellationRequested();
                    string fileName = document.PageCount == 1 ? name + "." + extension : name + "-" + (i + 1).ToString("D3") + "." + extension;
                    var file = await folder.CreateFileAsync(fileName, CreationCollisionOption.FailIfExists);
                    using (var stream = await file.OpenAsync(FileAccessMode.ReadWrite))
                    {
                        var properties = new BitmapPropertySet();
                        if (extension == "jpg") properties.Add("ImageQuality", new BitmapTypedValue(0.92f, Windows.Foundation.PropertyType.Single));
                        var encoder = await BitmapEncoder.CreateAsync(extension == "png" ? BitmapEncoder.PngEncoderId : BitmapEncoder.JpegEncoderId, stream, properties);
                        encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore,
                            decoder.PixelWidth, decoder.PixelHeight, dpi, dpi, pixels.DetachPixelData());
                        await encoder.FlushAsync().AsTask(cancellation);
                    }
                }
                progress.Report((int)((i + 1) * 100 / document.PageCount));
            }
            cancellation.ThrowIfCancellationRequested();
        }
    }
}
