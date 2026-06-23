int votoS = 0, votoN = 0, abstencoes = 0;
for (int i = 1; i <= 15; i++)
{
    Console.WriteLine("1- Sim --");
    Console.WriteLine("2- Não --");
    Console.WriteLine("3- Abstenção-;");
    Console.WriteLine("Selecione: ");
    int opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            votoS++;
            break;

        case 2:
            votoN++;
            break;
        case 3:
            abstencoes++;
            break;
    }
}

if (votoS >= 8)
{
    Console.WriteLine("Aprovado!");
}
else
{
    Console.WriteLine("Rejeitado!");
}
Console.WriteLine($"Total de votos para sim: {votoS}. Total de votos para não: {votoN}. Total de votos para abstenção: " +
    $"{abstencoes}.");