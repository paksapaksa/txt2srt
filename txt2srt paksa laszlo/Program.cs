using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using txt2srt;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("feliratok.txt");
        List<Adatok> lista = new List<Adatok>();

        // 4. feladat - beolvasás for ciklussal
        for (int i = 0; i < lines.Length; i += 2)
        {
            string[] ido = lines[i].Split(" - ");

            lista.Add(new Adatok
            {
                Kezdet = ido[0],
                Vege = ido[1],
                Szoveg = lines[i + 1]
            });
        }

        // 5. feladat
        Console.WriteLine("5. feladat - Feliratok száma: " + lista.Count);

        // 7. feladat - legtöbb szóból álló felirat (LINQ)
        var maxFelirat = lista.OrderByDescending(f => f.SzavakSzama()).First();

        Console.WriteLine("7. feladat - Legtöbb szóból álló felirat:");
        Console.WriteLine(maxFelirat.Szoveg);
        Console.WriteLine("Szavak száma: " + maxFelirat.SzavakSzama());

        // 9. feladat - SRT fájl készítés
        List<string> srt = new List<string>();
        for (int i = 0; i < lista.Count; i++)
        {
            srt.Add((i + 1).ToString());
            srt.Add(lista[i].SrtIdo());
            srt.Add(lista[i].Szoveg);
            srt.Add("");
        }

        File.WriteAllLines("felirat.srt", srt);

        Console.WriteLine("SRT fájl elkészült!");
        Console.ReadKey();
    }
}