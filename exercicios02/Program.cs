double saldo;
Console.WriteLine("Digite o valor:");
saldo = double.Parse(Console.ReadLine());

for (int mes = 1; mes <= 10; mes++)
{
    saldo = saldo * 1.006;
    Console.WriteLine($"Numero do mes atual {saldo}");
}

