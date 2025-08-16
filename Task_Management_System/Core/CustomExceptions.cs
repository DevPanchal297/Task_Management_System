using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Task_Management_System.Core
{
    public class CustomExceptions
    {
        public class DuplicateTaskIdException : Exception
        {
            public DuplicateTaskIdException(string msg) : base(msg)
            {
            }
        }
        public class InvalidDueDateException : Exception
        {
            public InvalidDueDateException(string msg) : base(msg)
            {

            }
        }
        public class TaskNotFoundException : Exception
        {
            public TaskNotFoundException(string msg) : base(msg)
            {

            }
        }
    }
}
