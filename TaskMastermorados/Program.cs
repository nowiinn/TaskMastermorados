using System;

namespace TaskMaster
{
    // Struct: Value type, stored on the stack
    struct TaskPriority
    {
        public int Level; // integer priority level
    }

    // Class: Reference type, stored on the heap
    class UserTask
    {
        public string Title;       // task title
        public string Description; // task description
        public TaskPriority Priority; // priority of the task
    }

    class Program
    {
        // Entry point of the program
        static void Main(string[] args)
        {
            // Local variables (stored on the stack)
            TaskPriority priority = new TaskPriority();
            priority.Level = 1;

            UserTask myTask = new UserTask();
            myTask.Title = "Complete Homework";
            myTask.Description = "Finish C# activities";
            myTask.Priority = priority;

            Console.WriteLine("\n--- Task Details ---");
            Console.WriteLine($"Title: {myTask.Title}");
            Console.WriteLine($"Description: {myTask.Description}");
            Console.WriteLine($"Priority Level: {myTask.Priority.Level}");

            Console.ReadLine(); // keeps the console window open
        }
    }
}