using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 9: Общие элементы двух массивов ===\n");
        
        Console.Write("Введите элементы первого массива через пробел: ");
        string[] input1 = Console.ReadLine().Split(' ');
        int[] arr1 = new int[input1.Length];
        
        for (int i = 0; i < input1.Length; i++)
        {
            arr1[i] = int.Parse(input1[i]);
        }
        
        Console.Write("Введите элементы второго массива через пробел: ");
        string[] input2 = Console.ReadLine().Split(' ');
        int[] arr2 = new int[input2.Length];
        
        for (int i = 0; i < input2.Length; i++)
        {
            arr2[i] = int.Parse(input2[i]);
        }
        
        HashSet<int> set2 = new HashSet<int>(arr2);
        List<int> commonElements = new List<int>();
        
        foreach (int num in arr1)
        {
            if (set2.Contains(num) && !commonElements.Contains(num))
            {
                commonElements.Add(num);
            }
        }

        Console.Write("\nПервый массив: ");
        foreach (int num in arr1) Console.Write(num + " ");
        
        Console.Write("\nВторой массив: ");
        foreach (int num in arr2) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nРазмер первого массива: {arr1.Length}");
        Console.WriteLine($"Размер второго массива: {arr2.Length}");
        Console.WriteLine($"Количество общих элементов: {commonElements.Count}");
        
        if (commonElements.Count > 0)
        {
            Console.Write("Общие элементы: ");
            commonElements.Sort();
            foreach (int num in commonElements) Console.Write(num + " ");
            
            Console.WriteLine("\n\nЧастота общих элементов в первом массиве:");
            foreach (int num in commonElements)
            {
                int count = 0;
                foreach (int item in arr1)
                {
                    if (item == num) count++;
                }
                Console.WriteLine($"  {num}: {count} раз(а)");
            }
        }
        else
        {
            Console.WriteLine("Общих элементов нет.");
        }
        
        HashSet<int> set1 = new HashSet<int>(arr1);
        bool isSubset = set1.IsSubsetOf(set2);
        bool isSuperset = set1.IsSupersetOf(set2);
        
        Console.WriteLine($"\nПроверка на множества:");
        Console.WriteLine($"Первый массив ⊆ Второй массив: {isSubset}");
        Console.WriteLine($"Первый массив ⊇ Второй массив: {isSuperset}");
    }
}