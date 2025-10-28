
namespace AtividadeHotelParaiso
{
    public class Quarto
    {
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public double PrecoDiaria { get; set; }
        public bool Disponivel { get; set; }

        public Quarto(int numeroConstrutor, string tipoConstrutor, double precoConstrutor)
        {
            Numero = numeroConstrutor;
            Tipo = tipoConstrutor;
            PrecoDiaria = precoConstrutor;

            Disponivel = true;

            Console.WriteLine($"Quarto de número: {Numero} registrado");
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine($"Quarto de número: {Numero}");
            Console.WriteLine($"Tipo de quarto: {Tipo}");
            Console.WriteLine($"Preço da Diária: {PrecoDiaria:F2}");
            Console.WriteLine($"Disponível: {Disponivel}");
        }

        public void Ocupar()
        {
            Disponivel = false;
        }

        public void Liberar()
        {
            Disponivel = true;
        }
    }
}