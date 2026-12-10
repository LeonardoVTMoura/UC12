double celsius, fahrenheit, kelvin; 

Console.Write("Digite a temperatura em Fahrenheit: ");

fahrenheit = double.Parse(Console.ReadLine());
celsius = (fahrenheit - 32) * 5 / 9;
kelvin = celsius + 273.15;

Console.WriteLine($"Temperatura em fahrenheit: {fahrenheit} °F");
Console.WriteLine($"{fahrenheit} °F = {celsius} °C");
Console.WriteLine($"{fahrenheit} °F = {kelvin} K");
