float medida;
float Isóscele = 2;
float Equilátero = 3;

Console.WriteLine("Quantos lados iguas seun triangulo possui?");
medida = float.Parse(Console.ReadLine());

if (medida == Equilátero)
{
    Console.WriteLine("Seu triangulo e Equilátero");
}else if(medida == Isóscele)
{
     Console.WriteLine("Seu triangulo e Isóscele");
}
else
{
     Console.WriteLine("Seu triangulo e Escaleno");
}