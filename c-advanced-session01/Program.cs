using Microsoft.VisualBasic;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_advanced_session01
{
    internal class Program
    {
        public static void swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        public static T FindMax<T>(T [] items) where T : INumber<T>
        {
            T max = items[0];
            foreach (T item in items)
            {
                if(max < item)
                    max = item;     
            }
            return max;
        }
        static void Main(string[] args)
        {
            #region Q1
            //Q1: What is a generic class? Why use generics ?

            //A generic class is a class defined with one or more type parameters (such as T), allowing the same class structure and logic to work with different data types specified when an object of the class is created.

            //Why Use Generics?
            //Type safety: Type mismatches are caught at compile time rather than failing unexpectedly at runtime.

            //Better performance: Value types avoid boxing and unboxing overhead, and there is no need for repeated explicit type casting.

            //Code reusability: One class implementation works across multiple data types without duplicating code for each type. 
            #endregion

            #region Q3
            //Q3:What are multiple type parameters? Write Pair<TKey,TValue>.
            //Multiple type parameters allow a generic class, struct, interface, or method to accept two or more distinct type placeholders(such as TKey and TValue) so it can handle and relate different data types at the same time. 
            #endregion

            #region Q4
            //Q4: What is a generic method? Write Swap < T > method.
            //A generic method is a method declared with its own type parameter list(such as < T >), allowing the method to operate on different data types without requiring the enclosing class itself to be generic. 
            #endregion

            #region Q6
            //Q6: What is a generic interface? Write IRepository<T>.
            //A generic interface is an interface defined with one or more type parameters (such as T), specifying a contract of methods, properties, or events whose types can vary depending on the implementing class. 

            #endregion

            #region Q7
            //Q7: What is the 'struct' constraint? Write an example.
            //The struct constraint (where T : struct) restricts a generic type parameter T to non-nullable value types (such as int, double, bool, DateTime, or custom struct types) and excludes reference types and nullable value types (int?). 
            #endregion

            #region Q8
            //Q8: What is the 'class' constraint? Write an example.
            //The class constraint (where T : class) restricts a generic type parameter T to reference types (such as classes, interfaces, delegates, arrays, or string) and excludes value types (such as int, double, bool, or struct).

            #endregion

            #region Q9
            //Q9: What is the 'new()' constraint? Write an example.
            //The new() constraint (where T : new()) restricts a generic type parameter T to any type that has a public parameterless constructor, allowing code inside the generic class or method to instantiate new T().

            #endregion

            #region Q10
            //Q10: What is the interface constraint? Write an example.
            //An interface constraint (where T : IMyInterface) restricts a generic type parameter T to types that implement the specified interface (or derive from a class that implements it), allowing code inside the generic class or method to call members defined on that interface. 
            #endregion

            #region Q11
            //Q11: What is the base class constraint? Write an example.
            //A base class constraint (where T : BaseClassName) restricts a generic type parameter T to a specific base class or any class that inherits from it, allowing code inside the generic class or method to access members and methods defined on that base class
            #endregion

            #region Q12
            //Q12: How do you apply multiple constraints? Write an example.1
            // when combining multiple constraints on a single type parameter we must follow this exact order : primary constraint , secondary constraints , constructor constraints.

            #endregion

            #region Q13

            //Q13: What does the 'default' keyword do in generics?
            //In generics, the default keyword (default(T) or default) returns the default value of a generic type parameter T when you cannot hardcode a specific value like 0 or null:
            //null for reference types (classes, interfaces, strings, arrays, delegates) and nullable value types.
            //0 for numeric types (int, double, decimal, etc.), false for bool, '\0' for char, or zero - initialized fields for a struct.

            #endregion

            


        }
    }
}
