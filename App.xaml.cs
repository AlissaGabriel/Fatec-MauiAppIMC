using Microsoft.Extensions.DependencyInjection;

namespace MauiAppIMC
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window w = new Window(new AppShell());
            w.Height = 500;
            w.Width = 350;

            return w;
        }
    }
}