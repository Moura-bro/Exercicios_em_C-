int opcao;

Console.Clear();
Console.WriteLine($"-------------------------");
Console.WriteLine($"       Bem vindo         ");
Console.WriteLine($"          Ao             ");
Console.WriteLine($"    Egincho Lanches      ");
Console.WriteLine($"-------------------------");
Console.WriteLine();
Console.WriteLine();

Thread.Sleep(1500);
Console.Clear();
Console.WriteLine($"Cardápio do Egincho");
Console.WriteLine();

do
{
    Console.WriteLine($"01 - X-Gincho ............... R$ 56,78");
    Console.WriteLine($"02 - X-Ratão  ............... R$ 45,89");
    Console.WriteLine($"03 - X-Calota ............... R$ 78,98");
    Console.WriteLine($"04 - X-Linguiça ............. R$ 12,00");
    Console.WriteLine($"05 - Batata     ............. R$ 04,00");
    Console.WriteLine($"06 - Sair");
    Console.WriteLine();
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Opção escolhida: X-Gincho");
            break;
        case 2:
            Console.WriteLine($"Opção escolhida: X-Ratão");
            break;
        case 3:
            Console.WriteLine($"Opção escolhida: X-Calota");
            break;
        case 4:
            Console.WriteLine($"Opção escolhida: X-Linguiça");
            break;
        case 5:
            Console.WriteLine($"Opção escolhida: Batata");
            break;
        case 6:
            Console.WriteLine($"Saindo do sistema...");
            break;
        default:
            Console.WriteLine($"Opção inválida! Tente novamente.");
            break;
    }

    Thread.Sleep(1000);
    Console.WriteLine($"Digite <ENTER> para continuar....");
    Console.ReadLine();
  

} while (opcao != 6);
