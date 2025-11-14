using Streams;
using System;
using System.IO;
using System.Linq;

public class Program
{
    static Magazine currentMagazine;

    static void ReplaceWords()
    {
        Console.Write("Enter source file path: ");
        string path = Console.ReadLine();

        Console.Write("Enter word to search: ");
        string search = Console.ReadLine();

        Console.Write("Enter replacement: ");
        string replacement = Console.ReadLine();

        string text = File.ReadAllText(path);
        string result = text.Replace(search, replacement);

        Console.WriteLine(result);
    }

    static void AnalyzeNumbers()
    {
        Console.Write("Enter numbers file path: ");
        string path = Console.ReadLine();

        var nums = File.ReadAllLines(path).Select(int.Parse).ToList();

        int positive = nums.Count(x => x > 0);
        int negative = nums.Count(x => x < 0);
        int twoDigit = nums.Count(x => Math.Abs(x) >= 10 && Math.Abs(x) <= 99);

        Console.WriteLine("Positive: " + positive);
        Console.WriteLine("Negative: " + negative);
        Console.WriteLine("Two-digit: " + twoDigit);

        File.WriteAllLines("positive.txt", nums.Where(x => x > 0).Select(x => x.ToString()));
        File.WriteAllLines("negative.txt", nums.Where(x => x < 0).Select(x => x.ToString()));
        File.WriteAllLines("twodigit.txt", nums.Where(x => Math.Abs(x) >= 10 && Math.Abs(x) <= 99).Select(x => x.ToString()));
    }

    static Magazine InputMagazine()
    {
        Magazine m = new Magazine();

        Console.Write("Magazine title: ");
        m.Title = Console.ReadLine();

        Console.Write("Publisher: ");
        m.Publisher = Console.ReadLine();

        Console.Write("Release date (yyyy-mm-dd): ");
        m.ReleaseDate = DateTime.Parse(Console.ReadLine());

        Console.Write("Pages: ");
        m.Pages = int.Parse(Console.ReadLine());

        return m;
    }

    static void ShowMagazine(Magazine m)
    {
        Console.WriteLine("Title: " + m.Title);
        Console.WriteLine("Publisher: " + m.Publisher);
        Console.WriteLine("Date: " + m.ReleaseDate.ToShortDateString());
        Console.WriteLine("Pages: " + m.Pages);
    }

    static void SerializeMagazine(Magazine m)
    {
        Console.Write("Enter file name: ");
        string file = Console.ReadLine();

        using (FileStream fs = new FileStream(file, FileMode.Create))
        using (BinaryWriter w = new BinaryWriter(fs))
        {
            w.Write(m.Title);
            w.Write(m.Publisher);
            w.Write(m.ReleaseDate.ToBinary());
            w.Write(m.Pages);
        }
    }

    static Magazine DeserializeMagazine()
    {
        Console.Write("Enter file name to load: ");
        string file = Console.ReadLine();

        using (FileStream fs = new FileStream(file, FileMode.Open))
        using (BinaryReader r = new BinaryReader(fs))
        {
            Magazine m = new Magazine();
            m.Title = r.ReadString();
            m.Publisher = r.ReadString();
            m.ReleaseDate = DateTime.FromBinary(r.ReadInt64());
            m.Pages = r.ReadInt32();
            return m;
        }
    }

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. Replace words");
            Console.WriteLine("2. Analyze numbers");
            Console.WriteLine("3. Input magazine");
            Console.WriteLine("4. Show magazine");
            Console.WriteLine("5. Serialize magazine");
            Console.WriteLine("6. Deserialize magazine");
            Console.WriteLine("7. Exit");

            string c = Console.ReadLine();
            Console.Clear();

            if (c == "1")
                ReplaceWords();
            else if (c == "2")
                AnalyzeNumbers();
            else if (c == "3")
                currentMagazine = InputMagazine();
            else if (c == "4" && currentMagazine != null)
                ShowMagazine(currentMagazine);
            else if (c == "5" && currentMagazine != null)
                SerializeMagazine(currentMagazine);
            else if (c == "6")
                currentMagazine = DeserializeMagazine();
            else if (c == "7")
                break;

            Console.WriteLine();
        }
    }
}
