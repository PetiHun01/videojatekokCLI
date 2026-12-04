using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;

namespace videojatekokCLI
{
    internal class Program
    {
        const string FilePath = "../../../data/videogames.csv";
        static List<Game> games = new List<Game>();
        static void Main(string[] args)
        {
            Load();
            //1
            int rCount = games.Count(g => g.Ertekeles > 4.5);
            Console.WriteLine("4.5-ös értékelés feletti Játékok száma: {0}", rCount);
            Console.WriteLine();
            //2
            Game MaxPlayerGame = games.Find(g => g.AktivJatekosok == games.Max(g => g.AktivJatekosok))!;
            Console.WriteLine("Legtöbb aktív játékossal rendelkező játék: {0} - Aktív Játékosok: {1}", MaxPlayerGame.Cim, MaxPlayerGame.AktivJatekosok);
            Console.WriteLine();
            //3
            Game GameBefore2021 = games.FirstOrDefault(g => g.KiadasDatum < new DateTime(2021, 1, 1))!;
            if(GameBefore2021 != null)
            {
                Console.WriteLine("2021 Január 1 előtt megjelent játék: {0} - Kiadás dátuma: {1}", GameBefore2021.Cim, GameBefore2021.KiadasDatum.ToShortDateString());
            }
            Console.WriteLine();
            //4
            double AverageRating = games.Average(g => g.Ertekeles);
            Console.WriteLine("Játékok átlagos értékelése: {0}", Math.Round(AverageRating, 1));
            Console.WriteLine();
            //5
            Game CyberCity = games.FirstOrDefault(g => g.Cim == "Cyber City 2077")!;
            Console.WriteLine("Az egyetlen Cyber City 2077 nevű játék: {0}", CyberCity);
            Console.WriteLine();
            //6
            List<Game> RPGs = games.Where(g => g.Mufaj == "RPG").ToList();
            Console.WriteLine("RPG játékok:");
            RPGs.ForEach(Console.WriteLine);
            Console.WriteLine();
            Console.WriteLine("RPG játékok, kiadás dátuma Szerint rendezve:");
            foreach (var g in RPGs.OrderBy(g => g.KiadasDatum))
            {
                Console.WriteLine(g);
            } 
            Console.WriteLine();
            //7
            List<Game> TopThree = games.OrderByDescending(g => g.Ertekeles).Take(3).ToList();
            Console.WriteLine("A 3 legjobb értékeléssel rendelkező játék: ");
            TopThree.ForEach(Console.WriteLine);
            Console.WriteLine();
            //8
            List<Game> GamesAfter2022 = games.Where(g => g.KiadasDatum > new DateTime(2022, 12, 31)).ToList();
            double AvgAfter2022 = GamesAfter2022.Average(g => g.AktivJatekosok);
            Console.WriteLine("Atlagos aktív játékosszám a 2022 után kiadott játékoknál: {0}", AvgAfter2022);
            Console.WriteLine();
            //9
            var q = games.GroupBy(g => g.Mufaj);
            foreach (var r in q)
            {
                Console.WriteLine("Műfaj: {0}, Játékok száma: {1}", r.Key, r.Count());
            }
            Console.WriteLine();
            //10
            foreach (var r in q)
            {
                var MaxRatedGame = r.OrderByDescending(g => g.Ertekeles).First();
                //r.ToList().ForEach(Console.WriteLine);
                Console.WriteLine("Műfaj: {0} - Legmagasabb értékeléssel rendelkező játék: {1}", r.Key, MaxRatedGame);
            }
        }

        static void Load()
        {
            using (StreamReader sr = new(FilePath, Encoding.UTF8))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine()!;
                    string[] parts = line.Split(',');
                    string cim = parts[0];
                    string mufaj = parts[1];
                    DateTime kiadasDatum = DateTime.Parse(parts[2]);
                    int aktivJatekosok = int.Parse(parts[3]);
                    double ertekeles = double.Parse(parts[4].Replace('.', ','));
                    Game game = new Game(cim, mufaj, kiadasDatum, aktivJatekosok, ertekeles);
                    games.Add(game);
                }
            }
        }
    }
}
