using CadastrodeEventos.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CadastrodeEventos
{
    public partial class App : Application
    {

        public List<Local> lista_locais = new List<Local>
        {
            new Local()
            {
                Locais = "Salão Imperial",
                ValorConvidado = 100.0,
                Imagem = "lugar1.png",
                
            },
            new Local()
            {
                Locais = "Recanto das Águas",
                ValorConvidado = 120.0,
                Imagem = "lugar2.png",
            },
            new Local()
            {
                Locais = "Jardim Encantado",
                ValorConvidado = 110.0,
                Imagem = "lugar3.png",
            },
            new Local()
            {
                Locais = "Costa Dourada",
                ValorConvidado = 120.0,
                Imagem = "lugar4.png",
            },
            new Local()
            {
                Locais = "Mirante dos Céus",
                ValorConvidado = 110.0,
                Imagem = "lugar5.png",
            },
            new Local()
            {
                Locais = "Chácara Primavera",
                ValorConvidado = 90.0,
                Imagem = "lugar6.png",
            }
        };
        
        public List<Local_evento> lista_tipoevento = new List<Local_evento>
        {
            new Local_evento()
            {
                TipoEvento = "Casamento",
            },
             new Local_evento()
            {
                TipoEvento = "Formatura",
            },
              new Local_evento()
            {
                TipoEvento = "Bodas de casamento",
            },
               new Local_evento()
            {
                TipoEvento = "Aniversário",
            },
                new Local_evento()
            {
                TipoEvento = "Chá de bebê",
            },
                 new Local_evento()
            {
                TipoEvento = "Chá de cozinha",
            }
        };

        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.Inicio());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 600;
            window.Height = 900;

            return window;
        }
    }
}