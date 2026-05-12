using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace doga_Telegi_Sandor_Levente_2026._02._12
{
    class Program
    {
        static void Main(string[] args)
        {
            Auto jp = new Auto("Toyota", "Corolla", "2015",10,6.5);
            jp.();
            Console.ReadKey();
        }
    }
}
