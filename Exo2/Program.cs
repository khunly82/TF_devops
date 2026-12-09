// string s1;
// int annee;
// string result;
//
// Console.WriteLine("Entrez une année");
// s1 = Console.ReadLine()!;
// int.TryParse(s1, out annee);
// // (est divisible 4 et non divible 100) || divible par 400
// result = (annee % 4 == 0 && annee % 100 != 0) || annee % 400 == 0
//     ? "Bissectile" : "Pas bissectile";
//
// Console.WriteLine(result);

// string s1, s2;
// int nb1, nb2;
//
// Console.WriteLine("Entrez 2 nombres");
// s1 = Console.ReadLine()!;
// s2 = Console.ReadLine()!;
// int.TryParse(s1, out nb1);
// int.TryParse(s2, out nb2);
//
// Console.WriteLine($"Division entière {nb1/nb2}");
// Console.WriteLine($"Modulo {nb1%nb2}");
// Console.WriteLine($"Division {nb1/(double)nb2}");

string s1 = Console.ReadLine()!;
long toCheck = long.Parse(s1[..10]);
int control = int.Parse(s1[^2..]);

Console.WriteLine(toCheck % 97 == control ? "OK" : "KO");
