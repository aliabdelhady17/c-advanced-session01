using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class MultipleConstraints<T> where T : class, Iprinter , new()
    {

        public T create()
        {
            return new T();
        }
        public void show(T item) {
            item.Print();
        }
    }
}
