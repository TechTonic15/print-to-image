using System;
using System.Threading;
using Windows.ApplicationModel.Background;
using Windows.Graphics.Printing.PrintSupport;

namespace PrintToImage.Tasks
{
    // Required alongside the virtual-printer workflow. Keep the PDC's standard
    // paper, orientation and colour capabilities; there are no custom constraints.
    public sealed class PrintSupportTask : IBackgroundTask
    {
        private BackgroundTaskDeferral lifetime;
        private PrintSupportExtensionSession session;
        private int finished;

        public void Run(IBackgroundTaskInstance taskInstance)
        {
            lifetime = taskInstance.GetDeferral();
            taskInstance.Canceled += (sender, reason) => Finish();
            try
            {
                var details = taskInstance.TriggerDetails as PrintSupportExtensionTriggerDetails;
                if (details == null) { Finish(); return; }
                session = details.Session;
                session.PrintTicketValidationRequested += Validate;
                session.Start();
            }
            catch { Finish(); }
        }

        private void Validate(PrintSupportExtensionSession sender, PrintSupportPrintTicketValidationRequestedEventArgs args)
        {
            var operation = args.GetDeferral();
            try { args.SetPrintTicketValidationStatus(WorkflowPrintTicketValidationStatus.Resolved); }
            finally { operation.Complete(); }
        }

        private void Finish()
        {
            if (Interlocked.Exchange(ref finished, 1) != 0) return;
            if (session != null) session.PrintTicketValidationRequested -= Validate;
            lifetime.Complete();
        }
    }
}
