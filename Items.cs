using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace OldSchool
{

    public class Items 
    {
        public int Effect;
        public int Quantity;
        public bool Active;
        
        public Items(int aQuantity)
        {
            Quantity = aQuantity;
        }
        
        public int ItemEffect(int aEffect, int toEffect)
        {
            toEffect += aEffect;
            return toEffect;
        }
    }
}