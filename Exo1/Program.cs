int nb1, nb2;

string s1 = Console.ReadLine()!;
string s2 = Console.ReadLine()!;

// // methode 1 int.Parse
nb1 = int.Parse(s1);
nb2 = int.Parse(s2);

// methode 2 int.TryParse
// int.TryParse(s1, out nb1);
// int.TryParse(s2, out nb2);

Console.WriteLine(nb1 + nb2);