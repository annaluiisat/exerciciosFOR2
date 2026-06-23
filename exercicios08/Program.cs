for(int i = 1; i <= 8; i++)
{
    Console.WriteLine("Digite o nome:");
    string nome = Console.ReadLine();
    Console.WriteLine("Qual e a quantidade em estoque:");
    int qtdE = int.Parse(Console.ReadLine());

    if(qtdE < 5)
    {
        Console.WriteLine($"ATENÇÃO: O produto {nome} está com estoque crítico!");
    }
}
