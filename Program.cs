using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamTerm2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 1;
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question01();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question02();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question03();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question04();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question05();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question06();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question07();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question08();
            Console.WriteLine(@"
-------------------
問{0}
-------------------", (i++).ToString().PadLeft(2, '0'));
            Program.Question09();
        }

        /// <summary>
        /// 問 1
        /// </summary>
        private static void Question01()
        {
            Console.WriteLine((5 + 6 + 3) / 3.0);
        }


        /// <summary>
        /// 問 2
        /// </summary>
        private static void Question02()
        {

        }

        /// <summary>
        /// 問 3
        /// </summary>
        private static void Question03()
        {

        }

        /// <summary>
        /// 問 4
        /// </summary>
        private static void Question04()
        {

        }

        /// <summary>
        /// 問 5
        /// </summary>
        private static void Question05()
        {

        }

        /// <summary>
        /// 問 6
        /// </summary>
        private static void Question06()
        {

        }

        /// <summary>
        /// 問 7
        /// </summary>
        private static void Question07()
        {

        }

        /// <summary>
        /// 問 8
        /// </summary>
        private static void Question08()
        {

        }

        /// <summary>
        /// 問 9
        /// </summary>
        private static void Question09()
        {

        }
    }
}
