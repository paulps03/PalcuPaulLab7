using PalcuPaulLab7.Models;
using Plugin.LocalNotification;

namespace PalcuPaulLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
        var location = locations?.FirstOrDefault();
        // var myLocation = await Geolocation.GetLocationAsync();
        var myLocation = new Location(46.7731796289, 23.6213886738); // Locație fixă pt emulator

        if (location != null)
        {
            var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);
            if (distance < 5)
            {
                var request = new NotificationRequest
                {
                    NotificationId = 100,
                    Title = "Ai de facut cumparaturi in apropiere!",
                    Description = address,
                    BadgeNumber = 42,
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now.AddSeconds(1)
                    }
                };
                await LocalNotificationCenter.Current.Show(request);
            }
            await Map.OpenAsync(location, options);
        }
    }

    // Pentru sarcina finală
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }
}