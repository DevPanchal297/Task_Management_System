using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Management_System.Models
{
    public class TaskItem(int id, string title, DateTime duedate)
    {
        public int Id { get; set; } = id;
        public string Title { get; set; } = title;
        public DateTime DueDate { get; set; } = duedate;
        public bool IsCompleted { get; set; } = false;
    }
}
