Console.Write("Digite seu nome:");
string nome = Console.ReadLine();

Console.Write("Digite a sua idade:");
string idade = Console.ReadLine();

Console.Write("Digite a sua cidade:");
string cidade = Console.ReadLine();

//Concatenação
Console.WriteLine("Ola " + nome + ", você tem " + idade + " anos e mora em " + cidade + " . ");
//Interpolação
Console.WriteLine($"Olá {nome}, você tem {idade} anos e mora em {cidade}");