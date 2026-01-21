//Task 1
// var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };
// Console.WriteLine(numbers.LastIndexOf(2)); 

//Task 2
// var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
// var Numbers = numbersB.All(n => numbersA.Contains(n));
// Console.WriteLine(Numbers);

//Task 3
// var letters = new List<string>() { "A", "B", "C", "D" };
// letters.Reverse();

//Task 4
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// var clearList = new List<int>() { 10, 20, 30, 40, 50 };
// Console.WriteLine("До очистки: " + (clearList.Count == 0));
// clearList.Clear();
// Console.WriteLine("После очистки: " + (clearList.Count == 0));

//Task 5
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// var subList = values.GetRange(1, 3);
// Console.WriteLine($"[{string.Join(", ", subList)}]");

//Task 6
// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
// var asc = mixedNumbers.OrderBy(x => x).ToList();
// var desc = mixedNumbers.OrderByDescending(x => x).ToList();
// Console.WriteLine("По возрастанию:  [" + string.Join(", ", asc) + "]");
// Console.WriteLine("По убыванию:    [" + string.Join(", ", desc) + "]");

//Task 7
// var clearList = new List<int>() { 1, 2, 3 };
// Console.WriteLine("До очистки: " + clearList.Count);
// clearList.Clear();
// Console.WriteLine("После очистки: " + clearList.Count);

//Task 8
// var MinMaxList = new List<int>(){12, 3, 45, 7, 19 };
// Console.WriteLine(MinMaxList.Min());
// Console.WriteLine(MinMaxList.Max());

//Task 9
// var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
// conditionList.RemoveAll(x => x % 2 == 0);
// Console.WriteLine( string.Join(", ", conditionList) );


// Task 10
// var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };
// Random random = new();
// var newrandomlist = shuffleList.OrderBy(num => random.Next());
// foreach(var i in newrandomlist)
// {
//     System.Console.WriteLine(i);
// }
