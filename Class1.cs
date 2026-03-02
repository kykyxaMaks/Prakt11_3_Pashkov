using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prakt11_3_Pashkov
{
    public partial class robot
    {
        public int kollife;
        public void Setlife(int value) 
        {
            kollife = value;
        }
        public int Getlife()
        {
            return kollife;
        }
        public void Min(int a)
        {
            kollife = a;
            kollife = (int)kollife / 2;
        }
        public void Kol(int a, int k)
        {
            int los = a - k;
            if (los >= a * 0.5)
            {
                kollife = kollife + 30;
            }
            else if (los >= a * 0.3) 
            {
                kollife = kollife + 20;
            }
        }
       
    }
}
