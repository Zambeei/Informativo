Console.Write("Digite a primeira nota: ");
double nota1 = double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());
//Calcule da média
double media = (nota1 + nota2);

//Estrutura de Decisao
if (media >= 7)
{
    Console.WriteLine("Aprovado! Média: " + media);
}
else
{
    Console.WriteLine("Reprovado. Média: " + media);
}