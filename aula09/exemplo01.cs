
using System.Numerics; // Indicando a biblioteca de numeros complexos
 
double a, b, c, delta; // Declara variáveis de a,b,c e delta (reais)
Complex raizDelta, x1, x2; // Declara variáveis de raizDelta, x1 e x2 (complexas)
 
Console.WriteLine("Digite as constantes a, b e c, " + 
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine()); // Pede ao usuário que digite o valor das variáveis a, b e c e lê eles
 
if (a == 0) // Se a for igual a 0, não é uma função quadrática, então o programa retorna a execução
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0"); 
    return;
}
 
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine()); // transforma os números de texto em números reais para as variáveis
 
delta = (b * b) - 4 * a * c; // Declara a equação de delta
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta); // declara que a raiz de delta pode ser um real e um complexo
x1 = (-b + raizDelta) / (2 * a); 
x2 = (-b - raizDelta) / (2 * a);  // equação de x1 e x2
 
if (delta >= 0) //se delta for maior ou igual a 0, ele usa a equação abaixo 
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}
else // se não, ele usa a equação abaixo usando números complexos. 
{
    Console.WriteLine("Voce tem duas raizes complexas");
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}