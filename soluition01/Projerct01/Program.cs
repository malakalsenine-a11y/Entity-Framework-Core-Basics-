namespace Projerct01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // =========================
            // Student
            // =========================
            AppDbContext db = new AppDbContext();

            Student S1 = new Student();

            Console.Write("Enter Student Name: ");
            S1.name = Console.ReadLine();

            // إدخال العمر
            Console.Write("Enter Student Age: ");
            S1.age = int.Parse(Console.ReadLine());

            // إضافة للداتابيس
            db.Students.Add(S1);

            // حفظ
            db.SaveChanges();

            Console.WriteLine("Student Added Successfully");






            // =========================
            // Course
            // =========================


            Course C1 = new Course();

            Console.Write("Enter Course Name: ");
            C1.CName = Console.ReadLine();

            db.Courses.Add(C1);

            // Save Data:
            db.SaveChanges();

            Console.WriteLine("Data Added Successfully");
        }
    }
}
