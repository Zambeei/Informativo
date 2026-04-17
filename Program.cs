using System;

class Program
{
    static void Main()
{
    //Declare a variável para armazenar o nome
    string nome;

    //Declare a variável para armazenar a idade
    int idade;

    //Declare a variável para armazenar a serie
    int serie;

    //Declare a variável para armazenar o ra
    int ra;

    //Declare a variável para armazenar o email
    string email;

     //Pede para o usuário digitar o nome 
        Console.Write("Digite seu nome:");
        nome =Console.ReadLine();  //Lê o texto digitado
         
     //Pede para o usuário digitar a idade
        Console.Write("Digite sua idade:");
        idade = int.Parse (Console.ReadLine());   // Lê e converte para o número

     //Pede para o usuário digitar a serie
        Console.Write("Digite sua serie:");
        serie = int.Parse (Console.ReadLine()); // Lê e converte para o número

        //Pede para o usuário digitar a ra
        Console.Write("Digite sua ra:");
        ra = int.Parse (Console.ReadLine()); // Lê e converte para o número

         //Pede para o usuário digitar o email
        Console.Write("Digite seu email:");
        email =Console.ReadLine();  //Lê o texto digitado

         //Mostre o resultado
        Console.WriteLine("-----RESULTADO-----");
        Console.WriteLine("Nome: "+ nome);
        Console.WriteLine("Idade: "+ idade);
        Console.WriteLine("Serie: "+ serie);
        Console.WriteLine("RA: "+ ra);
        Console.WriteLine("Email: "+ email);

        //Aguarde a tecla
        Console.ReadKey();

    }
    }