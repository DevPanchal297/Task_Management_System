using Task_Management_System.Core;
using Task_Management_System.Models;
using Task_Management_System.Services;

namespace Task_Management_System;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Task Manager ===");
        Repository<TaskItem> repo = new();
        TaskService service = new(repo);
        int input = 0;
        do
        {
            Console.WriteLine("1. Add Task\n2. View Pending Tasks\n3. View Completed Tasks\n4. Mark Task as Complete\n5. Exit\n");
            input = TryParseInt(Console.ReadLine());
            switch (input)
            {
                case 1:
                    try
                    {
                        service.AddTaskAsync().Wait();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Exception: {ex.Message}");
                    }
                        break;
                case 2:
                    service.GetPendingTasksAsync().Wait();
                    break;
                case 3:
                    service.GetCompletedTasksAsync().Wait();
                    break;
                case 4:
                    try
                    {
                    service.MarkCompleteAsync().Wait();
                    }
                    catch(Exception ex){
                        Console.WriteLine($"Exception: { ex.Message}");
                    }
                    break;

            }
        }
        while (input != 5);
    }
    static int TryParseInt(string? input)
    {
        int result;
        while (!int.TryParse(input, out result) || result < 1 || result > 5)
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
            input = Console.ReadLine();
        }
        return result;
    }
}