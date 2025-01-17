using Spectre.Console;

static class GuestMenu
{
    public static void GuestMenuStart()
    {
        AccountsLogic accountsLogic = new AccountsLogic();
        string email = AccountsLogic.CurrentAccount?.EmailAddress;
        var user = accountsLogic.GetByEmail(email);

        var choices = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Welcome to the Guest Menu!")
                .PageSize(10)
                .MoreChoicesText("[grey](Move up and down to reveal more choices)")
                .AddChoices(new[] {
                        "Make a Reservation", "Cancel a Reservation", "View your Reservation",
                        "View Food Menu", "View Restaurant Information", "[red]Log out[/]"           
                }));

        switch (choices)
        {
            case "Make a Reservation":
                Console.Clear();
                UserReservation.MakeReservation();
                break;
            case "Cancel a Reservation":
                Console.Clear();
                UserReservation.CancelReservation();
                break;
            case "View your Reservation":
                Console.Clear();
                UserReservation.ViewReservation();
                GuestMenuStart();
                break;
            case "View Food Menu":
                Console.Clear();
                var foodMenu = new FoodMenu();
                foodMenu.DisplayFoodMenu();
                GoBack.GoBackGuestMenu();
                Console.Clear();
                GuestMenuStart();
                break;
            case "View Restaurant Information":
                Console.Clear();
                RestaurantInformation.PrintRestaurantInformation();
                GoBack.GoBackGuestMenu();
                break;
            case "[red]Log out[/]":
                Console.Clear();
                Console.WriteLine("You sucessfully logged out.");
                StartingMenu.Menu();
                break;
            default: //Not necessary
                Console.Clear();
                Console.WriteLine("Invalid option selected. Please try again.");
                GuestMenuStart();
                break;
        }
    }
}