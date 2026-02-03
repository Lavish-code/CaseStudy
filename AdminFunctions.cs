using System;

namespace VehicleManagementConsole
{
    public static class AdminFunctions
    {
        public static void RegisterUnderwriter(DataStore dataStore)
        {
            Underwriter underwriter = new Underwriter();
            underwriter.UnderwriterId = dataStore.GetNextUnderwriterId();

            Console.WriteLine("Registering new UnderWriter. Generated Id: " + underwriter.UnderwriterId);
            Console.Write("Enter Name: ");
            underwriter.Name = Console.ReadLine() ?? string.Empty;

            underwriter.DateOfBirth = ReadDate("Enter Date of Birth (yyyy-MM-dd): ");
            underwriter.JoiningDate = ReadDate("Enter Joining Date (yyyy-MM-dd): ");

            Console.Write("Enter default password (at least one letter, one digit, one special character): ");
            string? password = Console.ReadLine();
            while (!PasswordValidator.IsValid(password))
            {
                Console.WriteLine("Password does not meet complexity rules. Please try again.");
                Console.Write("Enter default password: ");
                password = Console.ReadLine();
            }

            underwriter.Password = password ?? string.Empty;

            dataStore.Underwriters.Add(underwriter);
            dataStore.Save();

            Console.WriteLine("UnderWriter registered successfully.");
        }

        public static void SearchUnderwriterById(DataStore dataStore)
        {
            Console.Write("Enter UnderWriter Id: ");
            string? input = Console.ReadLine();
            int id;
            bool parsed = int.TryParse(input, out id);
            if (!parsed)
            {
                Console.WriteLine("Invalid UnderWriter Id.");
                return;
            }

            Underwriter? underwriter = FindUnderwriterById(dataStore, id);
            if (underwriter == null)
            {
                HandleInvalidUnderwriterId();
                return;
            }

            PrintUnderwriter(underwriter);
        }

        public static void UpdateUnderwriterPassword(DataStore dataStore)
        {
            Console.Write("Enter UnderWriter Id: ");
            string? input = Console.ReadLine();
            int id;
            bool parsed = int.TryParse(input, out id);
            if (!parsed)
            {
                Console.WriteLine("Invalid UnderWriter Id.");
                return;
            }

            Underwriter? underwriter = FindUnderwriterById(dataStore, id);
            if (underwriter == null)
            {
                HandleInvalidUnderwriterId();
                return;
            }

            Console.Write("Enter new password: ");
            string? password = Console.ReadLine();
            while (!PasswordValidator.IsValid(password))
            {
                Console.WriteLine("Password does not meet complexity rules. Please try again.");
                Console.Write("Enter new password: ");
                password = Console.ReadLine();
            }

            underwriter.Password = password ?? string.Empty;
            dataStore.Save();

            Console.WriteLine("Password updated successfully.");
        }

        public static void DeleteUnderwriterById(DataStore dataStore)
        {
            Console.Write("Enter UnderWriter Id: ");
            string? input = Console.ReadLine();
            int id;
            bool parsed = int.TryParse(input, out id);
            if (!parsed)
            {
                Console.WriteLine("Invalid UnderWriter Id.");
                return;
            }

            Underwriter? underwriter = FindUnderwriterById(dataStore, id);
            if (underwriter == null)
            {
                HandleInvalidUnderwriterId();
                return;
            }

            Console.WriteLine("UnderWriter found:");
            PrintUnderwriter(underwriter);
            Console.WriteLine("Are you sure you want to delete?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");
            Console.Write("Enter your choice: ");
            string? confirmation = Console.ReadLine();
            if (confirmation == "1")
            {
                dataStore.Underwriters.Remove(underwriter);
                dataStore.Save();
                Console.WriteLine("UnderWriter deleted.");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        public static void ViewAllUnderwriters(DataStore dataStore)
        {
            if (dataStore.Underwriters.Count == 0)
            {
                Console.WriteLine("No underwriters found.");
                return;
            }

            foreach (object item in dataStore.Underwriters)
            {
                Underwriter underwriter = item as Underwriter;
                if (underwriter != null)
                {
                    PrintUnderwriter(underwriter);
                    Console.WriteLine();
                }
            }
        }

        public static void ViewVehiclesByUnderwriterId(DataStore dataStore)
        {
            Console.Write("Enter UnderWriter Id: ");
            string? input = Console.ReadLine();
            int id;
            bool parsed = int.TryParse(input, out id);
            if (!parsed)
            {
                Console.WriteLine("Invalid UnderWriter Id.");
                return;
            }

            bool foundAny = false;
            foreach (object item in dataStore.VehicleInsurances)
            {
                VehicleInsurance insurance = item as VehicleInsurance;
                if (insurance != null)
                {
                    if (insurance.UnderwriterId == id)
                    {
                        PrintVehicleInsurance(insurance);
                        Console.WriteLine();
                        foundAny = true;
                    }
                }
            }

            if (!foundAny)
            {
                Console.WriteLine("No Vehicles found for this UnderWriter Id.");
            }
        }

        private static Underwriter? FindUnderwriterById(DataStore dataStore, int id)
        {
            foreach (object item in dataStore.Underwriters)
            {
                Underwriter underwriter = item as Underwriter;
                if (underwriter != null)
                {
                    if (underwriter.UnderwriterId == id)
                    {
                        return underwriter;
                    }
                }
            }

            return null;
        }

        private static void HandleInvalidUnderwriterId()
        {
            Console.WriteLine("Invalid UnderWriter Id");
            Console.WriteLine("1. Re-Enter UnderWriter Id");
            Console.WriteLine("2. Go Back");
            Console.Write("Enter your choice: ");
            string? choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.WriteLine();
                Console.WriteLine("Re-entering UnderWriter Id:");
                Console.WriteLine();
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            DateTime date;
            bool parsed = DateTime.TryParse(input, out date);
            while (!parsed)
            {
                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
                Console.Write(prompt);
                input = Console.ReadLine();
                parsed = DateTime.TryParse(input, out date);
            }

            return date;
        }

        private static void PrintUnderwriter(Underwriter underwriter)
        {
            Console.WriteLine("UnderWriter Id: " + underwriter.UnderwriterId);
            Console.WriteLine("Name: " + underwriter.Name);
            Console.WriteLine("Date Of Birth: " + underwriter.DateOfBirth.ToString("yyyy-MM-dd"));
            Console.WriteLine("Joining Date: " + underwriter.JoiningDate.ToString("yyyy-MM-dd"));
            Console.WriteLine("Password: " + underwriter.Password);
        }

        private static void PrintVehicleInsurance(VehicleInsurance insurance)
        {
            Console.WriteLine("Policy No: " + insurance.PolicyNumber);
            Console.WriteLine("Vehicle No: " + insurance.VehicleNumber);
            Console.WriteLine("Vehicle Type: " + insurance.VehicleType);
            Console.WriteLine("Customer Name: " + insurance.CustomerName);
            Console.WriteLine("Engine No: " + insurance.EngineNumber);
            Console.WriteLine("Chasis No: " + insurance.ChassisNumber);
            Console.WriteLine("Phone No: " + insurance.PhoneNumber);
            Console.WriteLine("Premium Amount: " + insurance.PremiumAmount);
            Console.WriteLine("Type: " + insurance.PolicyType);
            Console.WriteLine("From Date: " + insurance.FromDate.ToString("yyyy-MM-dd"));
            Console.WriteLine("To Date: " + insurance.ToDate.ToString("yyyy-MM-dd"));
        }
    }
}

