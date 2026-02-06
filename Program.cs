using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course23_Task_Scheduling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> Tasks = new Queue<string>();

            Tasks.Enqueue("Task1");
            Tasks.Enqueue("Task2");
            Tasks.Enqueue("Task3");
            Tasks.Enqueue("Task4");
            Tasks.Enqueue("Task5");

            while(Tasks.Count > 0)
            {
                Console.WriteLine($"{Tasks.Dequeue()} Done.");
            }
            Console.ReadKey();
        }
    }
}
