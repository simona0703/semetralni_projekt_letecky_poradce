string again = "a";
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("=======================================");
    Console.WriteLine("=============Simona Veselá=============");
    Console.WriteLine("=======================================");
    Console.WriteLine("===========Semestrální práce===========");
    Console.WriteLine("=======================================");
    Console.WriteLine("============Letecký poradce============");
    Console.WriteLine("=======================================");
    Console.WriteLine();
    
    Console.Write("Pro opakování programu stiskněte klávesu a. a následně klávesu enter");
    again = Console.ReadLine() ?? "";
}