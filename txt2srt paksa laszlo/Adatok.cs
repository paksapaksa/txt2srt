using System;
using System.Collections.Generic;
using System.Text;

namespace txt2srt
{
    class Adatok
    {
        public string Kezdet { get; set; }
        public string Vege { get; set; }
        public string Szoveg { get; set; }

        // 6. feladat - szavak száma
        public int SzavakSzama()
        {
            return Szoveg.Split(' ').Length;
        }

        // 8. feladat - SRT idő formátum
        public string SrtIdo()
        {
            return $"00:{Kezdet},000 --> 00:{Vege},000";
        }
    }
}