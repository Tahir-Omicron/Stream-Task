namespace StreamTask;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }

    public Student(int id, string name, string surname)
    {
        Id = id;
        Name = name;
        Surname = surname;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Surname: {Surname}";
    }
}

class Program
{
    static string filePath = "students.txt";

    static List<Student> ReadStudents()
    {
        List<Student> students = new List<Student>();

        if (!File.Exists(filePath))
        {
            return students;
        }

        FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        StreamReader sr = new StreamReader(fs);
        string text = sr.ReadToEnd();
        sr.Close();
        fs.Close();

        string[] lines = text.Split('\n');
        foreach (string line in lines)
        {
            string cleanLine = line.Trim();
            if (cleanLine == "")
                continue;

            string[] parts = cleanLine.Split(';');
            if (parts.Length == 3 && int.TryParse(parts[0], out int id))
            {
                students.Add(new Student(id, parts[1], parts[2]));
            }
        }

        return students;
    }

    static void SaveStudents(List<Student> students)
    {
        FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        StreamWriter sw = new StreamWriter(fs);

        foreach (Student student in students)
        {
            sw.WriteLine($"{student.Id};{student.Name};{student.Surname}");
        }

        sw.Close();
        fs.Close();
    }

    static void AddStudent()
    {
        Console.Write("Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Duzgun id daxil edin.");
            return;
        }

        List<Student> students = ReadStudents();
        foreach (Student student in students)
        {
            if (student.Id == id)
            {
                Console.WriteLine("Bu id artiq movcuddur.");
                return;
            }
        }

        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Surname: ");
        string surname = Console.ReadLine() ?? "";

        FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
        StreamWriter sw = new StreamWriter(fs);
        sw.WriteLine($"{id};{name};{surname}");
        sw.Close();
        fs.Close();

        Console.WriteLine("Telebe elave edildi.");
    }

    static void DeleteStudent()
    {
        Console.Write("Silinecek id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Duzgun id daxil edin.");
            return;
        }

        List<Student> students = ReadStudents();
        Student? found = null;

        foreach (Student student in students)
        {
            if (student.Id == id)
            {
                found = student;
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("Bu id-li telebe tapilmadi.");
            return;
        }

        students.Remove(found);
        SaveStudents(students);
        Console.WriteLine("Telebe silindi.");
    }

    static void ShowStudents()
    {
        List<Student> students = ReadStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("Telebe yoxdur.");
            return;
        }

        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }
    }

    static void ShowStudentById()
    {
        Console.Write("Axtarilan id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Duzgun id daxil edin.");
            return;
        }

        List<Student> students = ReadStudents();
        foreach (Student student in students)
        {
            if (student.Id == id)
            {
                Console.WriteLine(student);
                return;
            }
        }

        Console.WriteLine("Bu id-li telebe tapilmadi.");
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n1. Student add");
            Console.WriteLine("2. Student delete");
            Console.WriteLine("3. Show students");
            Console.WriteLine("4. Show student by id");
            Console.WriteLine("0. Exit");
            Console.Write("Secim: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    DeleteStudent();
                    break;
                case "3":
                    ShowStudents();
                    break;
                case "4":
                    ShowStudentById();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Yanlis secim.");
                    break;
            }
        }
    }
}
