int senha;
int tentativa; 

Console.WriteLine("Quantos lados iguas seun triangulo possui?");
senha = int.Parse(Console.ReadLine());

if(senha == 1234)
{
    Console.WriteLine("ACESSO PERMITIDO.");
}
else
{
  Console.WriteLine("ACESSO NEGADO.");
}