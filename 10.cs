using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 10: Проверка массива на множество ===\n");
        
        Console.Write("Введите элементы массива через пробел: ");
        string[] input = Console.ReadLine().Split(' ');
        int[] arr = new int[input.Length];
        
        for (int i = 0; i < input.Length; i++)
        {
            arr[i] = int.Parse(input[i]);
        }
        
        if (arr.Length == 0)
        {
            Console.WriteLine("Массив пустой - является пустым множеством!");
            return;
        }
        
        HashSet<int> uniqueElements = new HashSet<int>();
        List<int> duplicates = new List<int>();
        Dictionary<int, List<int>> duplicatePositions = new Dictionary<int, List<int>>();
        
        bool isSet = true;
        
        for (int i = 0; i < arr.Length; i++)
        {
            if (uniqueElements.Contains(arr[i]))
            {
                isSet = false;
                if (!duplicates.Contains(arr[i]))
                {
                    duplicates.Add(arr[i]);
                }
                
                if (!duplicatePositions.ContainsKey(arr[i]))
                {
                    duplicatePositions[arr[i]] = new List<int>();
                }
                duplicatePositions[arr[i]].Add(i);
            }
            else
            {
                uniqueElements.Add(arr[i]);
            }
        }
        
        Console.Write("\nИсходный массив: ");
        foreach (int num in arr) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nВсего элементов: {arr.Length}");
        Console.WriteLine($"Различных элементов: {uniqueElements.Count}");
        
        if (isSet)
        {
            Console.WriteLine("✓ Массив образует множество (все элементы уникальны)");
        }
        else
        {
            Console.WriteLine("✗ Массив НЕ образует множество (есть повторяющиеся элементы)");
            
            Console.WriteLine($"\nДубликаты ({duplicates.Count} элемент(ов)):");
            foreach (int duplicate in duplicates)
            {
                Console.Write($"\nЭлемент {duplicate} встречается на позициях: ");
                List<int> positions = new List<int>();
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] == duplicate)
                    {
                        positions.Add(i);
                    }
                }
                
                foreach (int pos in positions) Console.Write(pos + " ");
                Console.WriteLine($" (всего {positions.Count} раз)");
            }
        }
        
        if (!isSet)
        {
            Console.WriteLine("\nМассив как множество (без дубликатов):");
            List<int> set = new List<int>(uniqueElements);
            set.Sort();
            foreach (int num in set) Console.Write(num + " ");
            Console.WriteLine($"\n(Всего {set.Count} уникальных элементов)");
        }
    }
}