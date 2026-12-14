using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Advanced_01.MultipleTypeParameters
{
    #region Question03
    internal class Pair<Tkey, Tvalue>
    {
        public Pair(Tkey key, Tvalue val)
        {
            Key = key;
            Val = val;

        }

        public Tkey Key { get; set; }
        public Tvalue Val { get; set; }

        public override string ToString()
        {
            return ($"({Key},{Val}");
        }
    } 
    #endregion
}
