// Kauê Tavares Barbosa
using System;

Console.Write("Informe seu nome: ");
string nome = Console.ReadLine();

Console.Write("Informe sua idade: ");
string auxIdade = Console.ReadLine();
int idade = int.Parse(auxIdade);

(string Nome, int Idade) pessoa = (nome, idade);

bool dadosValidos = !string.IsNullOrWhiteSpace(pessoa.Nome) && pessoa.Idade >= 0;

if (!dadosValidos)
{
    Console.WriteLine("Dados inválidos! Verifique o nome e a idade informados.");
}
else
{
    string classificacao;
    if (pessoa.Idade < 12)
        classificacao = "Criança";
    else if (pessoa.Idade < 18)
        classificacao = "Adolescente";
    else if (pessoa.Idade < 60)
        classificacao = "Adulto";
    else
        classificacao = "Idoso";

    Console.WriteLine($"Nome: {pessoa.Nome} | Idade: {pessoa.Idade} | Classificação: {classificacao}");
}