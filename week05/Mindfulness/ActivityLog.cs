using System;
using System.IO;

// Guarda y lee un registro de actividades en un archivo de texto.
static class ActivityLog
{
    private const string FileName = "mindfulness_log.txt";

    public static void Record(string name, int seconds)
    {
        File.AppendAllText(FileName, $"{DateTime.Now:yyyy-MM-dd HH:mm}|{name}|{seconds}{Environment.NewLine}");
    }

    public static void Show()
    {
        Console.Clear();
        Console.WriteLine("=== Activity Log ===\n");
        if (!File.Exists(FileName))
        {
            Console.WriteLine("No activities recorded yet.");
        }
        else
        {
            int total = 0;
            int count = 0;
            foreach (string line in File.ReadAllLines(FileName))
            {
                string[] parts = line.Split('|');
                if (parts.Length == 3 && int.TryParse(parts[2], out int secs))
                {
                    Console.WriteLine($"{parts[0]}  {parts[1],-10} {secs} seconds");
                    total += secs;
                    count++;
                }
            }
            Console.WriteLine($"\nTotal: {count} activities, {total} seconds.");
        }
        Console.WriteLine("\nPress enter to return to the menu.");
        Console.ReadLine();
    }
}
