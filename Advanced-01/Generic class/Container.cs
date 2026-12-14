using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_01
{
    #region َQuestion 2
    internal class Container<T>
    {
        private List<T> items = new();

        public void Add(T item) => items.Add(item);
        public T Get(int index)
        {
            return items[index];
        }
    } 
    #endregion

}
