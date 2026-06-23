int totalV, Ftotal = 0, maiorV = 0, atual;
Console.WriteLine("Digite a quantidade de total de vendas:");
totalV = int.Parse(Console.ReadLine());

for (int i = 0; i < totalV; i++)
{
    Console.WriteLine("Digite o valor atual:");
    atual = int.Parse(Console.ReadLine());

    Ftotal = Ftotal + atual;
    if (atual > maiorV)
    {
        maiorV = atual;
    }

}
Console.WriteLine($"Faturamtento total: {Ftotal}. Valor da maior venda: {maiorV}");



