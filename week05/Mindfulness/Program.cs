using System;

/*
 * EXCEEDING REQUIREMENTS
 * 1. No-repeat prompts/questions: PromptPool never repeats a prompt or question
 *    until all of them have been used once in the session.
 * 2. Saved log: ActivityLog saves every completed activity (date, name, seconds)
 *    to mindfulness_log.txt and can load and display it from the menu (option 4),
 *    including totals.
 * 3. Breathing animation: a bar grows while breathing in and shrinks while
 *    breathing out, along with a countdown.
 */
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Activity activity = null;

            switch (choice)
            {
                case "1": activity = new BreathingActivity(); break;
                case "2": activity = new ReflectionActivity(); break;
                case "3": activity = new ListingActivity(); break;
                case "4": ActivityLog.Show(); break;
                case "5": return;
                default:
                    Console.WriteLine("Invalid choice.");
                    System.Threading.Thread.Sleep(1000);
                    break;
            }

            activity?.Run();
        }
    }
}
