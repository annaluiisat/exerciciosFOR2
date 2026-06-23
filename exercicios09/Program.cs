double preco = 0, totalbruto = 0;
double desconto = 0, totaldesconto = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite o peço do produto: ");
    preco = double.Parse(Console.ReadLine());

    totalbruto = totalbruto + preco;

    if (preco >= 100.00)
    {
        desconto = preco * 0.10;
        totaldesconto = totaldesconto + desconto;
    }
    else
    {
        desconto = preco * 0.05;
        totaldesconto = totaldesconto + desconto;
    }
}


double total = totalbruto - totaldesconto;

Console.WriteLine($"O valor do desconto é de R${total}");