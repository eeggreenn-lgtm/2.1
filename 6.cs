using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 6: Элемент, встречающийся максимальное число раз ===\n");
        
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
        
        int maxFrequency = 0;
        List<int> mostFrequentElements = new List<int>();
        
        foreach (var pair in frequency)
        {
            if (pair.Value > maxFrequency)
            {
                maxFrequency = pair.Value;
                mostFrequentElements.Clear();
                mostFrequentElements.Add(pair.Key);
            }
            else if (pair.Value == maxFrequency)
            {
                mostFrequentElements.Add(pair.Key);
            }
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nВсего элементов: {arr.Length}");
        Console.WriteLine($"Максимальная частота: {maxFrequency} раз(а)");
        
        if (mostFrequentElements.Count == 1)
        {
            Console.WriteLine($"Чаще всего встречается элемент: {mostFrequentElements[0]}");
            Console.WriteLine($"Он составляет {maxFrequency * 100.0 / arr.Length:F1}% массива");
        }
        else
        {
            Console.Write($"Чаще всего встречаются элементы: ");
            foreach (int num in mostFrequentElements) Console.Write(num + " ");
            Console.WriteLine($"\nКаждый из них встречается {maxFrequency} раз");
        }
        
        Console.WriteLine("\nТаблица частот элементов:");
        Console.WriteLine("Элемент | Количество | Процент");
        Console.WriteLine("--------------------------------");
        foreach (var pair in frequency)
        {
            double percentage = pair.Value * 100.0 / arr.Length;
            Console.WriteLine($"{pair.Key,7} | {pair.Value,10} | {percentage,7:F2}%");
        }
    }
}