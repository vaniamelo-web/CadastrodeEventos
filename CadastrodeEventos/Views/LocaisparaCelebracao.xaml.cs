namespace CadastrodeEventos.Views;

public partial class LocaisparaCelebracao : ContentPage
{
	public LocaisparaCelebracao()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }
}