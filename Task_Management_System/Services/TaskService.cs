using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_Management_System.Core;
using Task_Management_System.Models;
using static Task_Management_System.Core.CustomExceptions;

namespace Task_Management_System.Services
{
    public class TaskService
    {
        private readonly IRepository<TaskItem> _repository;

        public TaskService(IRepository<TaskItem> repository)
        {
            _repository = repository;
        }
        public async Task AddTaskAsync()
        {

            int id = 0;
            bool result = false;
            string title = null;
            DateTime duedate;
            var repo = await _repository.GetAllAsync();
            do
            {
                Console.WriteLine("Enter Task ID:");
                result = int.TryParse(Console.ReadLine(), out id);
            }
            while (!result || CheckDuplicate(id, repo) || id<=0);
            do
            {
                Console.WriteLine("Enter Title of Task:");
                title = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(title) || CheckTitle(title));
            do
            {
                Console.WriteLine("Enter DueDate for Task:");
                result = DateTime.TryParseExact(Console.ReadLine(),
                    "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out duedate);
                if (duedate <= DateTime.Now)
                {
                    result = false;
                    Console.WriteLine("Please select Future Dates!");
                }
            }
            while (!result);
            TaskItem newtask = new(id, title, duedate);
            await _repository.AddAsync(newtask);
            Console.WriteLine($"Task Added:{newtask?.Title} [Due:{newtask?.DueDate}]");
        }
        public async Task<List<TaskItem>> GetPendingTasksAsync()
        {
            List<TaskItem> pendingTasks = await _repository.GetAllAsync();
            pendingTasks = pendingTasks.Where(t => t.IsCompleted == false).ToList();
            foreach (var item in pendingTasks)
            {
                Console.WriteLine($"ID:{item.Id} TITLE:{item.Title} DUEDATE:{item.DueDate} ");
            }
            Console.WriteLine();
            return pendingTasks;
        }
        public async Task<List<TaskItem>> GetCompletedTasksAsync()
        {
            List<TaskItem> completedTasks = await _repository.GetAllAsync();
            completedTasks = completedTasks.Where(t => t.IsCompleted == true).ToList() ?? new List<TaskItem>();
            foreach (var item in completedTasks)
            {
                Console.WriteLine($"ID:{item.Id} TITLE:{item.Title} DUEDATE:{item.DueDate} ");
            }
            Console.WriteLine();
            return completedTasks;
        }
        public async Task MarkCompleteAsync() {
            int taskID = -1;bool result=false;
            do
            {
                Console.WriteLine("Enter Task ID to Complete:");
                result = int.TryParse(Console.ReadLine(), out taskID);
            }
            while (!result);
            List<TaskItem> items = await _repository.GetAllAsync();
            TaskItem t = items.Where(t=>t.Id == taskID).FirstOrDefault();
            if(t == null)
            {
                throw new CustomExceptions.TaskNotFoundException($"Error: Task with ID {taskID} not found!");
            }
            t.IsCompleted = true;
            Console.WriteLine($"Task Completed: ID {t.Id}\n");
        }

        private bool CheckTitle(string title)
        {
            foreach (var item in title)
            {
                if (!char.IsLetter(item) || !char.IsWhiteSpace(item))
                {
                    return false;
                }
            }
            return true;
        }
        private bool CheckDuplicate(int id, List<TaskItem> repo)
        {
            bool x = repo.Any(i => i.Id == id);
            if (x)
            {
                throw new CustomExceptions.DuplicateTaskIdException("Duplicate ID Found!");
            }
            return x;
        }
    }
}
