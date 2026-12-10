string nome;
int ano, idade;

Console.Write("Digite seu nome: ");
nome = Console.ReadLine();

Console.Write("Digite o ano de nascimento: ");
ano = int.Parse(Console.ReadLine());

idade =  DateTime.Now.Year - ano; // Eu pesquisei no youtube essa biblioteca DateTime para pegar o ano atual do sistema.
Console.WriteLine($"Olá, {nome}! Você tem {idade} anos.");