using Gym.Mobile.Services;

namespace Gym.Mobile.Views;

public partial class HomePage : ContentPage
{
    private readonly ApiService _api = new ApiService();

    public HomePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (string.IsNullOrWhiteSpace(AppState.Token))
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

    }

    private async void OnLoadSubClicked(object sender, EventArgs e)
    {
        try
        {
            var sub = await _api.GetActiveSubscriptionAsync(AppState.Token);

            SubInfoLabel.Text =
                $"{sub.FullName}\n{sub.Email}\n\nPlan: {sub.Plan.Name}\nPrice: {sub.Plan.Price}\n" +
                $"Start: {sub.StartDate:yyyy-MM-dd}\nEnd: {sub.EndDate:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            SubInfoLabel.Text = "Eroare la incarcare abonament.";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnCheckInClicked(object sender, EventArgs e)
    {
        try
        {
            var res = await _api.CheckInAsync(AppState.Token);
            await DisplayAlert("OK", "Check-in successful!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        AppState.Token = "";
        await Shell.Current.GoToAsync("//login");
    }
}
