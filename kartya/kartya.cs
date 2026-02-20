using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kartya
{
    public class kartya
    {
        public string tulajdonosneve;
        public long kartyaszama;
        public DateTime kartyalejarat;
        private int swiftcode;

        public kartya(string tulajdonosneve, long kartyaszama, DateTime kartyalejarat, int swiftcode)
        {
            this.tulajdonosneve = tulajdonosneve;
            this.kartyaszama = kartyaszama;
            this.kartyalejarat = kartyalejarat;
            this.swiftcode = swiftcode;
        }

        public virtual bool hasznalhato()
        {
            
            if (DateTime.Now > kartyalejarat)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
