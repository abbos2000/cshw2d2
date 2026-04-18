// using cshw2d2;

// var s = new Calculator(10,5);
//  System.Console.WriteLine(s.Division());
//  System.Console.WriteLine(s.Subract());
//  System.Console.WriteLine(s.Multiplication());
//  System.Console.WriteLine(s.Sum());


using cshw2d2;

// Diagram[] users =
// {
//     new Diagram("abbos","Gulov","Boss","7777"),
//     new Diagram("Rizo","Akramov","RizoChar23","1234"),
//     new Diagram("Muhammad","Azimjonov","Akmaljanets","1234"),
//     new Diagram("Behruz","Mukimov","Mukimjon","1234"),
// };

// System.Console.WriteLine("Enter Your Name");
// string userName = Console.ReadLine();
// System.Console.WriteLine("Enter your password");
// string Password = Console.ReadLine();
// foreach (Diagram item in users)
// {
//     if (item.Login(userName,Password))
//     {
//         System.Console.Write("Login is successfull");
//         item.GetInfo();
//         break;
//     }
//     else
//     {
//         System.Console.WriteLine("Login is failed");
//     }
// } 

//task2
// User[] users = new User[]
// {
//     new User("Shahrom","Sharipov","shahrom","123"),
//     new User("Ali","Karimov","ali","111"),
//     new User("Zarina","Saidova","zarina","222"),
//     new User("Rustam","Rahimov","rustam","333"),
//     new User("Olim","Yusufov","olim","444")
// };

// while (true)
// {
//     Console.Write("Enter username: ");
//     string username = Console.ReadLine();

//     Console.Write("Enter password: ");
//     string password = Console.ReadLine();

//     bool isFound = false;

//     foreach (var user in users)
//     {
//         if (user.Login(username, password))
//         {
//             Console.WriteLine($"Login successful! Welcome, Mr./Ms. {user.FirstName} {user.LastName}");
//             isFound = true;
//             break;
//         }
//     }

//     if (!isFound)
//     {
//         Console.WriteLine("Login failed!");
//     }

//     Console.WriteLine("----------------------");
// }

//task3
// Student s1 = new Student(1, "Shahrom", 20, 4.5);
// Student s2 = new Student(2, "Ali", 19, 3.8);

// s1.GetInfo();
// Console.WriteLine("Excellent: " + s1.IsExcellentStudent());

// s2.GetInfo();
// Console.WriteLine("Excellent: " + s2.IsExcellentStudent());

//task4
// Order order1 = new Order(101, "Laptop", 2, 2500.0m);
// Order order2 = new Order("Smartphone", 5);
// Order order3 = new Order("Headphones", 120.5m);

// Console.WriteLine("Order Information:");
// order1.DisplayInfo();
// order2.DisplayInfo();
// order3.DisplayInfo();