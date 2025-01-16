using System;
using System.Globalization;
using System.Text.RegularExpressions;

public class SignUpChecker
{
    public string PasswordRules(Func<string> getPassword)
    {
        string password;
        while (true)
        {
            password = getPassword();

            if (password.Length < 8)
            {
                CreateAccount.Password8Chars();
                continue;
            }
            else if (!Regex.IsMatch(password, "[A-Z]"))
            {
                CreateAccount.PasswordUppercase();
                continue;
            }
            else if (!Regex.IsMatch(password, "[0-9]"))
            {
                CreateAccount.PasswordDigit();
                continue;
            }
            else if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
            {
                CreateAccount.PasswordSpecial();
                continue;
            }
            else
            {
                return password;
            }

        }
    }

    public string ValidateEmail(Func<string> getEmail)
    {
        string email;
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        while (true)
        {
            email = getEmail();

            if (!Regex.IsMatch(email, emailPattern))
            {
                CreateAccount.EmailInvalid();
                continue;
            }
            else
            {
                return email;
            }
        }
    }

    public string PhoneNumberRules(Func<string> getPhoneNumber)
    {
        string phoneNumber;
        string phonePattern = @"^\+?\d{10,15}$";

        while (true)
        {
            phoneNumber = getPhoneNumber();

            if (!Regex.IsMatch(phoneNumber, phonePattern))
            {
                CreateAccount.PhoneNumberInvalid();
                continue;
            }
            else
            {
                return phoneNumber;
            }
        }
    }

    public string EditPhoneNumber(Func<string> getPhoneNumber)
    {
        string phoneNumber;
        string phonePattern = @"^\+?\d{10,15}$";

        while (true)
        {
            phoneNumber = getPhoneNumber();
            if (!Regex.IsMatch(phoneNumber, phonePattern) && phoneNumber != String.Empty)
            {
                CreateAccount.PhoneNumberInvalid();
                continue;
            }
            else
            {
                return phoneNumber;
            }
        }
    }

    public string ValidateDate(Func<string> getDate)
    {
        string date;
        string datePattern = @"^\d{2}-\d{2}-\d{4}$";

        while (true)
        {
            date = getDate();

            if (date == string.Empty)
            {
                return date;
            }

            if (!Regex.IsMatch(date, datePattern))
            {
                CreateAccount.DateFormat();
                continue;
            }

            if (!DateTime.TryParseExact(date, "dd-MM-yyyy", null, DateTimeStyles.None, out DateTime parsedDate))
            {
                CreateAccount.DateInvalid();
                continue;
            }

            if (parsedDate.Year < 1900)
            {
                CreateAccount.DateAfter();
                continue;
            }

            if (parsedDate.Year > 2020)
            {
                CreateAccount.DateEarlier();
                continue;
            }

            return date;
        }
    }
    public string ValidateName(Func<string> getName)
    {
        string name;
        string namePattern = @"^[A-Za-z\s]{2,}$";

        while (true)
        {
            name = getName();

            if (name == string.Empty)
            {
                return name;
            }

            if (!Regex.IsMatch(name, namePattern))
            {
                CreateAccount.NameInvalid();
                continue;
            }

            return name;
        }
    }

    public string ValidateAddress(Func<string> getAddress)
    {
        string address;
        string addressPattern = @"^(?=.*[A-Za-z])(?=.*\d).{5,}$";

        while (true)
        {
            address = getAddress();

            if (address == string.Empty) {
                return address;
            }

            if (!Regex.IsMatch(address, addressPattern))
            {
                CreateAccount.AdressInvalid();
                continue;
            }

            return address;
        }
    }
}