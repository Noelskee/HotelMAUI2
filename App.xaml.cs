using HotelMAUI.Services;

namespace HotelMAUI
{
    public partial class App : Application
    {
        public App(RoomApiService api)
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.MainPage(api))
            {
                BarBackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#064e3b"), // ← full namespace
                BarTextColor = Colors.White
            };

            Task.Run(async () => await api.SeedIfEmptyAsync());
        }
    }
}