using Gym.Mobile.Services;

namespace Gym.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _api = new ApiService();
    private string _token = "";

    public MainPage()
    {
        InitializeComponent();
        EmailEntry.Text = "luca@yahoo.com";
        PasswordEntry.Text = "-Aa1234";
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            _token = await _api.LoginAsync(EmailEntry.Text ?? "", PasswordEntry.Text ?? "");
            await DisplayAlert("OK", "Logged in!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnLoadSubClicked(object sender, EventArgs e)
    {
        try
        {
            var sub = await _api.GetActiveSubscriptionAsync(_token);
            SubInfoLabel.Text =
                $"{sub.FullName}\n{sub.Email}\n\nPlan: {sub.Plan.Name}\nPrice: {sub.Plan.Price}\n" +
                $"Start: {sub.StartDate:yyyy-MM-dd}\nEnd: {sub.EndDate:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnCheckInClicked(object sender, EventArgs e)
    {
        try
        {
            var res = await _api.CheckInAsync(_token);
            await DisplayAlert("OK", res, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
