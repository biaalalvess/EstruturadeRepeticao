Console.Write("Digite um número inteiro positivo maior que 20: ");
int numero = int.Parse(Console.ReadLine());

if (numero <= 20)
{
    Console.WriteLine("Número inválido! Digite um valor maior que 20.");
}
else
{
    while (numero >= 0)
    {
        if (numero % 3 == 0)
        {
            Console.WriteLine(numero);
        }

        numero--;
    }
}