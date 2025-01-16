using Spectre.Console;
using System.Text.Json;
using System.IO;
public class RestaurantInfo {
    public static string dataFilePath = "restaurant_info.json";

    public static string restaurantName;
    public static string address;
    public static string phoneNumber;
    public static string cuisineType;
    public static string cancellationPolicy;
    public static string paymentMethods;
    public static List<string> houseRules;
    public static string openingHours;
    public static void LoadRestaurantInformation()
        {
            if (File.Exists(dataFilePath))
            {
                var jsonData = File.ReadAllText(dataFilePath);
                var data = JsonSerializer.Deserialize<RestaurantData>(jsonData);

                restaurantName = data.RestaurantName;
                address = data.Address;
                phoneNumber = data.PhoneNumber;
                cuisineType = data.CuisineType;
                cancellationPolicy = data.CancellationPolicy;
                paymentMethods = data.PaymentMethods;
                houseRules = data.HouseRules;
                openingHours = data.OpeningHours;
            }
            else
            {
                // Default values
                restaurantName = "Blind Ate";
                address = "Wijnhaven 61 3011WJ Rotterdam";
                phoneNumber = "+31 10 223 4598";
                cuisineType = "Blind experience or A la Carte";
                cancellationPolicy = "You can always cancel your reservation in the application or cancel by calling.";
                paymentMethods = "IDeal or Credit Card";
                houseRules = new List<string>
                {
                    "No takeaway.",
                    "Pets are allowed, but need to behave.",
                    "We do not serve alcohol under the age of 18.",
                    "No smoking in the restaurant.",
                    "Kindly keep your personal belongings with you; we are not responsible for lost items."
                };
                openingHours = "10:00 - 00:00";

                SaveRestaurantInformation();
            }
        }

        public static void SaveRestaurantInformation()
        {
            var data = new RestaurantData
            {
                RestaurantName = restaurantName,
                Address = address,
                PhoneNumber = phoneNumber,
                CuisineType = cuisineType,
                CancellationPolicy = cancellationPolicy,
                PaymentMethods = paymentMethods,
                HouseRules = houseRules,
                OpeningHours = openingHours
            };

            var jsonData = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataFilePath, jsonData);
        }
}