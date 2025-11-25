using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.TestingAlgorithm.Console.Algorithms.Math
{
    public class NumericCombinatoria
    {
        /// <summary>
        /// Devuelve el Factorial de un numero
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public static int Factorial(int n)
        {
            if (n == 1 || n == 0)
                return 1;
            else
                return n * Factorial(n - 1);
        }
        /// <summary>
        /// Devuelve las permutacion de N en K. Esto se suele usar para calcular los valores de una Matriz
        /// </summary>
        /// <param name="n"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public static int Combinaria(int n, int k)
        {
            int num = 1;
            int den = 1;
            if (k == 0)
            {
                return 1;
            }
            else
            if ((k == 1) || (n == k + 1))
            {
                return n;
            }
            else
            {
                k = (n - k < k) ? (n - k) : (k);
                for (int i = (n - k + 1); i <= n; i++)
                    num *= i;
                den = Factorial(k);
                return (num / den);
            }

        }
        /// <summary>
        /// Calculo combinario de permutarios 
        /// </summary>
        /// <param name="n"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public static int Permutaciones(int n, int k)
        {
            if (k == 0)
                return 1;
            else
                return (Factorial(n) / Factorial(n - k));
        }
    }
}
