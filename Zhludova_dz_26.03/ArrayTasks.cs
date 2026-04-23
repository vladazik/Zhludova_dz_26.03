using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhludova_dz_26._03
{
    using System;

    // Здесь я собрала все методы для работы с одномерным массивом :3
    public static class ArrayTasks
    {
        // 1. Сжатие массива: удаляем все нули, а справа пишем -1
        public static void Compress(ref int[] arr)
        {
            // Пишущая позиция (куда класть ненулевые элементы)
            int writePos = 0;
            for (int readPos = 0; readPos < arr.Length; readPos++)
            {
                if (arr[readPos] != 0)   // если не ноль – оставляем
                {
                    arr[writePos] = arr[readPos];
                    writePos++;
                }
            }
            // Все оставшиеся места справа заполняю -1
            for (int i = writePos; i < arr.Length; i++)
            {
                arr[i] = -1;
            }
        }

        // 2. Перестановка: сначала все отрицательные, потом положительные (0 – положительный)
        public static void Rearrange(ref int[] arr)
        {
            int[] result = new int[arr.Length];

            // Считаю количество отрицательных, чтобы знать, с какого индекса ставить положительные
            int negCount = 0;
            foreach (int num in arr)
                if (num < 0) negCount++;

            int negIndex = 0;          // индекс для отрицательных
            int posIndex = negCount;   // индекс для положительных (и нулей)

            foreach (int num in arr)
            {
                if (num < 0)
                    result[negIndex++] = num;
                else
                    result[posIndex++] = num;   // 0 и положительные идут после
            }
            arr = result;
        }

        // 3. Подсчёт, сколько раз число встречается в массиве (пользователь вводит сам)
        public static void CountOccurrences(int[] arr)
        {
            Console.Write("Введите число для поиска: ");
            if (!int.TryParse(Console.ReadLine(), out int target))
            {
                Console.WriteLine("Некорректное число. Давай нормальное :3");
                return;
            }
            int count = 0;
            foreach (int num in arr)
                if (num == target) count++;
            Console.WriteLine($"Число {target} встречается в массиве {count} раз(а).");
        }
    }
}
