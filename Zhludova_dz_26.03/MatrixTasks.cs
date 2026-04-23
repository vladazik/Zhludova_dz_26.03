using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhludova_dz_26._03
{
    using System;

    // Тут я работаю с двумерным массивом (задание 4)
    public static class MatrixTasks
    {
        // Меняем местами два столбца, которые выберет пользователь
        public static void SwapColumns(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            Console.Write($"Введите номер первого столбца (0..{cols - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int col1) || col1 < 0 || col1 >= cols)
            {
                Console.WriteLine("Неверный номер столбца!");
                return;
            }
            Console.Write($"Введите номер второго столбца (0..{cols - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int col2) || col2 < 0 || col2 >= cols)
            {
                Console.WriteLine("Неверный номер столбца!");
                return;
            }
            if (col1 == col2)
            {
                Console.WriteLine("Это один и тот же столбец, менять нечего.");
                return;
            }

            // Обмениваю значения в каждой строке между двумя столбцами
            for (int i = 0; i < rows; i++)
            {
                int temp = matrix[i, col1];
                matrix[i, col1] = matrix[i, col2];
                matrix[i, col2] = temp;
            }
            Console.WriteLine($"Столбцы {col1} и {col2} успешно обменяны!");
            Console.WriteLine("Обновлённая матрица:");
            Utils.PrintMatrix(matrix);
        }
    }
}
