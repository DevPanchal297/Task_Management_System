using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Management_System.Core
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected List<T> items = new List<T>();
        public virtual async Task AddAsync(T item)
        {
            await Task.Delay(1000);
            items.Add(item);
        }
        public virtual async Task<List<T>> GetAllAsync()
        {
            return await Task.Run(() => items.ToList());
        }

        public virtual async Task<T?> FindByIdAsync(int id)
        {
            T item = items.Find(i=>i.Equals(id));
            return item;
        }
    }
}
