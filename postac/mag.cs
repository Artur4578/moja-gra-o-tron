using System;
using System.Collections.Generic;
using System.Text;

namespace postacie;
class Mag : Postac, ILatajacy

{
    public void Lec()
    {
        Console.WriteLine("Mag leci nad górami");
    }
    public Mag(string imie, int punktyZycia) : base(imie, punktyZycia)
    {
    }
    public override void Atakuj()
    {
        Console.WriteLine($"{Imie} rzuca kulę ognia");
    }

    public int Mana { get; set; }
    public void RzucZaklecie()
    {
        Console.WriteLine($"imie rzuca zaklęcie");
    }
}
