using System;
using System.Collections.Generic;

/// <summary>
/// Presentation layer: menus and screens. It asks TournamentManager to do the real work.
/// </summary>
public class TournamentApp
{
    private TournamentManager manager;

    public TournamentApp(TournamentManager manager)
    {
        this.manager = manager;
    }

    public void Run()
    {
        Logger.GetInstance().Log("Program started.");
        bool running = true;
        while (running)
        {
            ConsoleUI.ShowHeader("Main Menu");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Registrations",
                "2. Reports",
                "0. Exit"
            });
            int choice = InputValidator.ReadMenuChoice(2);
            switch (choice)
            {
                case 1:
                    ShowRegistrationsMenu();
                    break;
                case 2:
                    ShowReportsMenu();
                    break;
                case 0:
                    if (InputValidator.ReadYesNo("Are you sure you want to exit?"))
                        running = false;
                    break;
            }
        }
        Logger.GetInstance().Log("Program finished.");
        ConsoleUI.ShowSuccess("Goodbye!");
    }


    private void ShowRegistrationsMenu()
    {
        bool back = false;

        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Registrations");

            ConsoleUI.ShowMenu(new string[]
            {
            "1. Register an entrant",
            "2. View all entrants",
            "3. Change an entrant's tier",
            "4. Withdraw an entrant",
            "0. Back to Main Menu"
            });

            int choice = InputValidator.ReadMenuChoice(4);

            switch (choice)
            {
                case 1:
                    RegisterEntrant();
                    break;

                case 2:
                    ViewAllEntrants();
                    break;

                case 3:
                    ChangeTier();
                    break;

                case 4:
                    WithdrawEntrant();
                    break;

                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void ShowReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Reports");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Entrants per tier",
                "2. Find an entrant by tag",
                "0. Back to Main Menu"
            });
            int choice = InputValidator.ReadMenuChoice(2);
            switch (choice)
            {
                case 1:
                    ShowTierReport();
                    break;
                case 2:
                    FindEntrant();
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void ShowTierReport()
    {
        ConsoleUI.ShowHeader("Main Menu > Reports > Entrants per tier");
        foreach (string tier in TournamentManager.Tiers)
            Console.WriteLine($"  {tier,-10}{manager.CountByTier(tier),3}");
        ConsoleUI.Pause();
    }

    private void FindEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Reports > Find an entrant");
        string tag = InputValidator.ReadTag("Tag to find: ");
        Entrant entrant = manager.FindByTag(tag);
        if (entrant == null)
            ConsoleUI.ShowWarning("No entrant with the tag " + tag + ".");
        else
            ConsoleUI.ShowEntrantTable(new List<Entrant> { entrant });
        ConsoleUI.Pause();
    }

    private void ViewAllEntrants()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > All entrants");
        ConsoleUI.ShowEntrantTable(manager.GetAllSortedByTag());
        ConsoleUI.Pause();
    }

    private void ChangeTier()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Change tier");
        string tag = InputValidator.ReadTag("Tag: ");
        Entrant entrant = manager.FindByTag(tag);
        if (entrant == null)
        {
            ConsoleUI.ShowError("No entrant with the tag " + tag + ".");
        }
        else
        {
            Console.WriteLine("Current tier: " + entrant.Tier);
            string newTier = InputValidator.ReadChoiceFromList("New tier:", TournamentManager.Tiers);
            manager.ChangeTier(entrant, newTier);
            ConsoleUI.ShowSuccess(entrant.Tag + " is now " + newTier + ".");
        }
        ConsoleUI.Pause();
    }


    private void RegisterEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Register an entrant");

        // Read entrant tag
        string tag = InputValidator.ReadTag("Tag (3-15 letters, digits or _): ");

        // Check if tag already exists
        if (manager.TagExists(tag))
        {
            ConsoleUI.ShowError("The tag " + tag + " is already registered.");
            ConsoleUI.Pause();
            return;
        }

        // Read entrant details
        string email = InputValidator.ReadEmail("Email: ");

        int age = InputValidator.ReadIntInRange(
            "Age (13-60): ",
            TournamentManager.MinAge,
            TournamentManager.MaxAge
        );

        string tier = InputValidator.ReadChoiceFromList(
            "Rank tier:",
            TournamentManager.Tiers
        );

        // Display summary
        Console.WriteLine();
        Console.WriteLine("Please check the details:");
        Console.WriteLine("  Tag:   " + tag);
        Console.WriteLine("  Email: " + email);
        Console.WriteLine("  Age:   " + age);
        Console.WriteLine("  Tier:  " + tier);

        // Ask for confirmation
        bool confirm = InputValidator.ReadYesNo("Register this entrant?");

        if (!confirm)
        {
            ConsoleUI.ShowWarning("Registration cancelled.");
        }
        else
        {
            try
            {
                manager.Register(new Entrant(tag, email, age, tier));

                ConsoleUI.ShowSuccess(
                    tag + " is registered for the Sky Runner Cup."
                );
            }
            catch (DuplicateEntrantException ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
        }

        ConsoleUI.Pause();
    }


    private void WithdrawEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Withdraw an entrant");

        // Read the entrant's tag
        string tag = InputValidator.ReadTag("Tag to withdraw: ");

        // Find the entrant
        Entrant entrant = manager.FindByTag(tag);

        if (entrant == null)
        {
            ConsoleUI.ShowError("No entrant with the tag " + tag + ".");
            ConsoleUI.Pause();
            return;
        }

        // Display entrant details
        ConsoleUI.ShowEntrantTable(new List<Entrant> { entrant });

        // Ask for confirmation
        bool confirm = InputValidator.ReadYesNo(
            "Withdraw " + entrant.Tag + " from the tournament? This cannot be undone."
        );

        if (confirm)
        {
            manager.Withdraw(entrant.Tag);

            ConsoleUI.ShowSuccess(entrant.Tag + " has been withdrawn.");
        }
        else
        {
            ConsoleUI.ShowWarning("Withdrawal cancelled.");
        }

        ConsoleUI.Pause();
    }
}
