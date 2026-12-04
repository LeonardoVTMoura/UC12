double a, b, c, delta, x1, x2;
 
Console.WriteLine("Digite as constantes a, b e c separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
if (a == 0)
{
    Console.WriteLine("Em uma equação de segundo grau, a constante 'a' não pode ser igual a 0.");
    return;
}
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());
 
delta = (b * b) - (4 * a * c);
if (delta < 0)
{
    Console.WriteLine($"O valor de delta não pode ser negativo. O valor de delta é: {delta}");
    return;
}
 
x1 = (-b + Math.Sqrt(delta)) / (2 * a);
x2 = (-b - Math.Sqrt(delta)) / (2 * a);
 
Console.WriteLine($"As raízes para {a}, {b} e {c} são: {x1} e {x2}");