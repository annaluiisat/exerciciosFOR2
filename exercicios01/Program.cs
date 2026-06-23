using System.ComponentModel.Design;

double diametros = 0, media = 0;
int soma = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite o diametros de peça atual:");
     diametros = double.Parse(Console.ReadLine());

    if (diametros < 14.8 || diametros > 15.2 )
    {
        diametros++;
    }      
 }
media = diametros / 10;

Console.Write($"Media {media}");
Console.WriteLine($"O total de peças é: {diametros}");



