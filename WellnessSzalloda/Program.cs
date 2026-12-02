using WellnessSzalloda;
Console.WriteLine("Adatok beolvasása a foglalasok.txt");
Console.WriteLine();

List<Foglalas> foglalasok = new List<Foglalas>();
string[] sorok = File.ReadAllLines("foglalasok.txt");

for (int i = 1; i < sorok.Length; i++)
{
    if (!string.IsNullOrWhiteSpace(sorok[i]))
    {
        foglalasok.Add(new Foglalas(sorok[i]));
                  
    }
}

Console.WriteLine("Rogzitett Szállodai foglalasok:");
foreach (Foglalas f in foglalasok)
{
    Console.WriteLine(f);
}

int Teljesbevetel = foglalasok.Sum(y => y.Fizetendoosszeg());
int legrovidebb = foglalasok.Min(y => y.EjszakakSzama);
int leghosszabb = foglalasok.Max(y => y.EjszakakSzama);
double atlagejszakak = foglalasok.Average(y => y.EjszakakSzama);
Foglalas legtobbetFizeto = foglalasok.OrderByDescending(y => y.Fizetendoosszeg()).First();
int wellnesdb = foglalasok.Count(y => y.WellnesCSomag);

Console.WriteLine("Összesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {Teljesbevetel} ");
Console.WriteLine($"Legrövidebb tartózkodás: {legrovidebb} leghosszabb tartózkodás: {leghosszabb}");
Console.WriteLine($"Átlagos tartózkodási idő: {atlagejszakak} ");
Console.WriteLine($"Legtöbbet fizető vendég: {legtobbetFizeto.VendegNeve} ({legtobbetFizeto.Fizetendoosszeg()} Ft)");
Console.WriteLine($"Wellness csomagos foglalások száma:  {wellnesdb} ");

Console.WriteLine();
Console.WriteLine("LAKOSZTALY foglalások:");
foreach (Foglalas f in foglalasok.Where(f => f.szobatipus == "LAKOSZTALY"))
{
    Console.WriteLine($"{f.VendegNeve} ({f.EjszakakSzama} éjszaka)");
}

bool volt = foglalasok.Any(y => y.Fizetendoosszeg() > 200000);

Console.WriteLine("Eldöntés:");
Console.WriteLine($"Volt 200 000 Ft feletti foglalás: {volt} ");
    