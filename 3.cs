using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 3: Симметричная подпоследовательность максимальной длины ===\n");
        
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
        int startIndex = 0;
        
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i; j < arr.Length; j++)
            {
                int length = j - i + 1;
                bool isSymmetric = true;
                
                for (int k = 0; k < length / 2; k++)
                {
                    if (arr[i + k] != arr[j - k])
                    {
                        isSymmetric = false;
                        break;
                    }
                }
                
                if (isSymmetric && length > maxLength)
                {
                    maxLength = length;
                    startIndex = i;
                }
            }
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nНаибольшая симметричная подпоследовательность (длина {maxLength}):");
        Console.Write("Элементы: ");
        for (int i = startIndex; i < startIndex + maxLength; i++)
        {
            Console.Write(arr[i] + " ");
        }
        
        Console.WriteLine($"\nНачинается с индекса: {startIndex}");
        
        if (maxLength > 1)
        {
            Console.WriteLine("\nСтруктура симметрии:");
            for (int i = 0; i < maxLength / 2; i++)
            {
                Console.WriteLine($"  arr[{startIndex + i}] = {arr[startIndex + i]}  ↔  arr[{startIndex + maxLength - 1 - i}] = {arr[startIndex + maxLength - 1 - i]}");
            }
            if (maxLength % 2 == 1)
            {
                Console.WriteLine($"  Центральный элемент: arr[{startIndex + maxLength / 2}] = {arr[startIndex + maxLength / 2]}");
            }
        }
    }
}