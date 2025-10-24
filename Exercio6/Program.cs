float media, presenca;

Console.WriteLine("Qual e a sua media?");
media = int.Parse(Console.ReadLine());

Console.WriteLine("Quanto voce tem de Presenca?");
presenca = int.Parse(Console.ReadLine());

if (media >= 7 && presenca >= 75) 
{
    Console.WriteLine("APROVADO");
} else if (media < 7 && media > 3 && presenca >+75)
{
  Console.WriteLine($"Recuperacao");
}
else
{
    Console.WriteLine($"REPROVADO"); 
}