int alunosM30 = 0;

for(int i = 1; i <= 4; i++)
{
    Console.WriteLine("Digite a idade do aluno atual:");
    int idade = int.Parse(Console.ReadLine());

    if(idade < 30)
    alunosM30++;
}

double porcentagem = (alunosM30 / 12.0) * 100;

Console.WriteLine($"Percentual final {porcentagem}");