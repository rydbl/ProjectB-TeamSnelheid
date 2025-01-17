using Spectre.Console;
public class DeleteUser
{
    public static void AdminDeleteAccount(string email)
    {
        AccountsLogic accountsLogic = new AccountsLogic();
        var userToDelete = accountsLogic.GetByEmail(email);
        if (userToDelete != null)
        {
            Console.WriteLine($"Are you sure you want to delete your account? This action cannot be undone. (yes/no)");
            Console.WriteLine($"Name: {userToDelete.Name}");
            Console.WriteLine($"Email: {userToDelete.EmailAddress}");
    
            var confirmation = Console.ReadLine()?.Trim().ToLower();
            if (confirmation == "yes")
            {
                accountsLogic._accounts.Remove(userToDelete);
                AccountsAccess.WriteAll(accountsLogic._accounts);
                AnsiConsole.MarkupLine($"Account with email {email} has been [green]successfully[/] deleted.");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Operation canceled.[/] No account was deleted.");
            }
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]No account found[/] with email {email}.");
        }
    }

    public static void UserDeleteAccount()
    {
        AccountsLogic accountsLogic = new AccountsLogic();

        if (AccountsLogic.CurrentAccount == null)
        {
            Console.WriteLine("No user is currently logged in.");
            return;
        }

        Console.WriteLine($"Are you sure you want to delete your account? This action cannot be undone. (yes/no)");
        Console.WriteLine($"Name: {AccountsLogic.CurrentAccount.Name}");
        Console.WriteLine($"Email: {AccountsLogic.CurrentAccount.EmailAddress}");

        var confirmation = Console.ReadLine()?.Trim().ToLower();
        if (confirmation == "yes")
        {
            var email = AccountsLogic.CurrentAccount.EmailAddress;
            var userToDelete = accountsLogic.GetByEmail(email);

            if (userToDelete != null)
            {
                accountsLogic._accounts.Remove(userToDelete);
                AccountsAccess.WriteAll(accountsLogic._accounts);
                AccountsLogic.CurrentAccount = null; // Log the user out
                Console.WriteLine("Your account has been successfully deleted.");
                Console.ReadLine();
                StartingMenu.Menu();
            }
            else
            {
                Console.WriteLine("An error occurred while trying to delete your account.");
            }
        }
        else
        {
            Console.WriteLine("Operation canceled. Your account was not deleted.");
        }
    }
}