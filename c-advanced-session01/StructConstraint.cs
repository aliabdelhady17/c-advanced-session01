using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class StructConstraint<T> where T : struct
    {
        public T Value { get; set; }
        public StructConstraint(T value)
        {
            Value = value;
        }
    }
}
