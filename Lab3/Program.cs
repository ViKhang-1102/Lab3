namespace Lab3
{
    internal class Program
    {
        Student student1 = new Student();
        Student student2 = new Student(1, "Alice", "Smith", new DateTime(2000, 5, 15));
        Student student3 = new Student(2, "Bob", "Johnson");

        static void Main(string[] args)
        {
            Program program = new Program();
            program.student1.displayStudent();
            Console.WriteLine();
            program.student2.displayStudent();
            Console.WriteLine();
            program.student3.displayStudent();

            Console.WriteLine($"\nTotal Students: {Student.TotalStudents}");

           // Console.WriteLine("Total Students: " + Student.TotalStudents);

        }
    }
}
