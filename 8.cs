using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 8: Команда из 4 лучших спортсменов ===\n");
        Console.WriteLine("Введите результаты забега на 100м в секундах\n");

        Console.Write("Введите результаты спортсменов через пробел: ");
        string[] input = Console.ReadLine().Split(' ');
        double[] times = new double[input.Length];
        
        for (int i = 0; i < input.Length; i++)
        {
            times[i] = double.Parse(input[i]);
        }
        
        if (times.Length < 4)
        {
            Console.WriteLine($"Ошибка: нужно минимум 4 спортсмена, а введено {times.Length}");
            return;
        }
        
        double[] sortedTimes = new double[times.Length];
        Array.Copy(times, sortedTimes, times.Length);
        Array.Sort(sortedTimes);
        
        double[] bestTimes = new double[4];
        int[] bestIndices = new int[4];
        
        for (int i = 0; i < 4; i++)
        {
            bestTimes[i] = sortedTimes[i];
            
            for (int j = 0; j < times.Length; j++)
            {
                if (Math.Abs(times[j] - bestTimes[i]) < 0.0001)
                {
                    bestIndices[i] = j;
                    times[j] = -1;
                    break;
                }
            }
        }
        
        for (int i = 0; i < input.Length; i++)
        {
            times[i] = double.Parse(input[i]);
        }
        

        Console.Write("\nВсе результаты: ");
        foreach (double time in times) Console.Write(time.ToString("F2") + " ");
        
        Console.WriteLine("\n\n4 лучших спортсмена для команды:");
        Console.WriteLine("№ | Индекс | Результат | Место");
        Console.WriteLine("--|--------|-----------|------");
        
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"{i + 1} | {bestIndices[i],6} | {bestTimes[i],9:F2} | {i + 1}");
        }
        
        Console.WriteLine($"\nСредний результат команды: {(bestTimes[0] + bestTimes[1] + bestTimes[2] + bestTimes[3]) / 4:F2} сек");
    }
}