using System;
using System.Text.RegularExpressions;

/// <summary>
/// Reads input and keeps asking until it is valid. Nothing here should ever crash.
/// </summary>
public static class InputValidator
{

    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            input = input.Trim();

            int value;

            if (!int.TryParse(input, out value))
            {
                ConsoleUI.ShowError("Please enter a whole number.");
            }
            else if (value < min || value > max)
            {
                ConsoleUI.ShowError("Please enter a number from " + min + " to " + max + ".");
            }
            else
            {
                return value;
            }
        }
    }


    

public static string ReadTag(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string tag = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrEmpty(tag))
            {
                ConsoleUI.ShowError("Tag cannot be empty.");
            }
            else if (tag.Length < 3 || tag.Length > 15)
            {
                ConsoleUI.ShowError("Tag must be between 3 and 15 characters.");
            }
            else if (!Regex.IsMatch(tag, "^[A-Za-z0-9_]+$"))
            {
                ConsoleUI.ShowError("Tag can only contain letters, numbers and underscores.");
            }
            else
            {
                return tag;
            }
        }
    }


    
public static string ReadEmail(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string email = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrEmpty(email))
        {
            ConsoleUI.ShowError("Email cannot be empty.");
        }
        else if (email.Length > 50)
        {
            ConsoleUI.ShowError("Email must be 50 characters or fewer.");
        }
        else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ConsoleUI.ShowError("Please enter a valid email address.");
        }
        else
        {
            return email;
        }
    }
}

    public static int ReadMenuChoice(int maxOption)
    {
        return ReadIntInRange("Choose an option (0-" + maxOption + "): ", 0, maxOption);
    }

    public static bool ReadYesNo(string question)
    {
        while (true)
        {
            Console.Write(question + " (Y/N): ");
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (input == "Y" || input == "YES")
                return true;
            if (input == "N" || input == "NO")
                return false;
            ConsoleUI.ShowError("Please type Y or N.");
        }
    }

    /// <summary>
    /// Shows a numbered list and returns the item the user picks.
    /// The user never types the value itself, so it cannot be misspelled.
    /// </summary>
    public static string ReadChoiceFromList(string title, string[] items)
    {
        Console.WriteLine(title);
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + items[i]);
        int choice = ReadIntInRange("Choose (1-" + items.Length + "): ", 1, items.Length);
        return items[choice - 1];
    }
}
