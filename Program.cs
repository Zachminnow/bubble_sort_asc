using System;
using System.Diagnostics;

// ── Stats record ─────────────────────────────────────────────────────────────

public record SortStats(int Comparisons, int Swaps, int Passes, long ElapsedMs);

// ── Sorter ────────────────────────────────────────────────────────────────────

public static class BubbleSorter
{
    public static SortStats Sort(int[] arr, bool verbose = false)
    {
        if (arr is null) throw new ArgumentNullException(nameof(arr));

        int n           = arr.Length;
        int comparisons = 0;
        int swaps       = 0;
        int passes      = 0;
        var sw          = Stopwatch.StartNew();

        for (int i = 0; i < n - 1; i++)
        {
            passes++;
            bool swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                comparisons++;

                if (verbose)
                    Console.WriteLine($"  Compare [{j}]={arr[j]:D3}  [{j + 1}]={arr[j + 1]:D3}");

                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swaps++;
                    swapped = true;

                    if (verbose)
                        Console.WriteLine($"  Swap    [{j}] <-> [{j + 1}]  =>  [ {string.Join(", ", arr)} ]");
                }
            }

            if (verbose)
                Console.WriteLine($"Pass {passes} done: [ {string.Join(", ", arr)} ]");

            if (!swapped) break;
        }

        sw.Stop();
        return new SortStats(comparisons, swaps, passes, sw.ElapsedMilliseconds);
    }
}

// ── Entry point ───────────────────────────────────────────────────────────────

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Banner("Bubble Sort — Ascending");

        RunDemo("Already sorted",    new[] { 1, 2, 3, 4, 5 });
        RunDemo("Reverse sorted",    new[] { 5, 4, 3, 2, 1 });
        RunDemo("Random (small)",    new[] { 38, 27, 43, 3, 9, 82, 10 });
        RunDemo("Single element",    new[] { 42 });
        RunDemo("All equal",         new[] { 7, 7, 7, 7 });
        RunDemo("Negatives + zeros", new[] { -5, 0, -3, 8, -1, 0, 6 });

        Console.WriteLine();
        Separator();
        Console.WriteLine("Verbose walkthrough: [ 5, 3, 8, 1, 9, 2 ]");
        Separator();

        int[] demo  = { 5, 3, 8, 1, 9, 2 };
        var   stats = BubbleSorter.Sort(demo, verbose: true);
        PrintStats(stats);
        Console.WriteLine($"Result: [ {string.Join(", ", demo)} ]");

        Console.WriteLine();
        Separator();
        Console.Write("Enter your own numbers (comma-separated): ");
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            try
            {
                int[] userArr = Array.ConvertAll(
                    input.Split(',', StringSplitOptions.RemoveEmptyEntries),
                    s => int.Parse(s.Trim())
                );

                Console.WriteLine($"Before: [ {string.Join(", ", userArr)} ]");
                var s = BubbleSorter.Sort(userArr);
                Console.WriteLine($"After : [ {string.Join(", ", userArr)} ]");
                PrintStats(s);
            }
            catch (FormatException)
            {
                Console.WriteLine("Could not parse input — please enter integers only.");
            }
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey(intercept: true);
    }

    static void RunDemo(string label, int[] arr)
    {
        Console.WriteLine();
        Console.WriteLine($"  {label}");
        Console.WriteLine($"  Before : [ {string.Join(", ", arr)} ]");
        var stats = BubbleSorter.Sort(arr);
        Console.WriteLine($"  After  : [ {string.Join(", ", arr)} ]");
        Console.WriteLine($"  => {stats.Comparisons} comparisons, {stats.Swaps} swaps, {stats.Passes} pass(es)");
    }

    static void PrintStats(SortStats s) =>
        Console.WriteLine($"\n  Comparisons : {s.Comparisons}" +
                          $"\n  Swaps       : {s.Swaps}"       +
                          $"\n  Passes      : {s.Passes}"      +
                          $"\n  Elapsed     : {s.ElapsedMs} ms");

    static void Banner(string title)
    {
        string line = new('=', title.Length + 4);
        Console.WriteLine($"+{line}+");
        Console.WriteLine($"|  {title}  |");
        Console.WriteLine($"+{line}+");
    }

    static void Separator() =>
        Console.WriteLine(new string('-', 50));
}