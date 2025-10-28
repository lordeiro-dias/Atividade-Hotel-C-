
namespace AtividadeHotelParaiso
{
    public class Reserva
    {
        public int Dias { get; set; }
        public string NomeHospede { get; set; }
        public int numeroQuarto { get; set; }
        public string tipoQuarto { get; set; }
        public Reserva(int diasConstrutor, string nomeHospedeConstrutor, int numeroQuartoConstrutor, string tipoQuartoConstrutor)
        {
            Dias = diasConstrutor;
            NomeHospede = nomeHospedeConstrutor;
            numeroQuarto = numeroQuartoConstrutor;
            tipoQuarto = tipoQuartoConstrutor;

            Console.WriteLine("Nova reserva realizada!");
        }

        public virtual double CalcularTotal(double DiariaPreco) => DiariaPreco * Dias;
        public virtual void ResumoReserva()
        {
            Console.WriteLine($"Reserva de: {NomeHospede}");
            Console.WriteLine($"Quarto: {numeroQuarto} ({tipoQuarto})");
            Console.WriteLine($"Dias de Hospedagem: {Dias}");
        }
    }
}