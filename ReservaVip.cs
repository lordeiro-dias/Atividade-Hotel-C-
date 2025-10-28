
namespace AtividadeHotelParaiso
{
    public class ReservaVip : Reserva
    {
        public int Desconto { get; set; }

        public ReservaVip(int descontoConstrutor, int diasConstrutor, string nomeHospedeConstrutor, int numeroQuartoConstrutor, string tipoQuartoConstrutor) : base(diasConstrutor, nomeHospedeConstrutor, numeroQuartoConstrutor, tipoQuartoConstrutor)
        {
            Desconto = descontoConstrutor;
        }

        public override double CalcularTotal(double PrecoDiaria) => PrecoDiaria * Dias * (1 - Desconto / 100.0);

        public override void ResumoReserva()
        {
            Console.WriteLine($"Reserva VIP de: {NomeHospede}");
            Console.WriteLine($"Quarto: {numeroQuarto} ({tipoQuarto})");
            Console.WriteLine($"Dias de Hospedagem: {Dias}");
            Console.WriteLine($"Desconto aplicado: {Desconto}%");
        }
    }
}