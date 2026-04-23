using System;
using System.Threading.Tasks;

namespace Velvet_Enterprise
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Global exception handlers to help diagnose crashes at runtime.
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "Velvet Enterprise" };
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[App] Unhandled exception: {e.ExceptionObject}");
            }
            catch { }
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[App] Unobserved task exception: {e.Exception}");
            }
            catch { }
        }
    }
}
