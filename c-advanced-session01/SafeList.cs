using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class SafeList <T>
    {
        private readonly List<T> items = new List<T>();

        public int Count => items.Count;

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                return default;
            }

            return items[index];
        }
    }
}
