using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_01.Generic_interface
{
    internal interface IRepository<T>
    {
        void Add(T item);
        List<T> GetAll();
        void Update(T item);
        void Delete(int id);
    }
}
