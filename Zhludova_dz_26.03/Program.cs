namespace Zhludova_dz_26._03
{

// Главный файл, тут я управляю всей программой :3
class Program
    {
        static void Main()
        {
            // Мой тестовый одномерный массив (можно менять как хочу)
            int[] array = { 5, -3, 0, 2, -1, 0, 7, -4, 0, 3 };

            // Двумерный массив для четвёртого задания (3 строки, 4 столбца)
            int[,] matrix = {
            { 1, 2, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 }
        };

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Текущий одномерный массив:");
                Utils.PrintArray(array);                    // вызываю свой метод для красивого вывода
                Console.WriteLine("\nТекущий двумерный массив:");
                Utils.PrintMatrix(matrix);

                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Сжать массив (удалить нули, заполнить -1)");
                Console.WriteLine("2. Преобразовать массив (отрицательные сначала)");
                Console.WriteLine("3. Подсчитать количество вхождений числа");
                Console.WriteLine("4. Поменять местами столбцы в двумерном массиве");
                Console.WriteLine("5. Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ArrayTasks.Compress(ref array);     // моя любимая операция сжатия
                        Console.WriteLine("Массив после сжатия:");
                        Utils.PrintArray(array);
                        break;
                    case "2":
                        ArrayTasks.Rearrange(ref array);    // переставляем элементы
                        Console.WriteLine("Массив после перестановки:");
                        Utils.PrintArray(array);
                        break;
                    case "3":
                        ArrayTasks.CountOccurrences(array); // считаем вхождения
                        break;
                    case "4":
                        MatrixTasks.SwapColumns(matrix);    // меняем столбцы в матрице
                        break;
                    case "5":
                        exit = true;
                        continue;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
}
