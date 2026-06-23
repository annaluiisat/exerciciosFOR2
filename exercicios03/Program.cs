double maiorT, menorT, temp;
Console.WriteLine("Qual e a temperatura:");
temp = double.Parse(Console.ReadLine());
maiorT = temp;
menorT = temp;

for(int i = 2; i <= 8; i++)
{
    Console.WriteLine($"Digite a temperatura {temp}");
    
    if(temp > maiorT)
    {
        maiorT = temp;
    }
    if(temp < menorT)
    {
        menorT = temp;
    }  
}
Console.WriteLine($"Valor {maiorT}");
Console.WriteLine($"Valor {menorT}");
