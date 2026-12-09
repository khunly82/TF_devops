// // // déclaration de variables
// // int nb1, nb2;
// // // affectation
// // nb1 = 8;
// // nb2 = 42;
// // // intialisation (déclartion + affectation)
// // string nom = "Khun";
// // // Déclaration d'une constant
// // // variable non modifiables
// // const float PI = 3.14f;
// //
// // // (output) afficher qque chose
// // Console.WriteLine(nom);
// // Console.WriteLine(PI);
// //
// // // (inputs)
// // string entree = Console.ReadLine()!;
// // Console.WriteLine("Bonjour " + entree + " !");
// // Console.WriteLine($"Bonjour {entree} !");
// // Console.WriteLine(@$"
// // Bonjour {entree} !
// // Comment ça va ?
// // ");
// //
// // Console.WriteLine("Entrez votre age");
// // string age = Console.ReadLine()!;
// // // int.Parse transforme un string en int 
// // int ageDans15Ans = int.Parse(age) + 15;
// // Console.WriteLine($"Dans 15 ans vous aurez {ageDans15Ans} ans");
// //
// // // type nullable
// // int? nb = null;
// // // type cts
// // // Int32 nb2 = 44;
//
// // double nb = 0.1;
// // Console.WriteLine(nb); // 0.1
// // Console.WriteLine(nb * 3); // 0,30000000000000004
// // Console.WriteLine(nb * 5); // 0.5
// // decimal d = 0.1m;
// // Console.WriteLine(d); // 0.1
// // Console.WriteLine(d * 3); // 0,3
// // Console.WriteLine(d * 5); // 0.5
// //
// // int n = 2_000_000_000;
// // Console.WriteLine(n * 2); // 4000000000
// //
// //
// // int a = 42;
// // int[] b = [1, 2, 3];
// //
// // int aa = a;
// // aa = 45;
// // Console.WriteLine(a); // 42
// //
// // int[] bb = b;
// // bb[2] = 42;
// // Console.WriteLine(string.Join(' ',b));
// // Console.WriteLine(string.Join(' ', bb));
//
// Console.WriteLine("Entrez votre date de naissance (ISO8604)");
// string date_s = Console.ReadLine()!;
// DateTime date = DateTime.Parse(date_s);
// DateTime today = DateTime.Today; // ajd
// Console.WriteLine($"Vous né un {date.DayOfWeek}");
// Console.WriteLine($"Il était {date.Hour} h");
// Console.WriteLine($"Vous etes il y a {(today - date).TotalDays} jours");
//
int b = 42;
// conversion implicite
double d = b;
d = d + 0.5; //42.5
// conversion explicite
int c = (int)d; // 42
Console.WriteLine(Math.Round(d)); // 43
d = d + 1;
Console.WriteLine(Math.Round(d)); // 44