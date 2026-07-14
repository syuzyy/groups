using System;

namespace groups
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            Console.WriteLine("Enter names and done when finish");
            while (true)
            {
                string name = Console.ReadLine();

                if (name.ToLower() == "done")
                    break;

                names.Add(name);
            }

            Random rng = new Random();

            for (int i = names.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);

                string temp = names[i];
                names[i] = names[j];
                names[j] = temp;
            }

            for (int i = 0; i < names.Count; i += 2)
            {
                if (i + 1 < names.Count)
                    Console.WriteLine(names[i] + " " + names[i + 1]);
                else
                    Console.WriteLine(names[i]);
            }
        }
    }
}