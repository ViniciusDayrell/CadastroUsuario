// See https://aka.ms/new-console-template for more information

// Exibe mensagem inicial
Console.WriteLine("=== Cadastro de Usuário ===\n");

//Solicitar dados do usuário
Console.Write("Digite seu nome: ");
string? nome = Console.ReadLine(); //guarda o texto digitado

Console.Write("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine()); //converte o texto em numero

Console.Write("Digite seu e-mail: ");
string? email = Console.ReadLine();

//Exibir o resultado
Console.WriteLine("\n---Dados informados---");
Console.WriteLine($"Nome: {nome}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"E-mail: {email}");

//Perguntar se quer salvar o arquivo
Console.Write("\nDeseja salvar em arquivo (s/n)? ");
string? resposta = Console.ReadLine();

if (resposta.ToLower() == "s")
{
    //Criar ou adicionar dados em um arquivo .txt
    using (StreamWriter arquivo = new StreamWriter("dados_usuário.txt", true))
    /**/
    {
        arquivo.WriteLine($"Nome: {nome}");
        arquivo.WriteLine($"Idade: {idade}");
        arquivo.WriteLine($"E-mail: {email}");
        arquivo.WriteLine("----------------------");

    }
    Console.WriteLine("\nDados salvos com sucesso!");
}

Console.WriteLine("\nPressione qualquer tecla para encerrar...");
Console.ReadKey();

