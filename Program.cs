namespace WorkshopRegistration;

public class Registration
{
    public string Name { get; set; }
    public string Workshop { get; set; }
    public string Session { get; set; }
    public string ExperienceLevel { get; set; }
    public bool NeedsLaptop { get; set; }
    public bool NeedsPrintedMaterials { get; set; }
    public string SpecialInstructions { get; set; }

    public Registration(
        string name,
        string workshop,
        string session,
        string experienceLevel,
        bool needsLaptop,
        bool needsPrintedMaterials)
    {
        Name = name;
        Workshop = workshop;
        Session = session;
        ExperienceLevel = experienceLevel;
        NeedsLaptop = needsLaptop;
        NeedsPrintedMaterials = needsPrintedMaterials;
        SpecialInstructions = string.Empty;
    }

    public string GetResourcesDescription()
    {
        var resources = new List<string>();
        if (NeedsLaptop)
        {
            resources.Add("Laptop provided");
        }

        if (NeedsPrintedMaterials)
        {
            resources.Add("Printed course materials");
        }

        return resources.Count == 0 ? "None" : string.Join(", ", resources);
    }

    public override string ToString()
    {
        var instructions = string.IsNullOrWhiteSpace(SpecialInstructions)
            ? "None"
            : SpecialInstructions;

        return $"Attendee: {Name}{Environment.NewLine}" +
               $"Workshop: {Workshop}{Environment.NewLine}" +
               $"Session: {Session}{Environment.NewLine}" +
               $"Experience level: {ExperienceLevel}{Environment.NewLine}" +
               $"Additional resources: {GetResourcesDescription()}{Environment.NewLine}" +
               $"Special instructions: {instructions}";
    }
}

public enum ReviewDialogResult
{
    None,
    OK,
    Cancel
}

public class RegistrationReviewDialog
{
    public object? Tag { get; set; }
    public ReviewDialogResult DialogResult { get; private set; } = ReviewDialogResult.None;

    public ReviewDialogResult ShowDialog()
    {
        if (Tag is not Registration registration)
        {
            throw new InvalidOperationException("The review dialog requires a Registration in Tag.");
        }

        Console.WriteLine();
        Console.WriteLine("=== Review Registration ===");
        Console.WriteLine(registration);
        Console.Write("Special instructions (optional): ");
        registration.SpecialInstructions = Console.ReadLine()?.Trim() ?? string.Empty;

        var confirmed = Program.ReadYesNo("Confirm this registration? (Y/N): ");
        DialogResult = confirmed ? ReviewDialogResult.OK : ReviewDialogResult.Cancel;

        if (!confirmed)
        {
            registration.SpecialInstructions = string.Empty;
        }

        return DialogResult;
    }
}

public static class Program
{
    private static readonly string[] Workshops =
    {
        "Introduction to C#",
        "Web Development",
        "Game Development",
        "Cybersecurity",
        "Mobile App Development"
    };

    private static readonly string[] Sessions =
    {
        "Morning Session",
        "Afternoon Session",
        "Evening Session"
    };

    private static readonly string[] ExperienceLevels =
    {
        "Beginner",
        "Intermediate",
        "Advanced"
    };

    public static void Main()
    {
        var registrations = new List<Registration>();
        var exit = false;

        while (!exit)
        {
            Console.WriteLine();
            Console.WriteLine("=== Workshop Registration Manager ===");
            Console.WriteLine("1. Create a new registration");
            Console.WriteLine("2. View all registrations");
            Console.WriteLine("3. Clear all registrations");
            Console.WriteLine("4. Exit");

            switch (ReadChoice("Choose an option: ", 1, 4))
            {
                case 1:
                    CreateRegistration(registrations);
                    break;
                case 2:
                    DisplayRegistrations(registrations);
                    break;
                case 3:
                    ClearRegistrations(registrations);
                    break;
                case 4:
                    exit = !ConfirmExit();
                    break;
            }
        }

        Console.WriteLine("Thank you for using Workshop Registration Manager.");
    }

    private static void CreateRegistration(List<Registration> registrations)
    {
        Console.WriteLine();
        Console.WriteLine("=== New Registration ===");
        var name = ReadRequiredText("Attendee name: ");
        var workshop = ReadNumberedChoice("Select a workshop:", Workshops);
        var session = ReadNumberedChoice("Select a session:", Sessions);
        var experienceLevel = ReadNumberedChoice("Select your experience level:", ExperienceLevels);
        var needsLaptop = ReadYesNo("Need a laptop provided? (Y/N): ");
        var needsPrintedMaterials = ReadYesNo("Need printed course materials? (Y/N): ");

        var registration = new Registration(
            name,
            workshop,
            session,
            experienceLevel,
            needsLaptop,
            needsPrintedMaterials);

        var reviewDialog = new RegistrationReviewDialog { Tag = registration };
        if (reviewDialog.ShowDialog() == ReviewDialogResult.OK)
        {
            registrations.Add(registration);
            Console.WriteLine("Registration confirmed and added.");
        }
        else
        {
            Console.WriteLine("Registration canceled.");
        }
    }

    private static void DisplayRegistrations(List<Registration> registrations)
    {
        Console.WriteLine();
        Console.WriteLine("=== Completed Registrations ===");
        if (registrations.Count == 0)
        {
            Console.WriteLine("There are no completed registrations.");
            return;
        }

        for (var index = 0; index < registrations.Count; index++)
        {
            Console.WriteLine();
            Console.WriteLine($"Registration {index + 1}");
            Console.WriteLine(registrations[index]);
        }
    }

    private static void ClearRegistrations(List<Registration> registrations)
    {
        if (registrations.Count == 0)
        {
            Console.WriteLine("There are no registrations to clear.");
            return;
        }

        if (ReadYesNo("Are you sure you want to delete all registrations? (Y/N): "))
        {
            registrations.Clear();
            Console.WriteLine("All registrations have been cleared.");
        }
        else
        {
            Console.WriteLine("Registrations were not changed.");
        }
    }

    private static bool ConfirmExit()
    {
        return ReadYesNo("Are you sure you want to exit the application? (Y/N): ");
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("This value cannot be empty.");
        }
    }

    private static string ReadNumberedChoice(string prompt, IReadOnlyList<string> options)
    {
        Console.WriteLine(prompt);
        for (var index = 0; index < options.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {options[index]}");
        }

        var choice = ReadChoice("Enter your selection: ", 1, options.Count);
        return options[choice - 1];
    }

    private static int ReadChoice(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var choice) &&
                choice >= minimum &&
                choice <= maximum)
            {
                return choice;
            }

            Console.WriteLine($"Please enter a number from {minimum} to {maximum}.");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var answer = Console.ReadLine()?.Trim();
            if (string.Equals(answer, "Y", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "Yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(answer, "N", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "No", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Console.WriteLine("Please enter Y/Yes or N/No.");
        }
    }
}
