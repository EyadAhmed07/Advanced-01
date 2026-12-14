using Advanced_01.Generic_Constrains;
using Advanced_01.Generic_Methods;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

namespace Advanced_01.Generic_Constrains
{
    internal class Program
    {
        #region Question 14
        class SafeList<T>
        {
            private List<T> items = new();

            public void Add(T item)
            {
                items.Add(item);
            }

            public T Get(int index)
            {
                if (index < 0 || index >= items.Count)
                {
                    return default(T);
                }
                else
                    return items[index];
            }
        }
        #endregion

        static void Main(string[] args)
        {
            #region Question01
            /*
             *
              Genric class is class that takes a type (like int, string, or a custom object) as a parameter
              so you can reuse the same class for different data types safely . 
            we use generics to achieve:
            1)Type-safe: Errors are caught at compile time instead of runtime.
            2)Reusable: One class works for many different types.
            3)Better performance: No boxing or unboxing .
 
             */
            #endregion

            #region Question03
            //allow a generic class, interface, struct, or method to accept more than one type prameter
            #endregion


            #region Question06
            //A generic interface defines a contract using a type parameter so implementing classes can choose the exact type they use.
            #endregion

            #region Question07
            // The struct constrain that allows only value types and reference typesarn't allowed.
            #endregion

            #region Question08
            //Class constraint allows only reference types.Value types arn't allowed
            #endregion

            #region Question09
            //The new() constraint means T must have a public constructor with no parameters so you can do new T().
            #endregion

            #region Question10
            //The interface constraint requires that the type implement a specified interface, directly or indirectly.
            #endregion

            #region Question11

            //A base class constraint restricts a generic type to a specific base class or any class that inherits from it
            #endregion

            #region Question12
            //Multiple constraint mean applying more than one condition to a generic type parmeter using the where keyword
            #endregion

            #region Question13
            //keyword returns the default value of a generic type
            #endregion
        }
        

    }
}