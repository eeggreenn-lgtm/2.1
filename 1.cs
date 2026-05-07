using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 1: Проверка массива на возрастающую последовательность ===\n");
        
        Console.Write("Введите элементы массива через пробел: ");
        string[] input = Console.ReadLine().Split(' ');
        int[] arr = new int[input.Length];
        
        for (int i = 0; i < input.Length; i++)
        {
            arr[i] = int.Parse(input[i]);
        }
        
        bool isIncreasing = true;
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] <= arr[i - 1])
            {
                isIncreasing = false;
                break;
            }
        }
        
        Console.Write("\nМассив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        if (arr.Length == 0)
        {   
            Console.WriteLine("\nМассив пустой!");
        }
        else if (isIncreasing)
        {
            Console.WriteLine("\nМассив является возрастающей последовательностью");
        }
        else
        {
            Console.WriteLine("\nМассив НЕ является возрастающей последовательностью");
            
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] <= arr[i - 1])
                {
                    Console.WriteLine($"Нарушение на позиции {i}: {arr[i-1]} → {arr[i]}");
                }
            }
        }
    }
}