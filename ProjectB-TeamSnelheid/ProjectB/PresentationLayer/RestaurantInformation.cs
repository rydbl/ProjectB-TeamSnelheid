using Spectre.Console;
using System.Text.Json;
using System.IO;

public static class RestaurantInformation
{
    // private static string dataFilePath = "restaurant_info.json";

    private static string restaurantName;
    private static string address;
    private static string phoneNumber;
    private static string cuisineType;
    private static string cancellationPolicy;
    private static string paymentMethods;
    private static List<string> houseRules;
    private static string openingHours;

    static RestaurantInformation()
    {
        RestaurantInfo.LoadRestaurantInformation();
    }

    // public static void PrintRestaurantInformationAdmin()
    // {
    //     AnsiConsole.MarkupLine($"[maroon]Restaurant Name:[/] {restaurantName}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Address:[/] {address}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Phone Number:[/] {phoneNumber}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Cuisine Type:[/] {cuisineType}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Cancellation Policy:[/] {cancellationPolicy}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Payment:[/] {paymentMethods}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine("[maroon]House Rules:[/]");

    //     for (int i = 0; i < houseRules.Count; i++)
    //     {
    //         AnsiConsole.MarkupLine($"[blue3]House Rule {i + 1}:[/] {houseRules[i]}");
    //     }
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Opening time Mon-Sun:[/] {openingHours}");

    //     GoBack.GoBackRestaurantInfo();
    // }
    // public static void PrintRestaurantInformationGuest()
    // {
    //     AnsiConsole.MarkupLine($"[maroon]Restaurant Name:[/] {restaurantName}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Address:[/] {address}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Phone Number:[/] {phoneNumber}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Cuisine Type:[/] {cuisineType}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Cancellation Policy:[/] {cancellationPolicy}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Payment:[/] {paymentMethods}");
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine("[maroon]House Rules:[/]");

    //     for (int i = 0; i < houseRules.Count; i++)
    //     {
    //         AnsiConsole.MarkupLine($"[blue3]House Rule {i + 1}:[/] {houseRules[i]}");
    //     }
    //     AnsiConsole.WriteLine("");
    //     AnsiConsole.MarkupLine($"[maroon]Opening time Mon-Sun:[/] {openingHours}");

    //     GoBack.GoBackStartingMenu();
    // }
    public static void PrintRestaurantInformation()
    {   
        AnsiConsole.MarkupLine($"[maroon]Restaurant Name:[/] {RestaurantInfo.restaurantName}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Address:[/] {RestaurantInfo.address}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Phone Number:[/] {RestaurantInfo.phoneNumber}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Cuisine Type:[/] {RestaurantInfo.cuisineType}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Cancellation Policy:[/] {RestaurantInfo.cancellationPolicy}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Payment:[/] {RestaurantInfo.paymentMethods}");
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine("[maroon]House Rules:[/]");

        for (int i = 0; i < RestaurantInfo.houseRules.Count; i++)
        {
            AnsiConsole.MarkupLine($"[blue3]House Rule {i + 1}:[/] {RestaurantInfo.houseRules[i]}");
        }
        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine($"[maroon]Opening time Mon-Sun:[/] {RestaurantInfo.openingHours}");

        // GoBack.GoBackUserMenu();
    }

    public static void EditRestaurantInformation()
    {
        RestaurantInfo.restaurantName = AnsiConsole.Ask<string>("Enter the [green]restaurant name[/]:", RestaurantInfo.restaurantName);
        RestaurantInfo.address = AnsiConsole.Ask<string>("Enter the [green]address[/]:", RestaurantInfo.address);
        RestaurantInfo.phoneNumber = AnsiConsole.Ask<string>("Enter the [green]phone number[/]:", RestaurantInfo.phoneNumber);
        RestaurantInfo.cuisineType = AnsiConsole.Ask<string>("Enter the [green]cuisine type[/]:", RestaurantInfo.cuisineType);
        RestaurantInfo.cancellationPolicy = AnsiConsole.Ask<string>("Enter the [green]cancellation policy[/]:", RestaurantInfo.cancellationPolicy);
        RestaurantInfo.paymentMethods = AnsiConsole.Ask<string>("Enter the [green]payment methods[/]:", RestaurantInfo.paymentMethods);

        AnsiConsole.MarkupLine("[yellow]Edit House Rules:[/]");
        for (int i = 0; i < RestaurantInfo.houseRules.Count; i++)
        {
            RestaurantInfo.houseRules[i] = AnsiConsole.Ask<string>($"House Rule {i + 1}:", RestaurantInfo.houseRules[i]);
        }

        if (AnsiConsole.Confirm("Do you want to add a new house rule?"))
        {
            string newRule;
            do
            {
                newRule = AnsiConsole.Prompt(new TextPrompt<string>("Enter a new house rule (or leave empty to stop):").AllowEmpty());
                if (!string.IsNullOrWhiteSpace(newRule))
                {
                    RestaurantInfo.houseRules.Add(newRule);
                }
            } while (!string.IsNullOrWhiteSpace(newRule));
        }

        RestaurantInfo.openingHours = AnsiConsole.Ask<string>("Enter the [green]opening hours[/]:", RestaurantInfo.openingHours);

        RestaurantInfo.SaveRestaurantInformation();

        AnsiConsole.MarkupLine("[green]Restaurant information updated successfully![/]");

        GoBack.GoBackRestaurantInfo();
    }
}