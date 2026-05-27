
namespace agenda15_CadastroEventosApp_DSII.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataFim { get; set; } = DateTime.Today;
        public int NumeroParticipantes { get; set; }
        public string LocalEvento { get; set; }
        public double CustoPorParticipante { get; set; }

        public int DuracaoEmDias
        {
            get { return (DataFim - DataInicio).Days; }
        }

        public double CustoTotal
        {
            get { return NumeroParticipantes * CustoPorParticipante; }
        }
    }
}