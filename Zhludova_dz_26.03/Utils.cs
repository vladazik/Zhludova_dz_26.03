using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhludova_dz_26._03
{
    using System;

    // Простые утилитки для красивого вывода массивов и матриц :3
    public static class Utils
    {
        // Печатаю одномерный массив в строку через пробел
        public static void PrintArray(int[] arr)
        {
            Console.WriteLine(string.Join(" ", arr));
        }

        // Печатаю двумерный массив с табуляцией между столбцами
        public static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write(matrix[i, j] + "\t");
                Console.WriteLine();
            }
        }
    }
}
