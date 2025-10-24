int opcao;
void opcao1()
{
    float salario, gasto;



    Console.WriteLine("Digite seu Salario:");
    salario = float.Parse(Console.ReadLine());


    Console.WriteLine("Digite seus Gastos");

    Console.WriteLine("Gasto");
    gasto = float.Parse(Console.ReadLine());

    if (salario > gasto)
    {
        Console.WriteLine("Seu saldo esta Positivo");
    }
    else
    {
        Console.WriteLine("Seu saldo esta negativo");
    }
}

void opcao2()
{
    int Timecasa, Timevisitante;

    Console.WriteLine("Quantos gols o time da casa fez");
    Timecasa = int.Parse(Console.ReadLine());


    Console.WriteLine("Quantos gols o time visitante fez");
    Timevisitante = int.Parse(Console.ReadLine());

    if (Timecasa > Timevisitante)
    {
        Console.WriteLine($"{Timecasa} x {Timevisitante} o Time da casa ganhou");
    }
    else
    {
        Console.WriteLine($"{Timecasa} x {Timevisitante} o Time visitante ganhou");
    }
}

void opcao3()
{
    float medida;
    float Isóscele = 2;
    float Equilátero = 3;

    Console.WriteLine("Quantos lados iguas seun triangulo possui?");
    medida = float.Parse(Console.ReadLine());

    if (medida == Equilátero)
    {
        Console.WriteLine("Seu triangulo e Equilátero");
    }
    else if (medida == Isóscele)
    {
        Console.WriteLine("Seu triangulo e Isóscele");
    }
    else
    {
        Console.WriteLine("Seu triangulo e Escaleno");
    }
}

void opcao4()
{
    int senha;
    int tentativa;

    Console.WriteLine("Qual e a sua Senha?");
    senha = int.Parse(Console.ReadLine());

    if (senha == 1234)
    {
        Console.WriteLine("ACESSO PERMITIDO.");
    }
    else
    {
        Console.WriteLine("ACESSO NEGADO.");
    }
}

void opcao5()
{
    float preco = 0.30f;
    float desconto = 0.25f;
    float compra;
    int macas;

    Console.WriteLine("Quantas macas voce quer comprar?");
    macas = int.Parse(Console.ReadLine());

    if (macas < 12)
    {
        compra = macas * preco;
        Console.WriteLine($"{macas}macas por R$:{compra}");
    }
    else
    {
        compra = macas * desconto;
        Console.WriteLine($"{macas} macas por R$:{compra}");
    }

}

void opcao6()
{
    float media, presenca;

    Console.WriteLine("Qual e a sua media?");
    media = int.Parse(Console.ReadLine());

    Console.WriteLine("Quanto voce tem de Presenca?");
    presenca = int.Parse(Console.ReadLine());

    if (media >= 7 && presenca >= 75)
    {
        Console.WriteLine("APROVADO");
    }
    else if (media < 7 && media > 3 && presenca > +75)
    {
        Console.WriteLine($"Recuperacao");
    }
    else
    {
        Console.WriteLine($"REPROVADO");
    }
}


Console.Clear();
Console.WriteLine($"-------------------------");
Console.WriteLine($"    Seja Bem vindo       ");
Console.WriteLine($"-------------------------");
Console.WriteLine();
Console.WriteLine();

Thread.Sleep(1500);
Console.Clear();
Console.WriteLine($"Opcoes de funcao");
Console.WriteLine();

do
{
    Console.WriteLine("01 - Controle de gastos");
    Console.WriteLine("02 - Placar");
    Console.WriteLine("03 - Triangulos");
    Console.WriteLine("04 - Indentificador de Senha");
    Console.WriteLine("05 - Macas");
    Console.WriteLine("06 - Media");
    Console.WriteLine("07 - Sair");
    Console.WriteLine();
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            opcao1();
            break;
        case 2:
            opcao2();
            break;
        case 3:
            opcao3();
            break;
        case 4:
            opcao4();
            break;
        case 5:
            opcao5();
            break;
        case 6:
            opcao6();
            break;
        case 7:
            Console.WriteLine($"Saindo do sistema...");
            break;
        default:
            Console.WriteLine($"Opção inválida! Tente novamente.");
            break;
    }

    Thread.Sleep(1000);
    Console.WriteLine($"Digite <ENTER> para continuar....");
    Console.ReadLine();
  

} while (opcao != 7);
