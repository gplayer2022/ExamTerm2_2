using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ExamTerm2_2
{
    internal class Program
    {
        /// <summary>
        /// メインメソッド内は触らないでね！
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // 設問数
            int count = 9;
            string methodPrefix = "Question";
            Type type = typeof(Program);
            for (int i = 0; i < count; i++)
            {
                string index = (i + 1).ToString().PadLeft(2, '0');
                string methodName = methodPrefix + index;
                Console.WriteLine(@"
-------------------
問{0}
-------------------", index);
                MethodInfo methodInfo = type.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static);
                methodInfo.Invoke(type, null);
            }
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
