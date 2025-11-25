using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.TestingAlgorithm.Console.Algorithms.Math
{
    public class MatrixCombinatoria
    {
        /// <summary>
        /// Deuvelve los indices de una matriz de combinaciones de un array de n elementos en p combinaciones
        /// </summary>
        /// <param name="n"></param>
        /// <param name="p"></param>
        /// <param name="glue"></param>
        /// <returns></returns>
        public static List<string> GetMatrixIndexs(int n, int p, string glue = "-")
        {
            List<string> setInds = new List<string>();

            int[] indices = new int[p];
            for (int i = 0; i < p; i++)
                indices[i] = i;

            //inicializa la matriz de combinaciones
            //total de combinaciones de n en k
            int combi = NumericCombinatoria.Combinaria(n, p);

            //cada combinacion posible va en una cadena separada por ;
            string cad = indices[0].ToString();
            for (int i = 1; i < p; i++)
                cad += (glue + indices[i]);

            setInds.Add(cad);

            int iter = 1;
            while (iter < combi)
            {
                int interIter = p - 1;
                int q = 0;
                while (indices[interIter - q] == (n - 1 - q))
                    q++;
                q = interIter - q;
                indices[q]++;
                q++;

                for (; q <= interIter; q++)
                    indices[q] = indices[q - 1] + 1;
                cad = indices[0].ToString();
                for (int i = 1; i < p; i++)
                    cad += (glue + indices[i]);

                setInds.Add(cad);
                iter++;
            }

            return setInds;
        }
        public static List<string> GetPermutationes(int[] numbers, int p, string glue = "-")
        {
            List<string> setInds = new List<string>();
            if (p == 2)
            {
                for (int i = 0; i < numbers.Length; i++)
                    for (int j = 0; j < numbers.Length; j++)
                        if (i != j)
                            setInds.Add($"{numbers[i]}{glue}{numbers[j]}");

                return setInds;
            }
            else
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (i == 0)
                    {
                        int num = numbers[0];
                        List<string> sub_set = GetPermutationes(numbers[1..], p - 1, glue);
                        for (int j = 0; j < sub_set.Count; j++)
                        {
                            setInds.Add(num.ToString() + glue + sub_set[j]);
                            setInds.Add(sub_set[j] + glue + num.ToString());
                        }
                        
                    }
                    else
                    {
                        if (i == (numbers.Length - 1))
                        {
                            int num = numbers[i];
                            List<string> sub_set = GetPermutationes(numbers[..(i - 1)], p - 1, glue);
                            for (int j = 0; j < sub_set.Count; j++)
                            {
                                setInds.Add(num.ToString() + glue + sub_set[j]);
                                setInds.Add(sub_set[j] + glue + num.ToString());
                            }
                        }
                        else
                        {
                            int num = numbers[i];
                            int[] new_array = numbers[..i].Concat(numbers[(i + 1)..]).ToArray();
                            List<string> sub_set = GetPermutationes(new_array, p - 1, glue);
                            //new_array = numbers[(i + 1)..].Concat(numbers[..(i - 1)]).ToArray();
                            //sub_set.AddRange(GetPermutationes(new_array, p - 1, glue));
                            for (int j = 0; j < sub_set.Count; j++)
                            {
                                setInds.Add(num.ToString() + glue + sub_set[j]);
                                setInds.Add(sub_set[j] + glue + num.ToString());
                            }
                        }
                    }
                }
                return setInds.OrderBy(x => x).Distinct().ToList();

            }

        }
        /// <summary>
        /// Aqui combina el array de numeros en k combinaciones, con los valores reales ya de la matriz.
        /// No son los indices, son los valores en si.
        /// </summary>
        /// <param name="numeros"></param>
        /// <param name="k"></param>
        /// <param name="glue"></param>
        /// <returns></returns>
        public static List<string> CombinaSets(int[] numeros, int k, string glue = "-")
        {
            List<string> result = new List<string>();
            int n = numeros.Length;
            if (n < k || k == 0)
                return null;
            int[] indices = new int[k];
            for (int i = 0; i < k; i++)
                indices[i] = i; //inicializa la matriz de combinaciones
            int total = NumericCombinatoria.Combinaria(n, k);

            string cad = numeros[indices[0]].ToString();
            for (int i = 1; i < k; i++)
                cad += (glue + numeros[indices[i]].ToString());
            result.Add(cad);

            int iter = 1;
            while (iter < total)
            {
                int interIter = k - 1;
                int q = 0;
                while (indices[interIter - q] == (n - 1 - q))
                    q++;
                q = interIter - q;
                indices[q]++;
                q++;
                for (; q < k; q++)
                    indices[q] = indices[q - 1] + 1;
                cad = numeros[indices[0]].ToString();
                for (int i = 1; i < k; i++)
                    cad += (glue + numeros[indices[i]]);
                result.Add(cad);
                iter++;
            }
            return result;
        }

        public static List<string> PermutacionesRepeticion(int[] numbers, int k, string glue = "-")
        {
            List<string> result = new List<string>();

            Dictionary<int, List<string>> tmp = new Dictionary<int, List<string>>();
            for (int i = 0; i < numbers.Count(); i++)
            {
                for (int j = 1; j <= k; j++)
                {
                    if (!tmp.ContainsKey(j))
                        tmp.Add(j, new List<string>());
                    tmp[j].Add(new string(Convert.ToChar(numbers[i]), j));
                }
            }

            return result;
        }

    }
}
