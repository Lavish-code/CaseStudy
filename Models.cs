using System;
using System.Collections;

namespace VehicleManagementConsole
{
    public class Admin
    {
        private string userId;
        private string password;
        private string name;

        public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
    }

    public class Underwriter
    {
        private int underwriterId;
        private string name;
        private DateTime dateOfBirth;
        private DateTime joiningDate;
        private string password;

        public int UnderwriterId
        {
            get { return underwriterId; }
            set { underwriterId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; }
        }

        public DateTime JoiningDate
        {
            get { return joiningDate; }
            set { joiningDate = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
    }

    public class VehicleInsurance
    {
        private int policyNumber;
        private string vehicleNumber;
        private string vehicleType;
        private string customerName;
        private int engineNumber;
        private int chassisNumber;
        private string phoneNumber;
        private string policyType;
        private decimal premiumAmount;
        private DateTime fromDate;
        private DateTime toDate;
        private int underwriterId;

        public int PolicyNumber
        {
            get { return policyNumber; }
            set { policyNumber = value; }
        }

        public string VehicleNumber
        {
            get { return vehicleNumber; }
            set { vehicleNumber = value; }
        }

        public string VehicleType
        {
            get { return vehicleType; }
            set { vehicleType = value; }
        }

        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }

        public int EngineNumber
        {
            get { return engineNumber; }
            set { engineNumber = value; }
        }

        public int ChassisNumber
        {
            get { return chassisNumber; }
            set { chassisNumber = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public string PolicyType
        {
            get { return policyType; }
            set { policyType = value; }
        }

        public decimal PremiumAmount
        {
            get { return premiumAmount; }
            set { premiumAmount = value; }
        }

        public DateTime FromDate
        {
            get { return fromDate; }
            set { fromDate = value; }
        }

        public DateTime ToDate
        {
            get { return toDate; }
            set { toDate = value; }
        }

        public int UnderwriterId
        {
            get { return underwriterId; }
            set { underwriterId = value; }
        }
    }
}

