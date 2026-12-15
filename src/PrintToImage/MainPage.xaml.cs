using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Data.Pdf;
using Windows.Graphics.Printing.Workflow;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using PrintToImage.Shared;

namespace PrintToImage
{
    public sealed partial class MainPage : Page
    {
        private PrintWorkflowJobUISession session;
        private Deferral deferral;
        private StorageFolder job;
        private PdfDocument document;
        private CancellationTokenSource cancellation;
        private bool busy;

        public MainPage()
        {
            InitializeComponent();
            var settings = ApplicationData.Current.LocalSettings.Values;
            if (settings["Format"] is int format && format >= 0 && format <= 1) Format.SelectedIndex = format;
            if (settings["Dpi"] is int dpi && dpi >= 0 && dpi <= 2) Dpi.SelectedIndex = dpi;
        }

        public void Attach(PrintWorkflowJobUISession value)
        {
            session = value;
            session.VirtualPrinterUIDataAvailable += OnData;
            Status.Text = "Preparing your pages…";
            Cancel.Content = "Cancel";
            session.Start();
        }

        private async void OnData(PrintWorkflowJobUISession sender, PrintWorkflowVirtualPrinterUIEventArgs args)
        {
            deferral = args.GetDeferral();
            await Dispatcher.RunAsync(CoreDispatcherPriority.Normal, async () =>
            {
                try
                {
                    job = await JobFiles.OpenAsync(args.Configuration.SessionId);
                    document = await PdfDocument.LoadFromFileAsync(await job.GetFileAsync("source.pdf"));
                    if (document.PageCount == 0 || document.PageCount > 500)
                        throw new InvalidOperationException("Please print between 1 and 500 pages per job.");
                    BaseName.Text = OutputRules.SafeName(args.Configuration.JobTitle);
                    Summary.Text = document.PageCount + (document.PageCount == 1 ? " page ready to save." : " pages ready to save.");
                    Status.Text = "Choose a format and resolution, then save.";
                    Save.IsEnabled = true;
                }
                catch (Exception ex) { Status.Text = "Could not open this print job: " + ex.Message; }
            });
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (document == null || busy) return;
            busy = true;
            Save.IsEnabled = false;
            Format.IsEnabled = Dpi.IsEnabled = BaseName.IsEnabled = false;
            cancellation = new CancellationTokenSource();
            StorageFolder output = null;
            try
            {
                var picker = new FolderPicker { SuggestedStartLocation = PickerLocationId.PicturesLibrary };
                picker.FileTypeFilter.Add("*");
                var parent = await picker.PickSingleFolderAsync();
                if (parent == null) return;
                cancellation.Token.ThrowIfCancellationRequested();
                var extension = (string)((ComboBoxItem)Format.SelectedItem).Tag;
                int dpi = int.Parse((string)((ComboBoxItem)Dpi.SelectedItem).Tag);
                // Validate every page before creating any output.
                for (uint i = 0; i < document.PageCount; i++)
                    using (var page = document.GetPage(i)) OutputRules.Pixels(page.Size.Width, page.Size.Height, dpi);
                string name = OutputRules.SafeName(BaseName.Text);
                output = await parent.CreateFolderAsync(name, CreationCollisionOption.GenerateUniqueName);
                var progress = new Progress<int>(n => { Progress.Value = n; Status.Text = "Saving… " + n + "%"; });
                await ImageExporter.ExportAsync(document, output, name, extension, dpi, progress, cancellation.Token);
                ApplicationData.Current.LocalSettings.Values["Format"] = Format.SelectedIndex;
                ApplicationData.Current.LocalSettings.Values["Dpi"] = Dpi.SelectedIndex;
                await job.CreateFileAsync("success", CreationCollisionOption.FailIfExists);
                Status.Text = "Saved to " + output.Path;
                // Complete the workflow before closing, as required by the print UI contract.
                Close();
            }
            catch (Exception ex)
            {
                if (output != null)
                {
                    try { await output.DeleteAsync(StorageDeleteOption.PermanentDelete); }
                    catch { Status.Text = "Some partial output remains in " + output.Path + ". Please remove it manually."; return; }
                }
                Status.Text = ex is OperationCanceledException ? "Canceled. No images were kept." : "Could not save: " + ex.Message;
            }
            finally
            {
                busy = false;
                Save.IsEnabled = document != null;
                Format.IsEnabled = Dpi.IsEnabled = BaseName.IsEnabled = true;
                cancellation.Dispose();
                cancellation = null;
            }
        }

        private async void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (busy) { cancellation.Cancel(); return; }
            try { if (job != null) await job.CreateFileAsync("canceled", CreationCollisionOption.ReplaceExisting); }
            catch { }
            Close();
        }

        private void Close()
        {
            if (session != null) session.VirtualPrinterUIDataAvailable -= OnData;
            deferral?.Complete();
            deferral = null;
            Application.Current.Exit();
        }
    }
}
