namespace MauiEventos.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; }
        public string LocalEvento { get; set; }
        public int NumeroParticipantes { get; set; }
        public double CustoPorParticipante { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }

        /// <summary>
        /// Calcula a duração do evento em dias usando TimeSpan (subtração de DateTime).
        /// </summary>
        public int DuracaoDias
        {
            get
            {
                TimeSpan diferenca = DataTermino.Subtract(DataInicio);
                return diferenca.Days;
            }
        }

        /// <summary>
        /// Calcula o custo total: participantes × custo por participante × dias de duração.
        /// </summary>
        public double CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante * DuracaoDias;
            }
        }
    }
}
