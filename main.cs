using System;
using System.Collections.Generic;

namespace StoreProject
{
    public enum StoreType
    {
        Grocery = 1,
        Hardware = 2,
        Clothing = 3,
        Shoes = 4
    }
    public class Store : IDisposable
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public StoreType Type { get; set; }

        private bool disposed = false;

        public Store(string name, string address, StoreType type)
        {
            Name = name;
            Address = address;
            Type = type;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"- Store: \"{Name}\" | Address: {Address} | Type: {Type}");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"[Dispose] Manual resource release (Dispose) for store: \"{Name}\"");
                    Console.ResetColor();
                }

                disposed = true;
            }
        }

        ~Store()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Destructor] Garbage Collector (GC) is removing store: \"{Name}\"");
            Console.ResetColor();

            Dispose(false);
        }
    }

    class Program
    {
        static List<Store> storeList = new List<Store>();

        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("=== STORE MANAGEMENT MENU ===");
                Console.WriteLine("1. Show all stores");
                Console.WriteLine("2. Add a new store");
                Console.WriteLine("3. Clear list (Destructor / GC test)");
                Console.WriteLine("4. Test IDisposable (using block)");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an action: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowStores();
                        break;
                    case "2":
                        AddNewStore();
                        break;
                    case "3":
                        ClearListAndTestDestructor();
                        break;
                    case "4":
                        TestIDisposableUsingBlock();
                        break;
                    case "0":
                        isRunning = false;
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Unknown command. Please try again.");
                        break;
                }

                if (isRunning)
                {
                    WaitForKey();
                }
            }
        }
        static void ShowStores()
        {
            if (storeList.Count == 0)
            {
                Console.WriteLine("The store list is empty.");
                return;
            }

            Console.WriteLine("=== LIST OF STORES ===");
            foreach (var store in storeList)
            {
                store.DisplayInfo();
            }
        }

        static void AddNewStore()
        {
            Console.WriteLine("=== ADDING A STORE ===");

            string name;
            while (true)
            {
                Console.Write("Enter store name: ");
                name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name)) break;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Error: The field cannot be empty. Please try again.");
                Console.ResetColor();
            }

            string address;
            while (true)
            {
                Console.Write("Enter store address: ");
                address = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(address)) break;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Error: The field cannot be empty. Please try again.");
                Console.ResetColor();
            }

            StoreType selectedType;
            while (true)
            {
                Console.WriteLine("\nSelect store type:");
                Console.WriteLine("1. Grocery");
                Console.WriteLine("2. Hardware");
                Console.WriteLine("3. Clothing");
                Console.WriteLine("4. Shoes");
                Console.Write("Enter the number (1-4): ");

                string typeInput = Console.ReadLine();

                if (int.TryParse(typeInput, out int typeNumber) && typeNumber >= 1 && typeNumber <= 4)
                {
                    selectedType = (StoreType)typeNumber;
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: You must enter a valid number between 1 and 4. Please try again.");
                Console.ResetColor();
            }

            storeList.Add(new Store(name, address, selectedType));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nStore added successfully!");
            Console.ResetColor();
        }

        static void ClearListAndTestDestructor()
        {
            if (storeList.Count == 0)
            {
                Console.WriteLine("The store list is already empty.");
                return;
            }

            Console.WriteLine($"[System] Deleting {storeList.Count} objects via Garbage Collector...");

            storeList.Clear();

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("\n[System] The list has been cleared. GC Destructors should have triggered.");
        }

        static void TestIDisposableUsingBlock()
        {
            Console.WriteLine("=== TESTING IDISPOSABLE (USING BLOCK) ===");
            Console.WriteLine("Creating a temporary store inside a 'using' block...");

            using (Store tempStore = new Store("Silpo", "Main Street 10", StoreType.Grocery))
            {
                tempStore.DisplayInfo();
                Console.WriteLine("Doing some work with the store...");
            }

            Console.WriteLine("\nLeft the 'using' block. Dispose() was just called automatically.");
            Console.WriteLine("Notice that the GC destructor (Red text) won't run for this object later!");
        }

        static void WaitForKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
