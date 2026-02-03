using System;

namespace VehicleManagementConsole
{
    public class Program
    {
        private static DataStore dataStore = new DataStore();

        public static void Main(string[] args)
        {
            dataStore.Load();
            RunMainMenu();
            dataStore.Save();
        }

        private static void RunMainMenu()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("==== Star Protect Vehicle System ====");
                Console.WriteLine("1. Admin Login");
                Console.WriteLine("2. UnderWriter Login");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                string? input = Console.ReadLine();

                Console.WriteLine();

                if (input == "1")
                {
                    AdminLogin();
                }
                else if (input == "2")
                {
                    UnderwriterLogin();
                }
                else if (input == "0")
                {
                    exit = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }

                Console.WriteLine();
            }
        }

        private static void AdminLogin()
        {
            Console.Write("Enter Admin User Id: ");
            string? userId = Console.ReadLine();
            Console.Write("Enter Password: ");
            string? password = Console.ReadLine();

            Admin? admin = FindAdmin(userId, password);

            if (admin == null)
            {
                Console.WriteLine("Invalid admin credentials.");
                return;
            }

            Console.WriteLine("Welcome, " + admin.Name);
            RunAdminMenu();
        }

        private static Admin? FindAdmin(string? userId, string? password)
        {
            foreach (object item in dataStore.Admins)
            {
                Admin admin = item as Admin;
                if (admin != null)
                {
                    if (admin.UserId == userId && admin.Password == password)
                    {
                        return admin;
                    }
                }
            }

            return null;
        }

        private static void RunAdminMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("==== Admin Menu ====");
                Console.WriteLine("1. Register UnderWriter");
                Console.WriteLine("2. Search UnderWriter by Id");
                Console.WriteLine("3. Update UnderWriter Password");
                Console.WriteLine("4. Delete UnderWriter by Id");
                Console.WriteLine("5. View All UnderWriter");
                Console.WriteLine("6. View All Vehicle for UnderWriter Id");
                Console.WriteLine("0. Logout");
                Console.Write("Enter your choice: ");
                string? input = Console.ReadLine();

                Console.WriteLine();

                if (input == "1")
                {
                    AdminFunctions.RegisterUnderwriter(dataStore);
                }
                else if (input == "2")
                {
                    AdminFunctions.SearchUnderwriterById(dataStore);
                }
                else if (input == "3")
                {
                    AdminFunctions.UpdateUnderwriterPassword(dataStore);
                }
                else if (input == "4")
                {
                    AdminFunctions.DeleteUnderwriterById(dataStore);
                }
                else if (input == "5")
                {
                    AdminFunctions.ViewAllUnderwriters(dataStore);
                }
                else if (input == "6")
                {
                    AdminFunctions.ViewVehiclesByUnderwriterId(dataStore);
                }
                else if (input == "0")
                {
                    back = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }

                Console.WriteLine();
            }
        }

        private static void UnderwriterLogin()
        {
            Console.Write("Enter UnderWriter Id: ");
            string? idInput = Console.ReadLine();
            Console.Write("Enter Password: ");
            string? password = Console.ReadLine();

            int id;
            bool parsed = int.TryParse(idInput, out id);
            if (!parsed)
            {
                Console.WriteLine("Invalid UnderWriter Id.");
                return;
            }

            Underwriter? underwriter = FindUnderwriter(id, password);
            if (underwriter == null)
            {
                Console.WriteLine("Invalid UnderWriter credentials.");
                return;
            }

            Console.WriteLine("Welcome, " + underwriter.Name);
            UnderwriterFunctions.RunUnderwriterMenu(dataStore, underwriter);
        }

        private static Underwriter? FindUnderwriter(int id, string? password)
        {
            foreach (object item in dataStore.Underwriters)
            {
                Underwriter underwriter = item as Underwriter;
                if (underwriter != null)
                {
                    if (underwriter.UnderwriterId == id && underwriter.Password == password)
                    {
                        return underwriter;
                    }
                }
            }

            return null;
        }
    }
}

