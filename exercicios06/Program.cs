double somaKwh = 0, mediaConsumo, acumulador = 0;

for(int mes = 1; mes  <= 6; mes++)
{
    Console.WriteLine("Solicite o consumo");
    somaKwh = double.Parse(Console.ReadLine());
   
    acumulador = acumulador + somaKwh;

}

mediaConsumo = acumulador / 6;

if (mediaConsumo > 300)
{
    Console.WriteLine($"Alto consumo");
}
else
{
    Console.WriteLine($"Consumo normal");
}
