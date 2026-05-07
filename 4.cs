using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 4: Наибольшая возрастающая подпоследовательность (не обязательно подряд) ===\n");
        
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
        
        int[] dp = new int[arr.Length]; 
        int[] prev = new int[arr.Length];
        
        for (int i = 0; i < arr.Length; i++)
        {
            dp[i] = 1;
            prev[i] = -1;
            
            for (int j = 0; j < i; j++)
            {
                if (arr[j] < arr[i] && dp[j] + 1 > dp[i])
                {
                    dp[i] = dp[j] + 1;
                    prev[i] = j;
                }
            }
        }
        
        int maxLength = 0;
        int lastIndex = 0;
        
        for (int i = 0; i < arr.Length; i++)
        {
            if (dp[i] > maxLength)
            {
                maxLength = dp[i];
                lastIndex = i;
            }
        }
        
        List<int> lis = new List<int>();
        int current = lastIndex;
        
        while (current != -1)
        {
            lis.Add(arr[current]);
            current = prev[current];
        }
        lis.Reverse();
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nДлина наибольшей возрастающей подпоследовательности: {maxLength}");
        Console.Write("Одна из таких последовательностей: ");
        foreach (int num in lis) Console.Write(num + " ");
        
        Console.WriteLine("\n\nТаблица динамического программирования:");
        Console.WriteLine("Индекс | Значение | Длина НВП | Предыдущий");
        Console.WriteLine("-------------------------------------------");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"{i,6} | {arr[i],8} | {dp[i],9} | {prev[i],10}");
        }
    }
}