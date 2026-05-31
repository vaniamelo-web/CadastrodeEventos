namespace CadastrodeEventos.Views;

public partial class Inicio : ContentPage
{
	public Inicio()
	{
        InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {

            await Navigation.PushAsync(new SobreApp());

        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {

            await Navigation.PushAsync(new LocaisparaCelebracao());

        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }

    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        try
        {

            await Navigation.PushAsync(new ContratacaodeEvento());

        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }
}