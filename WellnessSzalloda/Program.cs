using WellnessSzalloda;
Console.WriteLine("Adatok beolvasása a foglalasok.txt");
Console.WriteLine();

List<Foglalas> foglalasok = new List<Foglalas>();
string[] sorok = File.ReadAllLines