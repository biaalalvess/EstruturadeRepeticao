// See https://aka.ms/new-console-template for more information
Console.Write("Digite a base: ");
int baseNum = int.Parse(Console.ReadLine());

Console.Write("Digite o expoente: ");
int expoente = int.Parse(Console.ReadLine());

int resultado = 1;
int contador = 0;

while (contador < expoente)
{
    resultado *= baseNum;
    contador++;
}

Console.WriteLine("O resultado de " + baseNum + " elevado a " + expoente + " é: " + resultado);