using postacie;
using System;
using System.Collections.Generic;
using System.Text;

public class Gra
{
    List<Postac> lista = new List<Postac>();
    public void PokazMenu()
    {
        Console.WriteLine("------MENU------");
        Console.WriteLine("'1' stwoz nowa postac");
        Console.WriteLine("'2' pokaz liste postaci");
        Console.WriteLine("'3' zapisz");
        Console.WriteLine("'4' wczytaj");
        Console.WriteLine("'koniec' aby zakończyć");
    }
    public void Odczyt()
        {
        try
        {
            using (StreamReader sr = new StreamReader("plik.txt"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

        }
        catch (FileNotFoundException e)
        {
            Console.WriteLine($"Plik nie został znaleziony: {e.Message}");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Błąd odczytu pliku: {e.Message}");
        }
    }
    public void Zapis()
    {
        try
        {
            using (StreamWriter sw = new StreamWriter("plik.txt"))
            {
                foreach (Postac item in lista)
                {
                    sw.WriteLine($"{ item.Imie} + { item.PunktyZycia}");
                }
                Console.WriteLine("Zapisano");
               
            }
        }
        catch (IOException e)
        {
            Console.WriteLine("Błąd zapisu: " + e.Message);
        }
    }
    public void Uruchom()
    {
        while (true)
        {
            
            PokazMenu();
            
            
            Console.WriteLine("------------------------");
            var zadanie = Console.ReadLine();
            if (zadanie == "koniec")
            {
                { break; }
            }
            if (zadanie == "2")
            {
                foreach (Postac item in lista)
                {
                    Console.WriteLine(item.Imie + ":" + " " + item.PunktyZycia);
                }
                
            }
            if (zadanie=="1")
            {
                while (true)
                {
                    Console.WriteLine("Podaj Imie postaci:");
                    var text = Console.ReadLine();
                    if (text == "koniec")
                    { break; }

                    Console.WriteLine("Podaj klase postaci:");
                    var slowo = Console.ReadLine();
                    if (slowo == "Mag")
                    {
                        Mag Mag2 = new Mag(text, 150);
                        lista.Add(Mag2);

                    }

                    if (slowo == "Wojownik")
                    {
                        Wojownik Wojownik2 = new Wojownik(text, 200);
                        lista.Add(Wojownik2);

                    }

                    Console.WriteLine(text);
                }
            }
            if (zadanie =="3")
            {
                Zapis();
            }
            if (zadanie =="4")
            {
                Odczyt();
            }


        }
    }
}