using Gym.Mobile.Services;

namespace Gym.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api = new ApiService();

    public LoginPage()
    {
        InitializeComponent();
        EmailEntry.Text = "luca@yahoo.com";
        PasswordEntry.Text = "-Aa1234";
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            var token = await _api.LoginAsync(EmailEntry.Text ?? "", PasswordEntry.Text ?? "");
            AppState.Token = token;

            await Shell.Current.GoToAsync("//home");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
