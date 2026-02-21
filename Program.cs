// var employees = new List<Employee>()
// {
//     new Employee()
//     {
//         Id = 1,
//         FirstName = "Alijon",
//         LastName = "Zabirov",
//         Age = 24, 
//         PhoneNumber = "881667007",
//         Salary = 4000
//     },
//     new Employee()
//     {
//         Id = 2,
//         FirstName = "Nurullo",
//         LastName = "Sulaymonov",
//         Age = 30, 
//         PhoneNumber = "908765432",
//         Salary = 8000
//     },
//     new Employee()
//     {
//         Id = 3,
//         FirstName = "Shodmon",
//         LastName = "Inoyatzoda",
//         Age = 26, 
//         PhoneNumber = "987009988",
//         Salary = 7800
//     },

// };


// var newEmployees = new List<Employee>()
// {
//     new Employee()
//     {
//         Id = 4,
//         FirstName = "Kamron",
//         LastName = "Rahimov",
//         Age = 28,
//         PhoneNumber = "900000001",
//         Salary = 5000
//     },
//     new Employee()
//     {
//         Id = 5,
//         FirstName = "Madina",
//         LastName = "Karimova",
//         Age = 23,
//         PhoneNumber = "900000002",
//         Salary = 4500
//     }
// };

// // вот здесь используется AddRange
// employees.AddRange(newEmployees);

// List<Employee> employees1 = employees.OrderBy(emp => emp.Salary).ToList();
// employees.RemoveAll(emp => emp.Age < 25);
// var rich = employees.FindAll(emp => emp.Salary >= 5000);

// var id3 = employees.FirstOrDefault(emp => emp.Id == 3);
// if(id3 != null)
// {
//     employees.Remove(id3);
// }

// var poiskj = employees.Exists(emp => emp.FirstName == "Jura");
// if (!poiskj)
// {
//     var Jura = new Employee
//     {
//         Id = 6,
//         FirstName = "Jura",
//         LastName = "Karimov2",
//         Age = 24,
//         PhoneNumber = "900009902",
//         Salary = 4600
//     };
//     employees.Insert(1, Jura);
// }

// var InsertRange = new List<Employee>()
// {
//     new Employee
//     {
//         Id = 7,
//         FirstName = "Jura22",
//         LastName = "Karimov2",
//         Age = 24,
//         PhoneNumber = "900009902",
//         Salary = 4600
//     },

//     new Employee
//     {
//         Id = 8,
//         FirstName = "Jura3",
//         LastName = "Karimov3",
//         Age = 24,
//         PhoneNumber = "900009902",
//         Salary = 4600
//     },

//     new Employee
//     {
//         Id = 9,
//         FirstName = "Jura2",
//         LastName = "Karimov1",
//         Age = 24,
//         PhoneNumber = "900009902",
//         Salary = 4600
//     }


// };

// employees.InsertRange(0,InsertRange);

// foreach ( var item in employees)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName}");
// }


//hometask

var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };

var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
var numbersB = new List<int>() { 2, 3, 5 };

var letters = new List<string>() { "A", "B", "C", "D" };

var values = new List<int>() { 10, 20, 30, 40, 50 };

var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };

var clearList = new List<int>() { 1, 2, 3 };

var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };

var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };

var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };

//task1
int lastindex = numbers.LastIndexOf(2);
System.Console.WriteLine(lastindex);

//task2

bool allExist = true;
foreach (var item in numbersB)
{
    if (!numbersA.Contains(item))
        allExist = false;
    break;
}
System.Console.WriteLine(allExist);

//task3

letters.Reverse();
foreach (var item in letters)
{
    System.Console.Write(item + " ");
}
System.Console.WriteLine(" ");
//task4
System.Console.WriteLine("Before clear: "+!clearList.Any());
clearList.Clear();
System.Console.WriteLine("After clear: "+ !clearList.Any());
//task5
var subList = values.GetRange(1, 3);

System.Console.WriteLine(string.Join(" ", subList));
//6

mixedNumbers.Sort();
foreach (var item in mixedNumbers)
{
    System.Console.Write(item + ", ");
}
mixedNumbers.Reverse();
foreach (var item in mixedNumbers)
{
    System.Console.Write(item + ", ");
}
//7
System.Console.WriteLine("before: "+clearList.Count);
 clearList.Clear();
 System.Console.WriteLine("after: "+clearList.Count);

 //8
 System.Console.WriteLine("min: "+minMaxList.Min());
 System.Console.WriteLine("max: "+minMaxList.Max());
 //9
 foreach(var item in conditionList)
{
    if (item % 2 != 0)
    {
        System.Console.Write(item+" ");
    }
}
//10
