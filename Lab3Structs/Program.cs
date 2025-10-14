using System;

struct Worker
{
    public string Name;
    public string Position;
    public double Salary;
}

struct Car
{
    public string Brand;
    public string Color;
    public int Year;
}

struct Student
{
    public string FullName;
    public int Age;
    public double AverageMark;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ===== Завдання 1 =====
        Console.WriteLine("Завдання 1: Знайти працівника з найвищою зарплатою");

        Worker[] workers = new Worker[5];
        for (int i = 0; i < workers.Length; i++)
        {
            Console.WriteLine($"\nПрацівник №{i + 1}");
            Console.Write("Ім’я: ");
            workers[i].Name = Console.ReadLine();
            Console.Write("Посада: ");
            workers[i].Position = Console.ReadLine();
            Console.Write("Зарплата: ");
            workers[i].Salary = double.Parse(Console.ReadLine());
        }

        double maxSalary = workers[0].Salary;
        int indexMax = 0;
        for (int i = 1; i < workers.Length; i++)
        {
            if (workers[i].Salary > maxSalary)
            {
                maxSalary = workers[i].Salary;
                indexMax = i;
            }
        }

        Console.WriteLine($"\nПрацівник з найвищою зарплатою:");
        Console.WriteLine($"{workers[indexMax].Name}, {workers[indexMax].Position}, зарплата {workers[indexMax].Salary} грн");

        // ===== Завдання 2 =====
        Console.WriteLine("\nЗавдання 2: Вивести всі автомобілі червоного кольору");

        Car[] cars = new Car[5];
        for (int i = 0; i < cars.Length; i++)
        {
            Console.WriteLine($"\nАвтомобіль №{i + 1}");
            Console.Write("Марка: ");
            cars[i].Brand = Console.ReadLine();
            Console.Write("Колір: ");
            cars[i].Color = Console.ReadLine();
            Console.Write("Рік випуску: ");
            cars[i].Year = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nАвтомобілі червоного кольору:");
        bool foundRed = false;
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i].Color.ToLower() == "червоний")
            {
                Console.WriteLine($"{cars[i].Brand}, {cars[i].Year} рік");
                foundRed = true;
            }
        }

        if (!foundRed)
            Console.WriteLine("Немає автомобілів червоного кольору.");

        // ===== Завдання 3 =====
        Console.WriteLine("\nЗавдання 3: Порахувати середній бал усіх студентів");

        Student[] students = new Student[5];
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\nСтудент №{i + 1}");
            Console.Write("ПІБ: ");
            students[i].FullName = Console.ReadLine();
            Console.Write("Вік: ");
            students[i].Age = int.Parse(Console.ReadLine());
            Console.Write("Середній бал: ");
            students[i].AverageMark = double.Parse(Console.ReadLine());
        }

        double totalAverage = 0;
        for (int i = 0; i < students.Length; i++)
        {
            totalAverage += students[i].AverageMark;
        }

        double averageAll = totalAverage / students.Length;
        Console.WriteLine($"\nСередній бал усіх студентів: {averageAll:F2}");
    }
}
