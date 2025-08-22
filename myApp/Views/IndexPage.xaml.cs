namespace myApp.Views;

public partial class IndexPage : ContentPage
{
	public IndexPage()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        DisplayAlert("okay?", "nasýlsýn ", "iyi deðilim");
    }
}