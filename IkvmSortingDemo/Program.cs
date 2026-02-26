using System; // Базовое пространство имен

namespace IkvmSortingDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Генерируем массив из 100 случайных чисел...");

            // 1. Создаем и заполняем массив
            int[] numbers = new int[100];
            Random rand = new();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(1, 1000); // Числа от 1 до 999
            }

            Console.WriteLine("Первые 10 элементов до сортировки:");
            PrintFirstTen(numbers);

            // 2. Вызываем метод сортировки из Java
            Console.WriteLine("\nВызываем метод sortArray() из Java...");

            // Создаем экземпляр Java-класса Sorter
            // Важно: имя класса становится доступно как обычный C# класс!
            var javaSorter = new Sorter();

            // Вызываем метод сортировки. Массив передается по ссылке и будет изменен.
            javaSorter.sortArray(numbers);

            // Для демонстрации вызовем еще один метод
            Console.WriteLine(javaSorter.getVersion());

            // 3. Выводим результат
            Console.WriteLine("\nПервые 10 элементов после сортировки (Java):");
            PrintFirstTen(numbers);

            // Простая проверка, что массив действительно отсортирован
            Console.WriteLine($"\nМассив отсортирован: {IsSorted(numbers)}");
        }

        // Вспомогательный метод для печати
        static void PrintFirstTen(int[] arr)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        // Вспомогательный метод для проверки сортировки
        static bool IsSorted(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                    return false;
            }
            return true;
        }
    }
}
