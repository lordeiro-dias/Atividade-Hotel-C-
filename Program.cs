namespace AtividadeHotelParaiso;

class Program
{
    static void Main(string[] args)
    {
        Hospede hospede1 = new Hospede("Pablo Henrique Pedroza", "182.359.589-56", "99999-9999");
        Hospede hospede2 = new Hospede("Nathália Cascardi", "382.132.412-34", "99999-9999");

        Quarto quarto1 = new Quarto(202, "Simples", 300.00);
        Quarto quarto2 = new Quarto(301, "Suíte", 500.00);

        Reserva reserva1 = new Reserva(5, hospede1.Nome, quarto1.Numero, quarto1.Tipo);
        ReservaVip reserva2 = new ReservaVip(10, 8, hospede2.Nome, quarto2.Numero, quarto2.Tipo);

        Console.WriteLine("\n ***INFORMAÇÕES DE HOSPEDES***");
        hospede1.exibirInformacoes();
        Console.WriteLine();
        hospede2.exibirInformacoes();

        Console.WriteLine("\n***INFORMAÇÕES DOS QUARTOS***");
        quarto1.ExibirDetalhes();
        Console.WriteLine();
        quarto1.Ocupar();
        quarto1.ExibirDetalhes();
        Console.WriteLine();
        quarto2.ExibirDetalhes();

        Console.WriteLine("\n***INFORMAÇÕES DAS RESERVAS***");
        reserva1.ResumoReserva();
        Console.WriteLine($"Valor Total: {reserva1.CalcularTotal(quarto1.PrecoDiaria):F2}");
        Console.WriteLine();
        reserva2.ResumoReserva();
        Console.WriteLine($"Valor Total: {reserva2.CalcularTotal(quarto2.PrecoDiaria):F2}");

    }
}
