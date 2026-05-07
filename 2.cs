using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 2: Наибольшая возрастающая подпоследовательность (подряд идущие) ===\n");
        
        // Ввод массива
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
        
        int maxLength = 1;
        int currentLength = 1;
        int startIndex = 0;
        int maxStartIndex = 0;
        
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[i - 1])
            {
                currentLength++;
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    maxStartIndex = startIndex;
                }
            }
            else
            {
                currentLength = 1;
                startIndex = i;
            }
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nНаибольшая возрастающая подпоследовательность (длина {maxLength}):");
        Console.Write("Элементы: ");
        for (int i = maxStartIndex; i < maxStartIndex + maxLength; i++)
        {
            Console.Write(arr[i] + " ");
        }
        
        Console.WriteLine($"\nНачинается с индекса: {maxStartIndex}");
        
        Console.WriteLine("\nВсе подпоследовательности максимальной длины:");
        currentLength = 1;
        startIndex = 0;
        
        for (int i = 1; i <= arr.Length; i++)
        {
            if (i < arr.Length && arr[i] > arr[i - 1])
            {
                currentLength++;
            }
            else
            {
                if (currentLength == maxLength)
                {
                    Console.Write("  Индексы [{0}-{1}]: ", startIndex, startIndex + maxLength - 1);
                    for (int j = startIndex; j < startIndex + maxLength; j++)
                    {
                        Console.Write(arr[j] + " ");
                    }
                    Console.WriteLine();
                }
                currentLength = 1;
                startIndex = i;
            }
        }
    }
}