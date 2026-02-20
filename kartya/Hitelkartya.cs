using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kartya
{
    public class Hitelkartya : kartya
    {
        public int hitelkeret;
        public int aktualisegyenleg;

        public Hitelkartya(string tulajdonosneve, long kartyaszama, DateTime kartyalejarat, int swiftcode, int hitelkeret, int aktualisegyenleg) : base(tulajdonosneve, kartyaszama, kartyalejarat, swiftcode)
        {
            this.hitelkeret = hitelkeret;
            this.aktualisegyenleg = aktualisegyenleg;
        }

        public override bool hasznalhato()
        {
            if (aktualisegyenleg < (hitelkeret * -1) && base.hasznalhato())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string visszaad()
        {
            return $"Név: {tulajdonosneve}, Kártyaszám: {kartyaszama}, Kártya lejárati ideje: {kartyalejarat}, hitelkerete: {this.hitelkeret}, egyenleg: {this.aktualisegyenleg}";
        }
    }
}
