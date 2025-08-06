


Console.WriteLine("-------Calculadora--------");


double input1;
while (true)
{
    Console.Write("Digite o primeiro número: ");
    string entrada1 = Console.ReadLine();

    if (double.TryParse(entrada1, out input1))
    {
        break;
    }

    Console.WriteLine("Digite um Numero!.");
}

double input2;
while (true)
{
    Console.WriteLine("--------------------------");
    Console.Write("Digite o segundo número: ");
    string entrada2 = Console.ReadLine();

    if (double.TryParse(entrada2, out input2))
    {
        break;
    }

    Console.WriteLine("Digite um Numero!.");
}



int operacao;

while (true)
{
    Console.WriteLine("--------------------------");
    Console.WriteLine("Digite a operação que deseja fazer: ");
    Console.WriteLine("1 - +");
    Console.WriteLine("2 - -");
    Console.WriteLine("3 - /");
    Console.WriteLine("4 - *");
    Console.Write("Sua escolha: ");
    

    string inputOperacao = Console.ReadLine();

    if (int.TryParse(inputOperacao, out operacao) && operacao >= 1 && operacao <= 4)
    {
        if (operacao == 1) 
        {
            Console.WriteLine("***************************");
            Console.WriteLine($"Resultado: {input1 + input2}");
            break;
        }
        else if (operacao == 2)
        {
            Console.WriteLine("***************************");
            Console.WriteLine($"Resultado: {input1 - input2}");
            break;
        }
        else if (operacao == 3)
        {
            if (input2 != 0)
            {
                Console.WriteLine("***************************");
                Console.WriteLine($"Resultado: {input1 / input2}");
                break;
            }
            else
            {
                Console.WriteLine("***************************");
                Console.WriteLine("Divisão por zero não é permitida.");
                continue;
            }
        }
        else if (operacao == 4)
        {
            Console.WriteLine("***************************");
            Console.WriteLine($"Resultado: {input1 * input2}");
            break;
        }
    }

    Console.WriteLine("Operação inválida. Digite um número entre 1 e 4.");
}
Console.WriteLine("***************************");
Console.WriteLine("Pressione qualquer tecla para sair...");
Console.ReadKey();


