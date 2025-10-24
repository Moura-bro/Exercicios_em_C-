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


