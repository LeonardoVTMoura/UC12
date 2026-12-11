int op, a, b;
double celsius, fahrenheit, resultado;
 
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Converter Celsius para Fahrenheit");
Console.WriteLine("2 - Tabuada");
Console.WriteLine("3 - Maior de dois números");
Console.WriteLine("0 - Sair");
 
op = int.Parse(Console.ReadLine());
 
do
{
    switch (op)
    {
        case 1:
            Console.Write("Digite a temperatura em Celsius: ");
            celsius = double.Parse(Console.ReadLine());
            resultado = (celsius * 9 / 5) + 32;
            Console.WriteLine($"{celsius}°C é igual a {resultado:F2}°F");
            break;
        case 2:
            Console.Write("Digite um número para ver a tabuada: ");
            a = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{a} x {i} = {a * i}");
            }
            break;
        case 3:
            Console.Write("Digite o primeiro número: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Digite o segundo número: ");
            b = int.Parse(Console.ReadLine());
            if (a > b)
                Console.WriteLine($"O maior número é: {a}");
            else if (b > a)
                Console.WriteLine($"O maior número é: {b}");
            else
                Console.WriteLine("Os números são iguais.");
            break;
        case 0:
            Console.WriteLine("Até logo!");
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
    if (op != 0)
    {
        Console.WriteLine("\nEscolha uma opção:");
        Console.WriteLine("1 - Converter Celsius para Fahrenheit");
        Console.WriteLine("2 - Tabuada");
        Console.WriteLine("3 - Maior de dois números");
        Console.WriteLine("0 - Sair");
        op = int.Parse(Console.ReadLine());
    }
} while (op != 0);