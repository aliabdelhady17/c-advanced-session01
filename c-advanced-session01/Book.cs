using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Book : Iprinter
    {
        public string Name { get; set; } = default!;
        public Book(string name)
        {
            Name = name;
        }
        public void Print()
        {
            Console.WriteLine(Name);
        }
    }
}
