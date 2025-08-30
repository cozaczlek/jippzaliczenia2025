using System;
using System.Globalization;
using System.Text;

namespace SklepZModelami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
           

            var sklep = new Sklep();
            sklep.Uruchom();
        }
    }
}