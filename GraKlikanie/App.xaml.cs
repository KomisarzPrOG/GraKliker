using Microsoft.Extensions.DependencyInjection;

namespace GraKlikanie
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Dark;   // gra ma ciemny motyw niezależnie od ustawień telefonu
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}