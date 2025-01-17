using Spectre.Console;

static class EmployeeMenu
{
    public static void EmployeeMenuStart()
    {
        
        var choices = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Welcome to the employee menu!")
                .PageSize(15)
                .MoreChoicesText("[grey](Move up and down to reveal more choices)[/]")
                .AddChoices(new[] {
                        "Make a reservation", "Change a reservation",
                        "Cancel reservation", "View reservations", 
                        "Edit Food menu", "[red]Log out[/]"        
                }));

        switch (choices)
        {
            case "Make a reservation":
                EmployeeReservation.MakeReservationEmployee();
                break;
            case "Change a reservation":
                EmployeeReservation.ChangeReservationEmployee();
                break;
            case "Cancel reservation":
                EmployeeReservation.CancelReservationEmployee();
                break;
            case "View reservations":
                EmployeeReservation.ViewReservationEmployee();
                EmployeeMenuStart();
                break;
            case "Edit Food menu":
                Console.Clear();
                var foodMenuManager = new FoodMenuManager();
                foodMenuManager.ManageMenu("Employee");
                break;
             case "[red]Log out[/]":
                Console.WriteLine("You successfully logged out.");
                StartingMenu.Menu();
                break;
            default:
                Console.WriteLine("Invalid option selected. Please try again.");
                EmployeeMenuStart();
                break;
        }
    }
}