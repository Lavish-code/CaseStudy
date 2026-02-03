using System;

namespace VehicleManagementConsole
{
    public static class UnderwriterFunctions
    {
        public static void RunUnderwriterMenu(DataStore dataStore, Underwriter underwriter)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("==== UnderWriter Menu ====");
                Console.WriteLine("1. Create a new Vehicle Insurance");
                Console.WriteLine("2. Renewal of a Policy");
                Console.WriteLine("3. Change Policy Type");
                Console.WriteLine("4. View Policy");
                Console.WriteLine("0. Logout");
                Console.Write("Enter your choice: ");
                string? input = Console.ReadLine();

                Console.WriteLine();

                if (input == "1")
                {
                    CreateNewVehicleInsurance(dataStore, underwriter);
                }
                else if (input == "2")
                {
                    RenewPolicy(dataStore, underwriter);
                }
                else if (input == "3")
                {
                    ChangePolicyType(dataStore);
                }
                else if (input == "4")
                {
                    ViewPolicies(dataStore);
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

        private static void CreateNewVehicleInsurance(DataStore dataStore, Underwriter underwriter)
        {
            VehicleInsurance insurance = new VehicleInsurance();
            insurance.PolicyNumber = dataStore.GetNextPolicyNumber();
            Console.WriteLine("Creating Vehicle Insurance. Generated Policy No: " + insurance.PolicyNumber);

            Console.Write("Enter Vehicle No: ");
            insurance.VehicleNumber = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter Vehicle Type (2-wheeler/4-wheeler): ");
            insurance.VehicleType = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter Customer Name: ");
            insurance.CustomerName = Console.ReadLine() ?? string.Empty;

            insurance.EngineNumber = ReadInt("Enter Engine No: ");
            insurance.ChassisNumber = ReadInt("Enter Chasis No: ");

            Console.Write("Enter Phone No (10 digits): ");
            string? phone = Console.ReadLine();
            while (!IsValidPhone(phone))
            {
                Console.WriteLine("Invalid phone number. It must be 10 digits.");
                Console.Write("Enter Phone No (10 digits): ");
                phone = Console.ReadLine();
            }
            insurance.PhoneNumber = phone ?? string.Empty;

            Console.Write("Enter Policy Type (Full Insurance/ThirdParty): ");
            string? type = Console.ReadLine();
            if (type == null)
            {
                type = string.Empty;
            }
            insurance.PolicyType = type;

            insurance.PremiumAmount = CalculatePremium(insurance.PolicyType);

            insurance.FromDate = ReadDate("Enter From Date (yyyy-MM-dd): ");
            insurance.ToDate = insurance.FromDate.AddDays(365);
            insurance.UnderwriterId = underwriter.UnderwriterId;

            dataStore.VehicleInsurances.Add(insurance);
            dataStore.Save();

            Console.WriteLine("Vehicle Insurance created successfully.");
        }

        private static void RenewPolicy(DataStore dataStore, Underwriter underwriter)
        {
            Console.Write("Enter Policy Id to renew: ");
            string? input = Console.ReadLine();
            int policyId;
            bool parsed = int.TryParse(input, out policyId);
            if (!parsed)
            {
                Console.WriteLine("Invalid Policy Id.");
                return;
            }

            VehicleInsurance? existing = FindPolicyById(dataStore, policyId);
            if (existing == null)
            {
                Console.WriteLine("Policy not found.");
                return;
            }

            Console.WriteLine("Existing Policy Details:");
            PrintVehicleInsurance(existing);

            Console.Write("Enter 'R' to confirm renewal: ");
            string? confirm = Console.ReadLine();
            if (confirm == null || confirm.ToUpper() != "R")
            {
                Console.WriteLine("Renewal cancelled.");
                return;
            }

            Console.Write("Enter updated premium amount: ");
            decimal newPremium;
            string? premiumInput = Console.ReadLine();
            bool premiumParsed = decimal.TryParse(premiumInput, out newPremium);
            while (!premiumParsed)
            {
                Console.WriteLine("Invalid amount. Please enter numeric value.");
                Console.Write("Enter updated premium amount: ");
                premiumInput = Console.ReadLine();
                premiumParsed = decimal.TryParse(premiumInput, out newPremium);
            }

            VehicleInsurance renewed = new VehicleInsurance();
            renewed.PolicyNumber = dataStore.GetNextPolicyNumber();
            renewed.VehicleNumber = existing.VehicleNumber;
            renewed.VehicleType = existing.VehicleType;
            renewed.CustomerName = existing.CustomerName;
            renewed.EngineNumber = existing.EngineNumber;
            renewed.ChassisNumber = existing.ChassisNumber;
            renewed.PhoneNumber = existing.PhoneNumber;
            renewed.PolicyType = existing.PolicyType;

            DateTime currentDate = DateTime.Today;
            if (currentDate > existing.ToDate)
            {
                renewed.FromDate = currentDate;
                renewed.ToDate = renewed.FromDate.AddDays(365);
            }
            else
            {
                renewed.FromDate = existing.ToDate.AddDays(1);
                renewed.ToDate = renewed.FromDate.AddDays(365);
            }

            renewed.PremiumAmount = newPremium;
            renewed.UnderwriterId = underwriter.UnderwriterId;

            dataStore.VehicleInsurances.Add(renewed);
            dataStore.Save();

            Console.WriteLine("Policy renewed successfully. New Policy No: " + renewed.PolicyNumber);
        }

        private static void ChangePolicyType(DataStore dataStore)
        {
            Console.Write("Enter Policy Id to change type: ");
            string? input = Console.ReadLine();
            int policyId;
            bool parsed = int.TryParse(input, out policyId);
            if (!parsed)
            {
                Console.WriteLine("Invalid Policy Id.");
                return;
            }

            VehicleInsurance? policy = FindPolicyById(dataStore, policyId);
            if (policy == null)
            {
                Console.WriteLine("Policy not found.");
                return;
            }

            if (policy.PolicyType.Equals("ThirdParty", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("There is no provision to update the policy type from Third party to full Insurance.");
                return;
            }

            if (policy.PolicyType.Equals("Full Insurance", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Press U to update the insurance type from full insurance to third party.");
                string? choice = Console.ReadLine();
                if (choice != null && choice.ToUpper() == "U")
                {
                    policy.PolicyType = "ThirdParty";
                    policy.PremiumAmount = CalculatePremium(policy.PolicyType);
                    dataStore.Save();
                    Console.WriteLine("Policy type updated to ThirdParty.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }

        private static void ViewPolicies(DataStore dataStore)
        {
            Console.WriteLine("1. View all Insurance");
            Console.WriteLine("2. View Insurance by Vehicle Id");
            Console.WriteLine("3. View Insurance by Policy Id");
            Console.Write("Enter your choice: ");
            string? choice = Console.ReadLine();

            Console.WriteLine();

            if (choice == "1")
            {
                if (dataStore.VehicleInsurances.Count == 0)
                {
                    Console.WriteLine("No policies found.");
                    return;
                }

                foreach (object item in dataStore.VehicleInsurances)
                {
                    VehicleInsurance insurance = item as VehicleInsurance;
                    if (insurance != null)
                    {
                        PrintVehicleInsurance(insurance);
                        Console.WriteLine();
                    }
                }
            }
            else if (choice == "2")
            {
                Console.Write("Enter Vehicle Id: ");
                string? vehicleId = Console.ReadLine();
                bool foundAny = false;
                foreach (object item in dataStore.VehicleInsurances)
                {
                    VehicleInsurance insurance = item as VehicleInsurance;
                    if (insurance != null && insurance.VehicleNumber == vehicleId)
                    {
                        PrintVehicleInsurance(insurance);
                        Console.WriteLine();
                        foundAny = true;
                    }
                }

                if (!foundAny)
                {
                    Console.WriteLine("No policies found for this Vehicle Id.");
                }
            }
            else if (choice == "3")
            {
                Console.Write("Enter Policy Id: ");
                string? input = Console.ReadLine();
                int policyId;
                bool parsed = int.TryParse(input, out policyId);
                if (!parsed)
                {
                    Console.WriteLine("Invalid Policy Id.");
                    return;
                }

                VehicleInsurance? policy = FindPolicyById(dataStore, policyId);
                if (policy == null)
                {
                    Console.WriteLine("Policy not found.");
                    return;
                }

                PrintVehicleInsurance(policy);
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        private static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            int value;
            bool parsed = int.TryParse(input, out value);
            while (!parsed)
            {
                Console.WriteLine("Invalid number. Please enter an integer.");
                Console.Write(prompt);
                input = Console.ReadLine();
                parsed = int.TryParse(input, out value);
            }

            return value;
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

        private static bool IsValidPhone(string? phone)
        {
            if (phone == null)
            {
                return false;
            }

            if (phone.Length != 10)
            {
                return false;
            }

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static decimal CalculatePremium(string policyType)
        {
            if (policyType.Equals("Full Insurance", StringComparison.OrdinalIgnoreCase))
            {
                return 5000m;
            }

            if (policyType.Equals("ThirdParty", StringComparison.OrdinalIgnoreCase))
            {
                return 3000m;
            }

            return 4000m;
        }

        private static VehicleInsurance? FindPolicyById(DataStore dataStore, int policyId)
        {
            foreach (object item in dataStore.VehicleInsurances)
            {
                VehicleInsurance insurance = item as VehicleInsurance;
                if (insurance != null)
                {
                    if (insurance.PolicyNumber == policyId)
                    {
                        return insurance;
                    }
                }
            }

            return null;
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
            Console.WriteLine("UnderWriter Id: " + insurance.UnderwriterId);
        }
    }
}

