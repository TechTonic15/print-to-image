using Windows.ApplicationModel.Activation;
using Windows.Graphics.Printing.Workflow;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;

namespace PrintToImage
{
    sealed partial class App : Application
    {
        public App() { InitializeComponent(); }

        protected override void OnLaunched(LaunchActivatedEventArgs args) { Show(null); }

        protected override void OnActivated(IActivatedEventArgs args)
        {
            var print = args as PrintWorkflowJobActivatedEventArgs;
            Show(print == null ? null : print.Session);
        }

        private void Show(PrintWorkflowJobUISession session)
        {
            ApplicationView.PreferredLaunchViewSize = new Windows.Foundation.Size(540, 570);
            ApplicationView.PreferredLaunchWindowingMode = ApplicationViewWindowingMode.PreferredLaunchViewSize;
            var page = new MainPage();
            Window.Current.Content = page;
            Window.Current.Activate();
            if (session != null) page.Attach(session);
        }
    }
}
