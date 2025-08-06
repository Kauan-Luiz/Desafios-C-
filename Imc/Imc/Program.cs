using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("------- CALCULO DE IMC ------");

        double peso;
        while (true)
        {
            Console.Write("Digite seu peso em kg (ex: 62.50 ou 62,50): ");
            string pesoInput = Console.ReadLine();
            pesoInput = pesoInput.Replace(".", ",");

            if (double.TryParse(pesoInput, out peso) && peso > 0)
            {
                break; // valor válido, sai do loop
            }

            Console.WriteLine("Peso inválido. Digite um número positivo.");
        }

        double altura;
        while (true)
        {
            Console.WriteLine("---------------------------------");
            Console.Write("Digite sua altura em metros (ex: 1.75 ou 1,75): ");
            string alturaInput = Console.ReadLine();
            alturaInput = alturaInput.Replace(".", ",");

            if (double.TryParse(alturaInput, out altura) && altura > 0)
            {
                break; // valor válido, sai do loop
            }

            Console.WriteLine("Altura inválida. Digite um número positivo.");
        }

        double imc = peso / (altura * altura); // Cálculo do IMC
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Seu IMC é: {imc:F2}");

        if (imc < 18.5)
        {
            Console.WriteLine("Classificação: Abaixo do peso");
        }
        else if (imc < 24.9)
        {
            Console.WriteLine("Classificação: Peso normal");
        }
        else if (imc < 29.9)
        {
            Console.WriteLine("Classificação: Sobrepeso");
        }
        else if (imc < 34.9)
        {
            Console.WriteLine("Classificação: Obesidade grau I");
        }
        else if (imc < 39.9)
        {
            Console.WriteLine("Classificação: Obesidade grau II");
        }
        else
        {
            Console.WriteLine("Classificação: Obesidade grau III (mórbida)");
        }

        Console.WriteLine("---------------------------------");
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();

    }
                 
}
