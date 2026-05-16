using System;
using System.Collections.Generic;
using System.Text;

namespace postacie;
public abstract class Postac
{
    public string Imie { get; set; }
    public int PunktyZycia { get; set; }
    public int Poziom { get; set; }

    public abstract void Atakuj();
   
    public void LeczSie()
    {
        PunktyZycia += 10;
        Console.WriteLine("LeczSie");
    }
    public void PrzedstawSie()
    {
        Console.WriteLine($"Jestem imie, mam 100 HP");
    }
    public Postac(string imie, int punktyZycia)
    {
        Imie = imie;
        PunktyZycia = punktyZycia;
    }
}
