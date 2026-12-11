double meta, mensal, meses, vmes;

Console.Write("Digite o valor da meta: ");
meta = double.Parse(Console.ReadLine());

Console.Write("Digite o valor que você consegue guardar por mês: ");
mensal = double.Parse(Console.ReadLine());
meses = 0;
vmes = 0;

while (meta > 0)
{
    meta -= mensal;
    meses++;
    vmes = mensal * meses;

}
Console.WriteLine($"Mês {meses} = R${vmes:F2}");
Console.WriteLine($"Meta em {meses} meses, com o valor de R${mensal:F2} guardado por mês");
