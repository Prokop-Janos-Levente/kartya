using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kartya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hitelkartya h = new Hitelkartya("Kiss", 7391548365903756,new DateTime(2028,1,1),762,100,-500);
            Console.WriteLine(h.hasznalhato());
        }
    }
}
