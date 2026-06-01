// See https://aka.ms/new-console-template for more information
Console.Write("Digite o limite inferior: ");
int inferior = int.Parse(Console.ReadLine());

Console.Write("Digite o limite superior: ");
int superior = int.Parse(Console.ReadLine());

if (superior <= inferior)
{
    Console.WriteLine("O limite superior deve ser maior que o limite inferior.");
}
else
{
    int soma = 0;
    int contador = inferior;

    while (contador <= superior)
    {
        soma += contador;
        contador = contador + 1;
    }

    Console.WriteLine("A soma dos números entre " + inferior + " e " + superior + " é: " + soma);
}