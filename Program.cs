namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(5);
            //Console.WriteLine(s1.Name);
            s1[0] = "CCC";
            s1[1] = "BBB";
            s1[2] = "EEE";
            Console.WriteLine(Student.Names[0]);
            Console.WriteLine(Student.Names[1]);
            Console.WriteLine(Student.Names[2]);
            Console.WriteLine(Student.Names[3]);
            Console.WriteLine(Student.Names[4]);

        }
    }
}
