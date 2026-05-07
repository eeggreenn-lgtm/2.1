using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 7: Количество различных элементов ===\n");

        Console.Write("Введите элементы массива через пробел: ");
        string[] input = Console.ReadLine().Split(' ');
        int[] arr = new int[input.Length];
        
        for (int i = 0; i < input.Length; i++)
        {
            arr[i] = int.Parse(input[i]);
        }
        
        if (arr.Length == 0)
        {
            Console.WriteLine("Массив пустой!");
            return;
        }
        
        HashSet<int> uniqueElements = new HashSet<int>();
        foreach (int num in arr)
        {
            uniqueElements.Add(num);
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nВсего элементов: {arr.Length}");
        Console.WriteLine($"Различных элементов (HashSet): {uniqueElements.Count}");
        
        Console.Write("\nРазличные элементы: ");
        List<int> sortedUnique = new List<int>(uniqueElements);
        sortedUnique.Sort();
        foreach (int num in sortedUnique) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nДополнительная статистика:");
        Console.WriteLine($"Повторяющихся элементов: {arr.Length - uniqueElements.Count}");
        Console.WriteLine($"Процент уникальных элементов: {uniqueElements.Count * 100.0 / arr.Length:F1}%");
        
        if (arr.Length == uniqueElements.Count)
        {
            Console.WriteLine("Все элементы уникальны (массив образует множество)");
        }
        else
        {
            Console.WriteLine("Не все элементы уникальны");
        }
    }
}