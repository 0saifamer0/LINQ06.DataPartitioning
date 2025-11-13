using LINQTut06.Shared;

namespace LINQTut06.Take
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var emps = Repository.LoadEmployees();

            var q1 = emps.Take(10);
            q1.Print("Take first 10 employees");

            var q2 = emps.TakeWhile(e => e.Salary != 214400);
            q2.Print("Take while salary doesn't equal 214,400");

            var q3 = emps.TakeLast(10);
            q3.Print("Take last 10 employees");

            Console.ReadKey();
        }
    }
}
