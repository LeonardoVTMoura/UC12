double conta, total, valor;
int pessoas;

Console.Write("Digite o valor da conta: ");
conta = double.Parse(Console.ReadLine());
Console.Write("Digite o número de pessoas: ");
pessoas = int.Parse(Console.ReadLine());

total = conta + (conta * 10 / 100);
valor = total / pessoas;

Console.WriteLine($"Valor Total da conta: {total}");
Console.WriteLine($"Valor por pessoa: {valor}");