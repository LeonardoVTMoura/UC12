double N, notas, media;
media = 0;
 
Console.Write("Quantas notas? ");
N = double.Parse(Console.ReadLine());
for (int i = 1; i <= N; i++)
{
    Console.Write($"Nota {i}: ");
    notas = double.Parse(Console.ReadLine());
    media += notas;
}
media /= N;
if (media >= 7)
{
    Console.WriteLine($"Média: {media:F1} - Aprovado");
}
else
{
    Console.WriteLine($"Média: {media:F1} - Reprovado");
}
 