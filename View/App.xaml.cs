using System.Windows;

namespace View
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ViewManager viewManager = new ViewManager();
            viewManager.Show();
        }
    }
}