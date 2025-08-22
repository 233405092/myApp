namespace myApp.Views;

public partial class MainPage : ContentPage
{
  

    public MainPage()
    {
        InitializeComponent();
    }


    // DisplayAlert("Başlık", "Mesaj içeriği", "Tamam");

    private async void OnRegisterClicked(object sender,EventArgs e) {

        await Shell.Current.GoToAsync("RegisterPage");

    }

    private async void OnLoginClicked(object sender,EventArgs e)
    {
        await Shell.Current.GoToAsync("Index");
    }

}
