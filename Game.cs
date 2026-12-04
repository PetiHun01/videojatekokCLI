using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace videojatekokCLI
{
    internal class Game
    {
        string cim;
        string mufaj;
        DateTime kiadasDatum;
        int aktivJatekosok;
        double ertekeles;

        public override string ToString()
        {
            return $"{cim} ({mufaj}) - {kiadasDatum.ToShortDateString()} - {aktivJatekosok} aktív játékos - Értékelés: {ertekeles}";
        }
        public Game(string cim, string mufaj, DateTime kiadasDatum, int aktivJatekosok, double ertekeles)
        {
            this.cim = cim;
            this.mufaj = mufaj;
            this.kiadasDatum = kiadasDatum;
            this.aktivJatekosok = aktivJatekosok;
            this.ertekeles = ertekeles;
        }

        public string Cim { get => cim; set => cim = value; }
        public string Mufaj { get => mufaj; set => mufaj = value; }
        public DateTime KiadasDatum { get => kiadasDatum; set => kiadasDatum = value; }
        public int AktivJatekosok { get => aktivJatekosok; set => aktivJatekosok = value; }
        public double Ertekeles { get => ertekeles; set => ertekeles = value; }
    }
}
