namespace dz8
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите тип транспорта:\n1. Авто\n2. Поезд\n3. Самолет");
            int transportChoice = int.Parse(Console.ReadLine());


            Console.WriteLine("Выберите направление:\n1. From - Днепр, To - Киев, Distance - 592.\n2. From - Запорожье, To - Днепр, Distance - 87.\n3. From - Днепр, To - Харьков, Distance - 218.");
            int routeChoice = int.Parse(Console.ReadLine());


            string from = "";
            string to = "";
            double distance = 0;


            switch (routeChoice)
            {
                case 1: from = "Днепр"; to = "Киев"; distance = 592; break;
                case 2: from = "Запорожье"; to = "Днепр"; distance = 87; break;
                case 3: from = "Днепр"; to = "Харьков"; distance = 218; break;
            }


            Carrier carrier;
            switch (transportChoice)
            {
                case 1: carrier = new Car(from, to, distance); break;
                case 2: carrier = new Train(from, to, distance); break;
                case 3: carrier = new Plane(from, to, distance); break;
                default: throw new Exception("Неверный выбор транспорта");
            }


            Console.WriteLine("Стоимость поездки - " + carrier.GetCost());
            Console.WriteLine("Длительность поездки - " + carrier.GetTime());

            Console.WriteLine();

            Employee emp = new Employee("Ivan", "Manager");
            Client client = new Client("Vasiliy", 1500.50);

            emp.DisplayInfo();
            client.DisplayInfo();


            Publication[] catalog = new Publication[]
        {
            new Book("NameTest1", "AutorTest", 1873, "TextForTest1"),
            new Article("NameTest2", "AutorTest2", "TextForTest2", 5, 2023),
            new ElectronicResource("C# Tutorial", "Smith", "https://learncs.org", "Book about C#"),
        };

            Console.WriteLine("=== Весь каталог ===\n");
            foreach (var item in catalog)
            {
                item.DisplayInfo();
            }

            Console.Write("Введите фамилию автора для поиска: ");
            string lastName = Console.ReadLine();

            Console.WriteLine($"\nРезультаты поиска по автору: {lastName} \n");
            bool found = false;

            foreach (var item in catalog)
            {
                if (item.IsAuthor(lastName))
                {
                    item.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Ничего не найдено.");
            }
        }
    }
}

abstract class Carrier
{
    public string From { get; set; }
    public string To { get; set; }
    public double Distance { get; set; }


    public Carrier(string from, string to, double distance)
    {
        From = from;
        To = to;
        Distance = distance;
    }


    public abstract double GetSpeed();
    public abstract double GetPricePerKm();


    public TimeSpan GetTime()
    {
        double hours = Distance / GetSpeed();
        return TimeSpan.FromHours(hours);
    }


    public double GetCost()
    {
        return Distance * GetPricePerKm();
    }
}


class Car : Carrier
{
    public Car(string from, string to, double distance) : base(from, to, distance) { }


    public override double GetSpeed()
    {
        return 85;
    } 
    public override double GetPricePerKm()
    {
        return 4.25;
    } 
}


class Train : Carrier
{
    public Train(string from, string to, double distance) : base(from, to, distance) { }


    public override double GetSpeed()
    {
        return 70;
    }
    public override double GetPricePerKm()
    {
        return 3.1;
    }
}


class Plane : Carrier
{
    public Plane(string from, string to, double distance) : base(from, to, distance) { }


    public override double GetSpeed()
    {
        return 750;
    }
    public override double GetPricePerKm()
    {
        return 10.5;
    }
}







abstract class Person
{
    protected string name;

    public Person(string name)
    {
        this.name = name;
    }

    public abstract void DisplayInfo();
}

class Employee : Person
{
    private string position;

    public Employee(string name, string position) : base(name)
    {
        this.position = position;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Сотрудник: {name}, должность: {position}");
    }
}
class Client : Person
{
    private double balance;

    public Client(string name, double balance) : base(name)
    {
        this.balance = balance;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Клиент: {name}, баланс: {balance} грн");
    }
}


abstract class Publication
{
    protected string title;
    protected string authorLastName;

    public Publication(string title, string authorLastName)
    {
        this.title = title;
        this.authorLastName = authorLastName;
    }

    public abstract void DisplayInfo();
    public virtual bool IsAuthor(string lastName)
    {
        return authorLastName.Equals(lastName, StringComparison.OrdinalIgnoreCase);
    }
}

// ---------------- Книга -----------------
class Book : Publication
{
    private int year;
    private string publisher;

    public Book(string title, string authorLastName, int year, string publisher)
        : base(title, authorLastName)
    {
        this.year = year;
        this.publisher = publisher;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("=== Книга ===");
        Console.WriteLine($"Название: {title}");
        Console.WriteLine($"Автор: {authorLastName}");
        Console.WriteLine($"Год: {year}");
        Console.WriteLine($"Издательство: {publisher}");
        Console.WriteLine();
    }
}

class Article : Publication
{
    private string journalName;
    private int journalNumber;
    private int year;

    public Article(string title, string authorLastName,
                   string journalName, int journalNumber, int year)
        : base(title, authorLastName)
    {
        this.journalName = journalName;
        this.journalNumber = journalNumber;
        this.year = year;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("=== Статья ===");
        Console.WriteLine($"Название: {title}");
        Console.WriteLine($"Автор: {authorLastName}");
        Console.WriteLine($"Журнал: {journalName}");
        Console.WriteLine($"Номер: {journalNumber}");
        Console.WriteLine($"Год: {year}");
        Console.WriteLine();
    }
}

class ElectronicResource : Publication
{
    private string url;
    private string annotation;

    public ElectronicResource(string title, string authorLastName,
                              string url, string annotation)
        : base(title, authorLastName)
    {
        this.url = url;
        this.annotation = annotation;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("=== Электронный ресурс ===");
        Console.WriteLine($"Название: {title}");
        Console.WriteLine($"Автор: {authorLastName}");
        Console.WriteLine($"Ссылка: {url}");
        Console.WriteLine($"Аннотация: {annotation}");
        Console.WriteLine();
    }
}