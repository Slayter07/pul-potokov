using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Task1_MinMax();
        Task2_FileSums();
        Task3_StudentReports();
        Task4_PrimesToFiles();
        Task5_WordStats();
        Task6_BankTransactions();
        Task7_RLE();
        Task10_CaesarFiles();
    }

    static void Task1_MinMax()
    {
        int n = 1_000_000;
        int parts = 8;
        int[] arr = new int[n];
        Random r = new Random();
        for (int i = 0; i < n; i++) arr[i] = r.Next(1, 1_000_000);

        int[] mins = new int[parts];
        int[] maxs = new int[parts];

        Task[] tasks = new Task[parts];
        int size = n / parts;

        for (int p = 0; p < parts; p++)
        {
            int idx = p;
            tasks[p] = Task.Run(() =>
            {
                int start = idx * size;
                int end = (idx == parts - 1) ? n : start + size;
                int localMin = int.MaxValue, localMax = int.MinValue;
                for (int i = start; i < end; i++)
                {
                    if (arr[i] < localMin) localMin = arr[i];
                    if (arr[i] > localMax) localMax = arr[i];
                }
                mins[idx] = localMin;
                maxs[idx] = localMax;
            });
        }

        Task.WaitAll(tasks);

        int gmin = mins.Min();
        int gmax = maxs.Max();
        Console.WriteLine($"Task1: Global Min={gmin}, Max={gmax}");
    }

    static void Task2_FileSums()
    {
        int files = 6;
        int[] sums = new int[files];
        Task[] tasks = new Task[files];

        for (int i = 0; i < files; i++)
            File.WriteAllLines($"nums{i}.txt", Enumerable.Range(1, 20).Select(x => x.ToString()));

        for (int i = 0; i < files; i++)
        {
            int id = i;
            tasks[i] = Task.Run(() =>
            {
                int sum = File.ReadAllLines($"nums{id}.txt").Select(int.Parse).Sum();
                sums[id] = sum;
            });
        }

        Task.WaitAll(tasks);

        int total = sums.Sum();
        for (int i = 0; i < files; i++)
            Console.WriteLine($"File{i} sum = {sums[i]}");

        Console.WriteLine($"Total = {total}");
    }

    class Student
    {
        public string Name;
        public List<int> Marks;
    }

    static void Task3_StudentReports()
    {
        var students = new List<Student>();
        Random r = new Random();

        for (int i = 0; i < 10; i++)
        {
            students.Add(new Student
            {
                Name = "Student_" + i,
                Marks = Enumerable.Range(0, 5).Select(x => r.Next(60, 100)).ToList()
            });
        }

        Task[] tasks = new Task[students.Count];

        for (int i = 0; i < students.Count; i++)
        {
            int id = i;
            tasks[i] = Task.Run(() =>
            {
                var s = students[id];
                double avg = s.Marks.Average();
                int min = s.Marks.Min();
                int max = s.Marks.Max();

                string text =
                    $"Name: {s.Name}\n" +
                    $"Avg: {avg}\nMin: {min}\nMax: {max}";

                File.WriteAllText($"report_{id}.txt", text);
            });
        }

        Task.WaitAll(tasks);
        Console.WriteLine("Task3: Reports created");
    }

    static void Task4_PrimesToFiles()
    {
        int start = 1, end = 10000;
        int blocks = 5;
        int size = (end - start + 1) / blocks;
        Task[] tasks = new Task[blocks];

        for (int b = 0; b < blocks; b++)
        {
            int id = b;
            tasks[b] = Task.Run(() =>
            {
                int s = start + id * size;
                int e = (id == blocks - 1) ? end : s + size - 1;

                List<int> primes = new List<int>();
                for (int i = s; i <= e; i++)
                    if (IsPrime(i)) primes.Add(i);

                File.WriteAllLines($"primes_{id}.txt", primes.Select(x => x.ToString()));
            });
        }

        Task.WaitAll(tasks);

        using StreamWriter sw = new StreamWriter("all_primes.txt");
        for (int i = 0; i < blocks; i++)
            foreach (var line in File.ReadAllLines($"primes_{i}.txt"))
                sw.WriteLine(line);

        Console.WriteLine("Task4: primes merged");
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }

    class WordStat
    {
        public int Words;
        public int Unique;
        public string Longest;
    }

    static void Task5_WordStats()
    {
        int files = 8;
        WordStat[] stats = new WordStat[files];
        Task[] tasks = new Task[files];

        for (int i = 0; i < files; i++)
            File.WriteAllText($"text{i}.txt", "example text with some words example parallel threads");

        for (int i = 0; i < files; i++)
        {
            int id = i;
            tasks[i] = Task.Run(() =>
            {
                string text = File.ReadAllText($"text{id}.txt");
                var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                stats[id] = new WordStat
                {
                    Words = words.Length,
                    Unique = words.Distinct().Count(),
                    Longest = words.OrderByDescending(w => w.Length).First()
                };
            });
        }

        Task.WaitAll(tasks);

        Console.WriteLine("File\tWords\tUnique\tLongest");
        for (int i = 0; i < files; i++)
            Console.WriteLine($"{i}\t{stats[i].Words}\t{stats[i].Unique}\t{stats[i].Longest}");
    }

    class Transaction
    {
        public string From;
        public string To;
        public int Amount;
    }

    static void Task6_BankTransactions()
    {
        Random r = new Random();
        var trans = new List<Transaction>();

        for (int i = 0; i < 12; i++)
            trans.Add(new Transaction { From = "A", To = "B", Amount = r.Next(100, 1000) });

        bool[] results = new bool[trans.Count];
        Task[] tasks = new Task[trans.Count];

        for (int i = 0; i < trans.Count; i++)
        {
            int id = i;
            tasks[i] = Task.Run(() =>
            {
                Thread.Sleep(r.Next(100, 500));
                results[id] = r.Next(2) == 1;
            });
        }

        Task.WaitAll(tasks);

        int ok = results.Count(x => x);
        int sum = trans.Where((t, i) => results[i]).Sum(t => t.Amount);

        Console.WriteLine($"Success: {ok}, Sum: {sum}");
    }

    static void Task7_RLE()
    {
        string[] data =
        {
            "aaabbc","xxxxxy","hellooo","wwwwaa",
            "ssssssssaaaaa","parallel","compression","aaaabbbb"
        };

        string[] compressed = new string[data.Length];
        Task[] tasks = new Task[data.Length];

        for (int i = 0; i < data.Length; i++)
        {
            int id = i;
            tasks[i] = Task.Run(() =>
            {
                string res = RLE(data[id]);
                compressed[id] = res;
                File.WriteAllText($"rle_{id}.txt", res);
            });
        }

        Task.WaitAll(tasks);

        Console.WriteLine("Original\tCompressed\t%");
        for (int i = 0; i < data.Length; i++)
        {
            double ratio = (double)compressed[i].Length / data[i].Length * 100;
            Console.WriteLine($"{data[i]}\t{compressed[i]}\t{ratio:F1}%");
        }
    }

    static string RLE(string s)
    {
        StringBuilder sb = new StringBuilder();
        int count = 1;

        for (int i = 1; i <= s.Length; i++)
        {
            if (i < s.Length && s[i] == s[i - 1])
                count++;
            else
            {
                sb.Append(count > 1 ? count.ToString() : "");
                sb.Append(s[i - 1]);
                count = 1;
            }
        }

        return sb.ToString();
    }

    static void Task10_CaesarFiles()
    {
        int files = 6;
        Task[] tasks = new Task[files];

        for (int i = 0; i < files; i++)
            File.WriteAllText($"orig{i}.txt", "sample text for encryption");

        for (int i = 0; i < files; i++)
        {
            int id = i;
            int shift = id + 1;

            tasks[i] = Task.Run(() =>
            {
                string text = File.ReadAllText($"orig{id}.txt");
                string enc = Caesar(text, shift);
                string dec = Caesar(enc, -shift);

                File.WriteAllText($"encrypted_{id}.txt", enc);
                File.WriteAllText($"decrypted_{id}.txt", dec);

                bool ok = text == dec;
                Console.WriteLine($"File{id} decrypted ok: {ok}");
            });
        }

        Task.WaitAll(tasks);
    }

    static string Caesar(string text, int shift)
    {
        char[] res = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
            res[i] = (char)(text[i] + shift);
        return new string(res);
    }
}

//я устал босс :(