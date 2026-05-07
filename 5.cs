using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 5: Элементы, встречающиеся по одному разу ===\n");
        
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
        
        Dictionary<int, int> frequency = new Dictionary<int, int>();
        
        foreach (int num in arr)
        {
            if (frequency.ContainsKey(num))
            {
                frequency[num]++;
            }
            else
            {
                frequency[num] = 1;
            }
        }
        
        List<int> uniqueElements = new List<int>();
        foreach (var pair in frequency)
        {
            if (pair.Value == 1)
            {
                uniqueElements.Add(pair.Key);
            }
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nВсего элементов: {arr.Length}");
        Console.WriteLine($"Различных элементов: {frequency.Count}");
        Console.WriteLine($"Элементов, встречающихся по одному разу: {uniqueElements.Count}");
        
        if (uniqueElements.Count > 0)
        {
            Console.Write("Эти элементы: ");
            uniqueElements.Sort();
            foreach (int num in uniqueElements) Console.Write(num + " ");
        }
        else
        {
            Console.WriteLine("Нет элементов, встречающихся по одному разу.");
        }
        
        Console.WriteLine("\n\nТаблица частот элементов:");
        Console.WriteLine("Элемент | Количество");
        Console.WriteLine("-------------------");
        foreach (var pair in frequency)
        {
            Console.WriteLine($"{pair.Key,7} | {pair.Value,10}");
        }
    }
}