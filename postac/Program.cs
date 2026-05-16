using postacie;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.ComponentModel.Design;







Postac gracz = new Mag("Artur", 100);
gracz.Imie = "Artur";
gracz.PunktyZycia = 100;
gracz.Poziom = 20;
gracz.PrzedstawSie();

Bron Miecz = new Bron();
Miecz.Nazwa = "Mieczdwureczny";

Wojownik wojownik = new Wojownik("geralt", 100);
wojownik.Poziom = 30;
wojownik.Bron = Miecz;
Mag mag = new Mag("Druid", 100);
mag.Poziom = 80;


var linie = "Mariusz : 100";
var czesci = linie.Split(" : ");
string imie = czesci[1];
int punktyZycia = int.Parse (czesci[1]) ;
Console.WriteLine(imie);
Console.WriteLine(punktyZycia);




Gra mojaGra = new Gra();
mojaGra.Uruchom();






