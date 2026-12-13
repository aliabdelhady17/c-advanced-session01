using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class InterfaceConstraint<T> where T : Iprinter
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }
}
