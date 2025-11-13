using LINQTut06.Shared;

namespace LINQTut06.Chunck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var emps = Repository.LoadEmployees();

            var chunks = emps.Chunk(10).ToList();

            for(int i = 0; i < chunks.Count; i++)
            {
                chunks[i].Print($"Chunk #{i + 1}");
            }

            Console.ReadKey();
        }
    }
}
