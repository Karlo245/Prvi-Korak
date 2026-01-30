using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadatakPadatak
{
    public class Stol
    {
        public string Vrsta;
        public int Visina;
        public int Sirina;
        


        public Stol()
        {
            Vrsta = "";
            Visina = 0;
            Sirina = 0;
        }
        public override string ToString()
        {
            return $"{this.Vrsta},{this.Visina}x{this.Sirina}";
        }
    }
}
