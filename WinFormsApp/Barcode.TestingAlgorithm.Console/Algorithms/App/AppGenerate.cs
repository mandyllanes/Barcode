using Barcode.TestingAlgorithm.Console.Algorithms.DTO;
using Barcode.TestingAlgorithm.Console.Algorithms.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.TestingAlgorithm.Console.Algorithms.App
{
    public class AppGenerate
    {
        public List<ModelDataDTO> poblacion {  get; set; }
        public AppGenerate(List<ModelDataDTO> _p) 
        { 
            poblacion = _p;
        }
        public void Run() 
        {
            List<string> solutions = new List<string>();
            int[] tests = Enumerable.Range(0, 11).ToArray();
            tests = tests.Concat(tests).Concat(tests).Concat(tests).ToArray();
            System.Console.WriteLine("Calculando indices ...");
            List<string> tests_todos = MatrixCombinatoria.GetPermutationes(tests, 4);
            System.Console.WriteLine($"{tests_todos.Count()} - indices");
            foreach (var test in tests_todos)
            {
                int[] test_case = test.Split('-').Select(int.Parse).ToArray();
                // Proceso todas las muestras cuando este juego de indices
                bool procesing_case = true;
                System.Console.WriteLine($"Procesando subconjunto [{test}]");
                foreach (var part in poblacion) 
                {
                    procesing_case = procesing_case && (part.control == part.Evaluar(test_case[0], test_case[1], test_case[2], test_case[3]));
                }
                if (procesing_case)
                    solutions.Add(test);
            }

            foreach (var test in solutions)
                System.Console.WriteLine($"Ya tengo la solucion --> {test}");
        }

        #region Private Generate
        

        #endregion

    }
}
