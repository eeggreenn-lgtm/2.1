using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 11: Проверка равенства двух множеств ===\n");
        
        Console.Write("Введите элементы первого множества через пробел: ");
        string[] input1 = Console.ReadLine().Split(' ');
        int[] set1 = new int[input1.Length];
        
        for (int i = 0; i < input1.Length; i++)
        {
            set1[i] = int.Parse(input1[i]);
        }
        
        Console.Write("Введите элементы второго множества через пробел: ");
        string[] input2 = Console.ReadLine().Split(' ');
        int[] set2 = new int[input2.Length];
        
        for (int i = 0; i < input2.Length; i++)
        {
            set2[i] = int.Parse(input2[i]);
        }
        
        HashSet<int> hashSet1 = new HashSet<int>(set1);
        HashSet<int> hashSet2 = new HashSet<int>(set2);
        
        bool areEqual = hashSet1.SetEquals(hashSet2);
        bool isSubset1 = hashSet1.IsSubsetOf(hashSet2);
        bool isSubset2 = hashSet2.IsSubsetOf(hashSet1);
        bool isProperSubset1 = hashSet1.IsProperSubsetOf(hashSet2);
        bool isProperSubset2 = hashSet2.IsProperSubsetOf(hashSet1);
        
        Console.Write("\nПервое множество (с дубликатами): ");
        foreach (int num in set1) Console.Write(num + " ");
        
        Console.Write("\nВторое множество (с дубликатами): ");
        foreach (int num in set2) Console.Write(num + " ");
        
        Console.WriteLine("\n\nАнализ как множеств (без учета дубликатов и порядка):");
        
        List<int> sortedSet1 = new List<int>(hashSet1);
        sortedSet1.Sort();
        List<int> sortedSet2 = new List<int>(hashSet2);
        sortedSet2.Sort();
        
        Console.Write("Первое множество (уникальные): ");
        foreach (int num in sortedSet1) Console.Write(num + " ");
        
        Console.Write($"\nВторое множество (уникальные): ");
        foreach (int num in sortedSet2) Console.Write(num + " ");
        
        Console.WriteLine($"\n\nРазмер первого множества: {hashSet1.Count}");
        Console.WriteLine($"Размер второго множества: {hashSet2.Count}");
        
        if (areEqual)
        {
            Console.WriteLine("✓ Множества РАВНЫ");
        }
        else
        {
            Console.WriteLine("✗ Множества НЕ РАВНЫ");
            
            HashSet<int> onlyInFirst = new HashSet<int>(hashSet1);
            onlyInFirst.ExceptWith(hashSet2);
            
            HashSet<int> onlyInSecond = new HashSet<int>(hashSet2);
            onlyInSecond.ExceptWith(hashSet1);
            
            if (onlyInFirst.Count > 0)
            {
                Console.Write($"\nЭлементы только в первом множестве: ");
                List<int> sortedOnlyFirst = new List<int>(onlyInFirst);
                sortedOnlyFirst.Sort();
                foreach (int num in sortedOnlyFirst) Console.Write(num + " ");
            }
            
            if (onlyInSecond.Count > 0)
            {
                Console.Write($"\nЭлементы только во втором множестве: ");
                List<int> sortedOnlySecond = new List<int>(onlyInSecond);
                sortedOnlySecond.Sort();
                foreach (int num in sortedOnlySecond) Console.Write(num + " ");
            }
            
            Console.WriteLine($"\n\nОтношения между множествами:");
            Console.WriteLine($"Первое ⊆ Второе: {isSubset1}");
            Console.WriteLine($"Второе ⊆ Первое: {isSubset2}");
            Console.WriteLine($"Первое ⊂ Второе (строгое подмножество): {isProperSubset1}");
            Console.WriteLine($"Второе ⊂ Первое (строгое подмножество): {isProperSubset2}");
            
            if (isSubset1 && !isSubset2)
            {
                Console.WriteLine("Первое множество является подмножеством второго");
            }
            else if (isSubset2 && !isSubset1)
            {
                Console.WriteLine("Второе множество является подмножеством первого");
            }
            else if (!isSubset1 && !isSubset2)
            {
                Console.WriteLine("Множества пересекаются, но ни одно не является подмножеством другого");
            }
        }
        
        HashSet<int> intersection = new HashSet<int>(hashSet1);
        intersection.IntersectWith(hashSet2);
        
        HashSet<int> union = new HashSet<int>(hashSet1);
        union.UnionWith(hashSet2);
        
        Console.WriteLine($"\nПересечение множеств ({intersection.Count} элементов):");
        if (intersection.Count > 0)
        {
            List<int> sortedIntersection = new List<int>(intersection);
            sortedIntersection.Sort();
            foreach (int num in sortedIntersection) Console.Write(num + " ");
        }
        else
        {
            Console.Write("пусто");
        }
        
        Console.WriteLine($"\n\nОбъединение множеств ({union.Count} элементов):");
        List<int> sortedUnion = new List<int>(union);
        sortedUnion.Sort();
        foreach (int num in sortedUnion) Console.Write(num + " ");
    }
}