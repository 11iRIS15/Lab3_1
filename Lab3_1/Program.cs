using System;

class Activity1
{
    static void Main()
    {
        int[] ages = new int[5];
        int teenagerCount = 0;

        for (int i = 0; i < ages.Length; i++)
        {
            int age;
            do
            {
                Console.Write($"Enter age #{i + 1} (10-99): ");
                age = int.Parse(Console.ReadLine());
                if (age < 10 || age > 99)
                {
                    Console.WriteLine("Invalid age. Please enter a number between 10 and 99.");
                }
            } while (age < 10 || age > 99);

            ages[i] = age;

            if (age >= 13 && age <= 19)
                teenagerCount++;
        }

        Console.WriteLine("\nValid Ages Entered:");
        foreach (int age in ages)
        {
            Console.WriteLine(age);
        }

        Console.WriteLine($"\nNumber of teenagers (13-19): {teenagerCount}");
    }
}
