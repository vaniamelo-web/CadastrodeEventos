namespace CadastrodeEventos.Models
{
    public class Evento
    {
        public Local LocalSelecionado { get; set; }
        public Local_evento EventoSelecionado { get; set; }
        public int QntConvidado { get; set; }
        public DateTime Datainicio { get; set; }
        public DateTime Datatermino { get; set; }
        public int DiasEvento
        {
            get => Datatermino.Subtract(Datainicio).Days;
        }
        public double ValorTotal
        {
            get
            {
                double valor_convidados = QntConvidado * LocalSelecionado.ValorConvidado;

                double total = valor_convidados * DiasEvento;

                return total;
            }
        }
    }
}
