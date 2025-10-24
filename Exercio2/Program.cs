int Timecasa, Timevisitante;

Console.WriteLine("Quantos gols o time da casa fez");
Timecasa = int.Parse(Console.ReadLine());


Console.WriteLine("Quantos gols o time visitante fez");
Timevisitante = int.Parse(Console.ReadLine());

if(Timecasa > Timevisitante)
{
    Console.WriteLine($"{Timecasa} x {Timevisitante} o Time da casa ganhou");
}
else
{
    Console.WriteLine($"{Timecasa} x {Timevisitante} o Time visitante ganhou");
}