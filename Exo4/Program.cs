// F0 et F1
// double nb1 = 0, nb2 = 1;
// Console.WriteLine($"F0 -> {nb1}");
// Console.WriteLine($"F1 -> {nb2}");
//
// for (int i = 2; i < 100; i++)
// {
//     Console.WriteLine($"F{i} -> {nb1 + nb2}");
//     (nb1, nb2) = (nb2, nb1 + nb2);
// }

// int a = 42;
// int b = 43;
// (a, b) = (b, a);

// for (int table = 1; table <= 5; table++)
// {
//     Console.WriteLine($"Table de {table}");
//     for (int multiplicateur = 1; multiplicateur <= 20; multiplicateur++)
//     {
//         Console.WriteLine($"{table} X {multiplicateur} = {table * multiplicateur}");
//     }
// }

for (decimal i = 0; i <= 20; i += 0.1m)
{
    Console.WriteLine(i);
}
