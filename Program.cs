using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void ShowFile()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (File.Exists(path))
        {
            string text = File.ReadAllText(path);
            Console.WriteLine("\nFile content:");
            Console.WriteLine(text);
        }
        else
        {
            Console.WriteLine("File not found!");
        }
    }

    static void ArrayFile()
    {
        Console.WriteLine("Enter array size:");
        int size = int.Parse(Console.ReadLine());

        int[] array = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.WriteLine("Enter element " + (i + 1) + ":");
            array[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("1 - Save array");
        Console.WriteLine("2 - Load array");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            File.WriteAllLines("array.txt", Array.ConvertAll(array, x => x.ToString()));
            Console.WriteLine("Array saved!");
        }
        else if (choice == 2)
        {
            if (File.Exists("array.txt"))
            {
                string[] lines = File.ReadAllLines("array.txt");

                int[] loadedArray = Array.ConvertAll(lines, int.Parse);

                Console.WriteLine("Loaded array:");

                foreach (int number in loadedArray)
                    Console.Write(number + " ");

                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("File not found!");
            }
        }
    }

    static void RandomNumbers()
    {
        Random random = new Random();

        int evenCount = 0;
        int oddCount = 0;

        using (StreamWriter evenFile = new StreamWriter("even.txt"))
        using (StreamWriter oddFile = new StreamWriter("odd.txt"))
        {
            for (int i = 0; i < 10000; i++)
            {
                int number = random.Next(-100000, 100001);

                if (number % 2 == 0)
                {
                    evenFile.WriteLine(number);
                    evenCount++;
                }
                else
                {
                    oddFile.WriteLine(number);
                    oddCount++;
                }
            }
        }

        Console.WriteLine("Even numbers: " + evenCount);
        Console.WriteLine("Odd numbers: " + oddCount);
        Console.WriteLine("Total numbers: " + (evenCount + oddCount));
        Console.WriteLine("Files saved!");
    }

    static void SearchFile()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(path);

        Console.WriteLine("Enter word to search:");
        string word = Console.ReadLine();

        if (string.IsNullOrEmpty(word))
        {
            Console.WriteLine("Word cannot be empty!");
            return;
        }

        int count = 0;
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            int position = 0;

            while ((position = lines[i].IndexOf(word, position, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                Console.WriteLine("Found at line " + (i + 1) +
                                  ", position " + (position + 1));
                position += word.Length;
            }
        }

        if (count == 0)
            Console.WriteLine("Word not found!");
        else
            Console.WriteLine("Found: " + count + " times");

        char[] chars = word.ToCharArray();
        Array.Reverse(chars);
        string reversedWord = new string(chars);

        int reversedCount = 0;
        int index = 0;

        while ((index = text.IndexOf(reversedWord, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            reversedCount++;
            index += reversedWord.Length;
        }

        Console.WriteLine("Reversed word: " + reversedWord);
        Console.WriteLine("Reversed word found: " + reversedCount + " times");
    }

    static void FileStatistics()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(path);

        int sentences = Regex.Matches(text, @"[^.!?]+[.!?]*").Count;
        int upper = 0;
        int lower = 0;
        int vowels = 0;
        int consonants = 0;
        int digits = 0;

        string vowelLetters = "аеєиіїоуюяaeiouy";

        foreach (char c in text)
        {
            if (char.IsUpper(c))
                upper++;

            if (char.IsLower(c))
                lower++;

            if (char.IsDigit(c))
                digits++;

            if (char.IsLetter(c))
            {
                if (vowelLetters.Contains(char.ToLower(c)))
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("Sentences: " + sentences);
        Console.WriteLine("Uppercase letters: " + upper);
        Console.WriteLine("Lowercase letters: " + lower);
        Console.WriteLine("Vowels: " + vowels);
        Console.WriteLine("Consonants: " + consonants);
        Console.WriteLine("Digits: " + digits);
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nChoose task:");
            Console.WriteLine("1 - View file");
            Console.WriteLine("2 - Save or load array");
            Console.WriteLine("3 - Generate random numbers");
            Console.WriteLine("4 - Search in file");
            Console.WriteLine("5 - File statistics");
            Console.WriteLine("0 - Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    ShowFile();
                    break;

                case 2:
                    ArrayFile();
                    break;

                case 3:
                    RandomNumbers();
                    break;

                case 4:
                    SearchFile();
                    break;

                case 5:
                    FileStatistics();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Wrong choice!");
                    break;
            }
        }
    }
}
