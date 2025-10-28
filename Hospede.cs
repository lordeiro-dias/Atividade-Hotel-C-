
using System.Configuration.Assemblies;

namespace AtividadeHotelParaiso
{
    public class Hospede
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Telefone { get; set; }

        public Hospede(string nomeConstrutor, string cpfConstrutor, string telefoneConstrutor)
        {
            Nome = nomeConstrutor;
            CPF = cpfConstrutor;
            Telefone = telefoneConstrutor;

            Console.WriteLine($"Novo hospede registrado: {Nome}");
        }

        public void exibirInformacoes()
        {
            Console.WriteLine($"Hospede: {Nome}");
            Console.WriteLine($"CPF: {CPF}");
            Console.WriteLine($"Telefone: {Telefone}");
        }
    }
}