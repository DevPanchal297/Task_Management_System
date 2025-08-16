using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Management_System.Core
{
    public interface IRepository<T>
    {
        Task AddAsync(T item);
        Task<List<T>> GetAllAsync();
        Task<T?> FindByIdAsync(int id);
    }
}
