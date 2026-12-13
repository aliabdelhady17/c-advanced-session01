using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class NewConstraint <T> where T : new()
    {
        public T create()
        {
            return new T();
        }
    }
}
