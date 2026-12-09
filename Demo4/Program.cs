// string[] eleves = ["Elliot", "John", "Samantha"];
// string[] eveves2 = new string[5];
//
// eveves2[3] = "Khun";
//eveves2[5] = "Mike";

//int[][] tt = [[1, 1, 2, 3], [6, 6, 7]]; 
/*
 * [[1, 1, 2, 3],
 * [5, 6, 7]]
 */

// int[,] mat = new int[2, 3];
// mat[0, 0] = 42;
// mat[1, 2] = 99;
// Console.WriteLine();

// List<string> eleves = [];
// eleves.Add("Khun");
// eleves.AddRange(["Mike", "Elsa", "Khun"]);
// eleves.Remove("Khun");
// eleves.Sort();
// // eleves.Reverse();
// eleves[2] = "Simon"; // [Elsa, Khun, Simon]
// // eleves = eleves.Where(e => e.Contains("n")).ToList();
// Console.WriteLine(eleves.Count); // 3

// Dictionary<string, string> eleves = [];
//
// eleves["1234"] = "Khun";
// eleves["1235"] = "Mike";
// eleves["1236"] = "Elsa";
// eleves["1235"] = "Thierry";
//
// foreach (var kvp in eleves)
// {
//     Console.WriteLine($"mat: {kvp.Key} => {kvp.Value}");
// }

// HashSet<string> eleves = [];
// eleves.Add("Khun");
// eleves.Add("Mike");
// eleves.Add("Khun");
// Console.WriteLine(eleves.Count);

List<string> eleves = ["Khun", "Mike", "Khun"];
eleves = [..new HashSet<string>(eleves)];

Console.WriteLine();

// l = ['Khun', 'Mike', 'Khun']
// l = [*Set(l)] 