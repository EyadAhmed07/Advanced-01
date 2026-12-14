using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_01.Generic_interface
{
    #region question06
    internal interface IRepository<T>
    {
        void Add(T item);
        List<T> GetAll();
        void Update(T item);
        void Delete(int id);
    } 
    #endregion
}
