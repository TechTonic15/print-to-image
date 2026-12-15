using System;
using System.Threading;
using Windows.ApplicationModel.Background;
using Windows.Graphics.Printing.Workflow;
using Windows.Storage;
using Windows.Storage.Streams;
using PrintToImage.Shared;

namespace PrintToImage.Tasks
{
    public sealed class VirtualPrinterTask : IBackgroundTask
    {
        private BackgroundTaskDeferral deferral;
        private PrintWorkflowVirtualPrinterSession session;
        private int completed;
        private volatile bool canceled;

        public void Run(IBackgroundTaskInstance taskInstance)
        {
            deferral = taskInstance.GetDeferral();
            taskInstance.Canceled += (s, e) => { canceled = true; Finish(); };
            try
            {
                session = ((PrintWorkflowVirtualPrinterTriggerDetails)taskInstance.TriggerDetails).VirtualPrinterSession;
                session.VirtualPrinterDataAvailable += OnData;
                session.Start();
            }
            catch { Finish(); }
        }

        private void Finish()
        {
            if (Interlocked.Exchange(ref completed, 1) == 0) deferral.Complete();
        }

        private async void OnData(PrintWorkflowVirtualPrinterSession sender, PrintWorkflowVirtualPrinterDataAvailableEventArgs args)
        {
            var status = PrintWorkflowSubmittedStatus.Failed;
            StorageFolder folder = null;
            try
            {
                if (canceled) { status = PrintWorkflowSubmittedStatus.Canceled; return; }
                folder = await ApplicationData.Current.TemporaryFolder.CreateFolderAsync(
                    JobFiles.Key(args.Configuration.SessionId), CreationCollisionOption.FailIfExists);
                var pdf = await folder.CreateFileAsync("source.pdf");
                using (var output = await pdf.OpenAsync(FileAccessMode.ReadWrite))
                using (var input = args.SourceContent.GetInputStream())
                using (var destination = output.GetOutputStreamAt(0))
                {
                    if (args.SourceContent.ContentType == "application/pdf")
                        await RandomAccessStream.CopyAsync(input, destination);
                    else if (args.SourceContent.ContentType == "application/oxps")
                        await args.GetPdlConverter(PrintWorkflowPdlConversionType.XpsToPdf)
                            .ConvertPdlAsync(args.GetJobPrintTicket(), input, destination);
                    else throw new InvalidOperationException("Unsupported print format.");
                    await destination.FlushAsync();
                }
                if (canceled) { status = PrintWorkflowSubmittedStatus.Canceled; return; }
                if (!args.UILauncher.IsUILaunchEnabled())
                    throw new InvalidOperationException("Printing requires an interactive desktop session.");
                var result = await args.UILauncher.LaunchAndCompleteUIAsync();
                var marker = await folder.TryGetItemAsync("success");
                // The marker is written only after every output page has been saved.
                status = marker != null ? PrintWorkflowSubmittedStatus.Succeeded
                    : result == PrintWorkflowUICompletionStatus.UserCanceled || await folder.TryGetItemAsync("canceled") != null
                        ? PrintWorkflowSubmittedStatus.Canceled : PrintWorkflowSubmittedStatus.Failed;
            }
            catch (Exception ex)
            {
                // Avoid recording document titles, content or destination paths.
                try
                {
                    var log = await ApplicationData.Current.LocalFolder.CreateFileAsync("last-error.txt", CreationCollisionOption.ReplaceExisting);
                    await FileIO.WriteTextAsync(log, DateTimeOffset.UtcNow.ToString("u") + " " + ex.GetType().Name + " HRESULT=" + ex.HResult);
                }
                catch { }
            }
            finally
            {
                if (folder != null) { try { await folder.DeleteAsync(StorageDeleteOption.PermanentDelete); } catch { } }
                try { args.CompleteJob(status); } finally { Finish(); }
            }
        }
    }
}
