using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal interface IRepository<T>
    {
        void Add(T product);
        List<T> GetAll();
        T? GetById(int id);
        void Delete(int id);
    }
}
