using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace TARpv24_Naidis
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var StartPage = new Startpage();
            var navPage = new NavigationPage(StartPage);
            {
                BarBackgroundColor = Colors.Blue;
                BarTextColor = Colors.White;

            };
            return new Window(navPage);
        }
    }
}