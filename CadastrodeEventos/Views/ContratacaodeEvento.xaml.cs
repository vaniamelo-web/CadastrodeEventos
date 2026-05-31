using CadastrodeEventos.Models;

namespace CadastrodeEventos.Views;

public partial class ContratacaodeEvento : ContentPage
{
    App PropriedadesApp;
    public ContratacaodeEvento()
	{
		InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_local.ItemsSource = PropriedadesApp.lista_locais;
        pck_evento.ItemsSource = PropriedadesApp.lista_tipoevento;

        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = DateTime.Today.AddMonths(1);

        DateTime dataInicio = (DateTime)dtpck_inicio.Date;

        dtpck_termino.MinimumDate = dataInicio.AddDays(1);
        dtpck_termino.MaximumDate = dataInicio.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {

        int convidados = Convert.ToInt32(txt_convidados.Text);

        if (convidados < 1 || convidados > 300)
        {
            await DisplayAlert("Ops", "A quantidade de convidados deve estar entre 1 e 300.", "Ok");
            return;
        }

        try
        {
            Evento l = new Evento
            {
                EventoSelecionado = (Local_evento)pck_evento.SelectedItem,
                LocalSelecionado = (Local)pck_local.SelectedItem,
                QntConvidado = Convert.ToInt32(txt_convidados.Text),
                Datainicio = (DateTime)dtpck_inicio.Date,
                Datatermino = (DateTime)dtpck_termino.Date,

            };

            await Navigation.PushAsync(new EventoContratado()
            {
                BindingContext = l
            });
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
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }

    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_inicio = (DateTime)elemento.Date;

        dtpck_termino.MinimumDate = data_selecionada_inicio.AddDays(1);
        dtpck_termino.MaximumDate = data_selecionada_inicio.AddMonths(6);
    }
}