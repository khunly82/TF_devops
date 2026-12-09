int nb = 42; // 42
Console.WriteLine(nb++); // 42
Console.WriteLine(nb);// 43 
Console.WriteLine(++nb); // 44

nb *= 2; // <=> nb = nb * 2
Console.WriteLine(nb); // 88
nb >>= 2;
Console.WriteLine(nb); // 22

Console.WriteLine(nb > 17); // true
Console.WriteLine(nb > 17 && nb < 20); // false
Console.WriteLine(nb > 17 || nb < 20); // true
Console.WriteLine(nb > 17 ^ nb < 25); // false

// ternaire
string minOuMaj = nb < 18 ? "Mineur" : "Majeur";
Console.WriteLine(minOuMaj);

int? promo = null;
int montant = 120;

// coalesce
Console.WriteLine(montant - (montant * (promo ?? 0) / 100));


var nb2 = 3;

string test = nb2 is double ? "double" : "pas double";
Console.WriteLine(test);