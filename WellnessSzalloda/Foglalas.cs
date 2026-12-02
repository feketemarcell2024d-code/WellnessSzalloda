using System;
using System.Collections.Generic;
using System.Text;

namespace WellnessSzalloda
{
    public class Foglalas
    {
        public string VendegNeve { get; set; }

        public string szobatipus { get; set; }

        public int EjszakakSzama { get; set; }

        public int VendegekSzama { get; set; }

        public bool WellnesCSomag { get; set; }

        public Foglalas(string sor)
        {
            string[] adatok = sor.Split(';');

            VendegNeve = adatok[0];
            szobatipus = adatok[1];
            EjszakakSzama = int.Parse(adatok[2]);
            VendegekSzama = int.Parse(adatok[3]);
            WellnesCSomag = bool.Parse(adatok[4]);

        }
        public int Fizetendoosszeg()
        {
            int szobaDij = 0;

            if(szobatipus == "STANDARD")
          
            {
                szobaDij = 22000;
            }
            else if (szobatipus == "Lakosztaly")
            {
                szobaDij = 38000;
            }
            

            if(EjszakakSzama >=5)
            {
                vegosszeg = (int)(vegosszeg * 0.9);
            }

            if (WellnesCSomag)
            {
                vegosszeg += 4500 * EjszakakSzama * VendegekSzama;
            }
            int vegosszeg = szobaDij * EjszakakSzama;
            return vegosszeg;
        }
        public override string ToString()
        {
            string wellnessSzoveg = WellnesCSomag ? "Wellnessel" : "Wellness nélkül";
            return $"{VendegNeve} ({szobatipus}): {EjszakakSzama} éjszaka, {VendegekSzama} fő [{wellnessSzoveg}] - Fizetendő: {Fizetendoosszeg()} Ft";
        }

    }
}
