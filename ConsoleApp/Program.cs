using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args) {
        // TODO:
        // Create an empty dictionary that maps username to login count.
        Dictionary<string, int> loginCount = [];

        while (true)
        {
            Console.Write("Enter a username (or press ENTER to quit): ");
            string? username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
                break;

            username = username.Trim();

            if (loginCount.ContainsKey(username))
            {
                loginCount[username] = loginCount[username] + 1;
            }
            else
            {
                loginCount.Add(username, 1);
            }

            Console.WriteLine($"{username} has logged in {loginCount[username]} time(s).");
        }

        Console.WriteLine("Done.");
    }
}