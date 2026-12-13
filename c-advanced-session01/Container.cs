using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Container <T>
    {
        private List<T> list = new();
        public void Add (T item)
        {
            list.Add(item);
        }
        public T get(int index) 
        {
            if (index < 0 || index > list.Count) {
                throw new ArgumentOutOfRangeException("index out of range");
            }
            return list[index];
        }
    }
}
