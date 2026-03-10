using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enumerations
{
    public enum Days
    {
        Monday = 1, Tuesday = 20, Wednesday = 30, Thursday = 40, Friday = 50
    }
        /*class TestClass
        {
            static void Main(string[] args)
            {
                Days d = 0;
                Console.WriteLine(d);
                d = (Days)1;
                Console.WriteLine(d);
                d = (Days)2;
                Console.WriteLine(d);
                d = (Days)5;
                Console.WriteLine(d);
                d = Days.Thursday;
                Console.WriteLine(d);
                foreach (int i in Enum.GetValues(typeof(Days)))
                {
                    Console.WriteLine(i+ ":"+ (Days)(i));
                }
                foreach (string s in Enum.GetNames(typeof(Days)))
                {
                    Console.WriteLine(s);
                }*/
        class TestClass
    {
        public static Days MeetingDate
        {
            get; set;

        } = (Days)1;
        static void Main()
        {
            Console.WriteLine("Meeting date: " + MeetingDate);
            MeetingDate = Days.Friday; //cannot convert tye string to enum date value so we need to use the values present in enum
            Console.WriteLine("Meeting date: " + MeetingDate);
        }
    }
}


