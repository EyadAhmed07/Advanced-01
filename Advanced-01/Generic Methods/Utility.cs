using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Advanced_01.Generic_Methods
{
    internal class Utility
    {
        #region Question04
        public void swap<T>(ref T x,ref T y)
        {
            T tmp = x;
            x = y;
            y = tmp;
        }
        #endregion

        #region Question05
        public  T FindMax<T>(T x,T y)where T:INumber<T>
        {
           return x.CompareTo(y) > 0 ? x : y;
        }
        #endregion
    }
}
