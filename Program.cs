using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Exercise 2: Reverse Integers with Stack ===");
        Exercise2();

        Console.WriteLine("\n=== Exercise 7: Count Occurrences ===");
        Exercise7();

        Console.WriteLine("\n=== Exercise 9: Sequence with Queue ===");
        Exercise9();
    }

    // Exercise 2: Read N integers and print them in reverse using Stack<int>
    static void Exercise2()
    {
        Console.Write("Enter how many integers to read (N): ");
        int n = int.Parse(Console.ReadLine());

        Stack<int> stack = new Stack<int>();

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Enter integer {i + 1}: ");
            int value = int.Parse(Console.ReadLine());
            stack.Push(value);
        }

        Console.Write("Reversed: ");
        while (stack.Count > 0)
        {
            Console.Write(stack.Pop() + " ");
        }
        Console.WriteLine();
    }

    // Exercise 7: Count how many times each integer occurs in an array
    static void Exercise7()
    {
        int[] array = { 3, 4, 4, 2, 3, 3, 4, 3, 2 };

        Console.WriteLine("Array: {" + string.Join(", ", array) + "}");

        Dictionary<int, int> counts = new Dictionary<int, int>();

        foreach (int num in array)
        {
            if (counts.ContainsKey(num))
                counts[num]++;
            else
                counts[num] = 1;
        }

        // Sort by key and print
        SortedDictionary<int, int> sorted = new SortedDictionary<int, int>(counts);
        foreach (var pair in sorted)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value} times");
        }
    }

    // Exercise 9: Print first 50 elements of the sequence using Queue<int>
    static void Exercise9()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine());

        Queue<int> queue = new Queue<int>();
        queue.Enqueue(n);

        int printed = 0;

        while (printed < 50)
        {
            int m = queue.Dequeue();
            Console.Write(m + " ");
            printed++;

            if (printed >= 50) break;
            queue.Enqueue(m + 1);

            if (printed >= 50) break;
            queue.Enqueue(2 * m + 1);

            if (printed >= 50) break;
            queue.Enqueue(m + 2);
        }

        Console.WriteLine();
    }
}
