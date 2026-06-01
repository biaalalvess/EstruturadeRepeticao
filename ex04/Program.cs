// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int contador = 1;
double soma = 0;
double nota;

while (contador <= 5)
{
    Console.Write("Digite a nota " + contador + ": ");
    nota = double.Parse(Console.ReadLine());

    soma += nota;
    contador = contador + 1;
}

double media = soma / 5;

Console.WriteLine("Média final: " + media);

if (media >= 6.0)
{
    Console.WriteLine("Aluno aprovado!");
}
else
{
    Console.WriteLine("Aluno reprovado!");
}