double largura, altura, area, perimetro;
 
Console.Write("Digite a largura do retângulo: ");
largura = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do retângulo: ");
altura = double.Parse(Console.ReadLine());
Console.WriteLine($"Largura: {largura}");
Console.WriteLine($"Altura: {altura}");
 
area = largura * altura;
perimetro = 2 * (largura + altura);
Console.WriteLine($"Area: {area}");
Console.WriteLine($"Perímetro: {perimetro}");