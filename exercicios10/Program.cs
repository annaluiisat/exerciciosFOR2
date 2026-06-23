double totalRee = 0.0, totalDoBolso = 0.0;

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Digite o valor gasto pelo consutor atual: ");
    double gasto = double.Parse(Console.ReadLine());

    if (gasto <= 150.0)
    {
        totalRee = gasto;
    }
    else if (gasto > 150)
    {
        totalRee = 150.0;
        totalDoBolso = gasto - 150.0;
    }

    Console.WriteLine($"O total pago pela empresa é de R${totalRee}.  A soma dos gastos excedentes que não" +
        $" serão reembolsados é de R${totalDoBolso}");
}
