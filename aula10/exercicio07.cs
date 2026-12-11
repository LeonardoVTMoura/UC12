int n, soma;
soma=0;
Console.Write("Digite o seu N:");
n = int.Parse(Console.ReadLine());
for (int i = 1; i <= n; i++)
{
    soma += i;
}
Console.WriteLine($"A soma dos números de 1 até {n} é: {soma}");