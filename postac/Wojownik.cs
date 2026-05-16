using System;
using System.Collections.Generic;
using System.Text;

namespace postacie;
public class Wojownik : Postac
{
   
    public Wojownik(string imie, int punktyZycia) : base(imie, punktyZycia)
    {
    }
    public override void Atakuj()
    {
        Console.WriteLine($"{Imie} atakuje mieczem");
    }
    public int Siła { get; set; }
    public Bron Bron { get; set; }


    public void AtakMieczem()
    {
        Console.WriteLine($"imie atakuje mieczem");
    }
    
}