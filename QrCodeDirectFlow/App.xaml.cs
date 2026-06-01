using Microsoft.Extensions.DependencyInjection;

using QrCodeDirectFlow.MVVM.Views;

namespace QrCodeDirectFlow
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window  win = new Window(_serviceProvider.GetRequiredService<GenerateQrCodeView>());

#if WINDOWS
            win.Width = 800;
            win.MaximumWidth = 850;
            win.MinimumWidth = 500;

            win.Height = 700;
            win.MaximumHeight = 750;
            win.MinimumHeight = 700;
#endif

            return win;
        }
    }
}