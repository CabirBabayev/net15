using System.Text;
List<Student> students = new List<Student>()//это я с ии взял чтобы время не тратить
{
    new Student(){ Id = 1, FirstName = "Ali", LastName = "Aliyev", Age = 18, AverageMark = 91.5 },
    new Student(){ Id = 2, FirstName = "Murad", LastName = "Hasanov", Age = 19, AverageMark = 87.2 },
    new Student(){ Id = 3, FirstName = "Aysel", LastName = "Mammadova", Age = 20, AverageMark = 95.3 },
    new Student(){ Id = 4, FirstName = "Leyla", LastName = "Karimova", Age = 18, AverageMark = 89.4 },
    new Student(){ Id = 5, FirstName = "Rashad", LastName = "Safarov", Age = 21, AverageMark = 78.8 },
    new Student(){ Id = 6, FirstName = "Nigar", LastName = "Huseynova", Age = 20, AverageMark = 92.7 },
    new Student(){ Id = 7, FirstName = "Tural", LastName = "Abbasov", Age = 19, AverageMark = 83.9 },
    new Student(){ Id = 8, FirstName = "Gunel", LastName = "Ismayilova", Age = 22, AverageMark = 90.1 },
    new Student(){ Id = 9, FirstName = "Elvin", LastName = "Rahimov", Age = 18, AverageMark = 76.5 },
    new Student(){ Id = 10, FirstName = "Sabina", LastName = "Jafarova", Age = 21, AverageMark = 97.6 }
};
string textFile = "Students.txt";
string binaryFile = "Students2.txt";
using (FileStream fs = new(textFile, FileMode.Create))
using (StreamWriter sw = new StreamWriter(fs, Encoding.Unicode))
{
    foreach (Student s in students)
    {
        sw.WriteLine($"{s.Id} {s.FirstName} {s.LastName} {s.Age} {s.AverageMark}");
    }
}
Console.WriteLine("Fayl s stream");
using (FileStream fs = new(textFile, FileMode.Open))
{
    using (StreamReader sr = new StreamReader(fs, Encoding.Unicode))
    {
        string txt = sr.ReadToEnd();
        Console.WriteLine(txt);
    }
}
using (FileStream fs = new(binaryFile, FileMode.Create))
using (BinaryWriter bw = new BinaryWriter(fs, Encoding.Unicode))
{
    bw.Write(students.Count);
    foreach (Student s in students)
    {
        bw.Write(s.Id);
        bw.Write(s.FirstName);
        bw.Write(s.LastName);
        bw.Write(s.Age);
        bw.Write(s.AverageMark);
    }
}
Console.WriteLine();
Console.WriteLine("Fayl s binary");
using (FileStream fs = new(binaryFile, FileMode.Open))
using (BinaryReader br = new BinaryReader(fs, Encoding.Unicode))
{
    int count = br.ReadInt32();
    for (int i = 0; i < count; i++)
    {
        Student s = new Student();
        s.Id = br.ReadInt32();
        s.FirstName = br.ReadString();
        s.LastName = br.ReadString();
        s.Age = br.ReadInt32();
        s.AverageMark = br.ReadDouble();
        Console.WriteLine($"{s.Id} {s.FirstName} {s.LastName} {s.Age} {s.AverageMark}");
    }
}
class Student
{
    public int Id;
    public string FirstName;
    public string LastName;
    public int Age;
    public double AverageMark;
}
//1) IDisposable нужен для освобождения ресурсов, например файлов и потоков
//2) using автоматически вызывает Dispose() и закрывает файл
//3) Если не закрывать поток, файл может остаться заблокированным, а ресурсы не будут освобождены
