namespace elebele
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student[] myStudents = { };
            Group pa402 = new Group("af503", 30, myStudents);
            pa402.AddStudent("Anar Balacayev");
            pa402.AddStudent("Hafiz Ceferov");
            pa402.AddStudent("Eli pirveli");
            pa402.AddStudent("jan klod vandam");
            pa402.AddStudent("Xanim sultanova");
            pa402.AddStudent("Mehman huseynov");
            pa402.ShowStudent(1);
            pa402.ShowStudent(2);
            Console.WriteLine("-----------------------------------------------------------------------");
            pa402.ShowAllClass();


        }
    }
}
