using System;
using System.Collections.Generic;

namespace GameDev
{
    internal class Program
    {
        // Meal class to store item, price, and quantity
        public class Meal
        {
            public string Name { get; set; }
            public int Price { get; set; }
            public int Quantity { get; set; }

            public int TotalPrice => Price * Quantity;

            public override string ToString()
            {
                return $"{Name} x{Quantity} - ₱{TotalPrice}";
            }
        }

        public static string UserMealChoice { get; private set; }
        public static string AddMoreMeal { get; private set; }
        public static List<Meal> Cart = new List<Meal>();

        static void MenuMethod()
        {
            Console.WriteLine("\n--------------------------------------------------WELCOME TO MCDOLLIBEE-------------------------------------------------\n");
            Console.WriteLine("---------------------------------------------------------MENU-----------------------------------------------------------\n");
            Console.WriteLine("-[SINGLE MEALS(1)]---[COMBO MEALS(2)]---[BREAKFAST MEALS(3)]---[FAMILY MEALS & DEALS(4)]---[DESSERTS(5)]---[DRINKS(6)]-\n");
            Console.Write("Please choose a number of the meal to order: ");
            UserMealChoice = Console.ReadLine();
        }

        static int GetQuantity()
        {
            Console.Write("Enter quantity: ");
            if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
            {
                return qty;
            }
            Console.WriteLine("❌ Invalid quantity. Defaulting to 1.");
            return 1;
        }

        static void ShowSingleMealList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------SINGLE MEALS-------------------");
                Console.WriteLine("1. Chickenjoy - ₱149");
                Console.WriteLine("2. Burger Steak - ₱99");
                Console.WriteLine("3. Jolly Spaghetti - ₱85");
                Console.WriteLine("4. Yumburger - ₱55");
                Console.WriteLine("5. Palabok Fiesta - ₱120");
                Console.WriteLine("--------------------------------------------------\n");
                Console.Write("Please enter the number of the meal you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "Chickenjoy", Price = 149, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Burger Steak", Price = 99, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Jolly Spaghetti", Price = 85, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Yumburger", Price = 55, Quantity = GetQuantity() }); break;
                    case "5": Cart.Add(new Meal { Name = "Palabok Fiesta", Price = 120, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid meal selection."); break;
                }

                Console.Write("Do you want to add another item in SINGLE MEALS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void ShowComboMealList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------COMBO MEALS-------------------");
                Console.WriteLine("1. Chickenjoy + Jolly Spaghetti - ₱199");
                Console.WriteLine("2. Burger Steak + Rice + Drink - ₱135");
                Console.WriteLine("3. Yumburger + Fries + Drink - ₱120");
                Console.WriteLine("4. Palabok Fiesta + Drink - ₱155");
                Console.WriteLine("--------------------------------------------------\n");
                Console.Write("Please enter the number of the combo meal you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "Chickenjoy + Jolly Spaghetti (Combo)", Price = 199, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Burger Steak + Rice + Drink (Combo)", Price = 135, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Yumburger + Fries + Drink (Combo)", Price = 120, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Palabok Fiesta + Drink (Combo)", Price = 155, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid combo selection."); break;
                }

                Console.Write("Do you want to add another item in COMBO MEALS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void ShowBreakfastMealList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------BREAKFAST MEALS-------------------");
                Console.WriteLine("1. Longganisa Meal - ₱110");
                Console.WriteLine("2. Corned Beef Meal - ₱115");
                Console.WriteLine("3. Hotdog Meal - ₱95");
                Console.WriteLine("4. Bacon & Egg Meal - ₱120");
                Console.WriteLine("-----------------------------------------------------\n");
                Console.Write("Please enter the number of the breakfast meal you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "Longganisa Meal", Price = 110, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Corned Beef Meal", Price = 115, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Hotdog Meal", Price = 95, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Bacon & Egg Meal", Price = 120, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid breakfast meal selection."); break;
                }

                Console.Write("Do you want to add another item in BREAKFAST MEALS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void ShowFamilyMealList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------FAMILY MEALS & DEALS-------------------");
                Console.WriteLine("1. 6-pc Chickenjoy Bucket - ₱599");
                Console.WriteLine("2. Family Spaghetti Pan - ₱250");
                Console.WriteLine("3. Burger Steak Family Pack - ₱399");
                Console.WriteLine("4. Palabok Fiesta Family Pan - ₱480");
                Console.WriteLine("----------------------------------------------------------\n");
                Console.Write("Please enter the number of the family meal you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "6-pc Chickenjoy Bucket", Price = 599, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Family Spaghetti Pan", Price = 250, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Burger Steak Family Pack", Price = 399, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Palabok Fiesta Family Pan", Price = 480, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid family meal selection."); break;
                }

                Console.Write("Do you want to add another item in FAMILY MEALS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void ShowDessertList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------DESSERTS-------------------");
                Console.WriteLine("1. Peach Mango Pie - ₱35");
                Console.WriteLine("2. Sundae - ₱29");
                Console.WriteLine("3. Halo-Halo - ₱55");
                Console.WriteLine("4. Brownie - ₱25");
                Console.WriteLine("------------------------------------------------\n");
                Console.Write("Please enter the number of the dessert you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "Peach Mango Pie", Price = 35, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Sundae", Price = 29, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Halo-Halo", Price = 55, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Brownie", Price = 25, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid dessert selection."); break;
                }

                Console.Write("Do you want to add another item in DESSERTS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void ShowDrinkList()
        {
            string choice;
            do
            {
                Console.WriteLine("\n-------------------DRINKS-------------------");
                Console.WriteLine("1. Softdrink (Regular) - ₱35");
                Console.WriteLine("2. Pineapple Juice - ₱40");
                Console.WriteLine("3. Iced Tea - ₱38");
                Console.WriteLine("4. Bottled Water - ₱25");
                Console.WriteLine("---------------------------------------------\n");
                Console.Write("Please enter the number of the drink you want to order: ");
                string selectedMeal = Console.ReadLine();

                switch (selectedMeal)
                {
                    case "1": Cart.Add(new Meal { Name = "Softdrink (Regular)", Price = 35, Quantity = GetQuantity() }); break;
                    case "2": Cart.Add(new Meal { Name = "Pineapple Juice", Price = 40, Quantity = GetQuantity() }); break;
                    case "3": Cart.Add(new Meal { Name = "Iced Tea", Price = 38, Quantity = GetQuantity() }); break;
                    case "4": Cart.Add(new Meal { Name = "Bottled Water", Price = 25, Quantity = GetQuantity() }); break;
                    default: Console.WriteLine("❌ Invalid drink selection."); break;
                }

                Console.Write("Do you want to add another item in DRINKS? Yes[0] No[1]: ");
                choice = Console.ReadLine();

            } while (choice == "0");
        }

        static void MealSwitch()
        {
            switch (UserMealChoice)
            {
                case "1": Console.WriteLine("🍗 You chose Single Meals"); ShowSingleMealList(); break;
                case "2": Console.WriteLine("🍔 You chose Combo Meals"); ShowComboMealList(); break;
                case "3": Console.WriteLine("🍳 You chose Breakfast Meals"); ShowBreakfastMealList(); break;
                case "4": Console.WriteLine("👨‍👩‍👧‍👦 You chose Family Meals & Deals"); ShowFamilyMealList(); break;
                case "5": Console.WriteLine("🍰 You chose Desserts"); ShowDessertList(); break;
                case "6": Console.WriteLine("🥤 You chose Drinks"); ShowDrinkList(); break;
                default: Console.WriteLine("❌ Invalid choice."); break;
            }

            Console.Write("Do you want to order from ANOTHER CATEGORY? Yes[0] No[1]: ");
            AddMoreMeal = Console.ReadLine();

            if (AddMoreMeal == "0")
            {
                MenuMethod();
                MealSwitch();
            }
            else if (AddMoreMeal == "1")
            {
                ShowOrderSummary();
            }
        }

        static void ShowOrderSummary()
        {
            Console.WriteLine("\n-------------------ORDER SUMMARY-------------------");
            if (Cart.Count == 0)
            {
                Console.WriteLine("No items ordered.");
            }
            else
            {
                int total = 0;
                foreach (var meal in Cart)
                {
                    Console.WriteLine(meal);
                    total += meal.TotalPrice;
                }
                Console.WriteLine($"TOTAL: ₱{total}");
            }
            Console.WriteLine("🙏 Thank you for ordering at McDollibee!");
        }

        static void Main(string[] args)
        {
            MenuMethod();
            MealSwitch();
        }
    }
}
