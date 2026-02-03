using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace VehicleManagementConsole
{
    public class DataStore
    {
        private const string DataFileName = "data.json";

        public ArrayList Admins { get; private set; }
        public ArrayList Underwriters { get; private set; }
        public ArrayList VehicleInsurances { get; private set; }

        public DataStore()
        {
            Admins = new ArrayList();
            Underwriters = new ArrayList();
            VehicleInsurances = new ArrayList();
        }

        public void Load()
        {
            if (File.Exists(DataFileName))
            {
                string json = File.ReadAllText(DataFileName);
                DataTransferObject? dto = JsonSerializer.Deserialize<DataTransferObject>(json);
                if (dto != null)
                {
                    if (dto.Admins != null)
                    {
                        foreach (Admin admin in dto.Admins)
                        {
                            Admins.Add(admin);
                        }
                    }

                    if (dto.Underwriters != null)
                    {
                        foreach (Underwriter underwriter in dto.Underwriters)
                        {
                            Underwriters.Add(underwriter);
                        }
                    }

                    if (dto.VehicleInsurances != null)
                    {
                        foreach (VehicleInsurance insurance in dto.VehicleInsurances)
                        {
                            VehicleInsurances.Add(insurance);
                        }
                    }
                }
            }

            EnsureDefaults();
        }

        public void Save()
        {
            DataTransferObject dto = new DataTransferObject();

            dto.Admins = new List<Admin>();
            foreach (object item in Admins)
            {
                Admin admin = item as Admin;
                if (admin != null)
                {
                    dto.Admins.Add(admin);
                }
            }

            dto.Underwriters = new List<Underwriter>();
            foreach (object item in Underwriters)
            {
                Underwriter underwriter = item as Underwriter;
                if (underwriter != null)
                {
                    dto.Underwriters.Add(underwriter);
                }
            }

            dto.VehicleInsurances = new List<VehicleInsurance>();
            foreach (object item in VehicleInsurances)
            {
                VehicleInsurance insurance = item as VehicleInsurance;
                if (insurance != null)
                {
                    dto.VehicleInsurances.Add(insurance);
                }
            }

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string json = JsonSerializer.Serialize(dto, options);
            File.WriteAllText(DataFileName, json);
        }

        private void EnsureDefaults()
        {
            if (Admins.Count == 0)
            {
                Admin defaultAdmin = new Admin();
                defaultAdmin.UserId = "admin";
                defaultAdmin.Password = "Admin@123";
                defaultAdmin.Name = "Default Admin";
                Admins.Add(defaultAdmin);
            }

            if (Underwriters.Count < 2)
            {
                if (Underwriters.Count == 0)
                {
                    Underwriter first = new Underwriter();
                    first.UnderwriterId = 1;
                    first.Name = "John Underwriter";
                    first.DateOfBirth = new DateTime(1990, 1, 1);
                    first.JoiningDate = DateTime.Today.AddYears(-3);
                    first.Password = "John@123";
                    Underwriters.Add(first);
                }

                if (Underwriters.Count == 1)
                {
                    Underwriter second = new Underwriter();
                    second.UnderwriterId = 2;
                    second.Name = "Jane Underwriter";
                    second.DateOfBirth = new DateTime(1992, 5, 10);
                    second.JoiningDate = DateTime.Today.AddYears(-2);
                    second.Password = "Jane@123";
                    Underwriters.Add(second);
                }

                if (Underwriters.Count == 2)
                {
                    Underwriter third = new Underwriter();
                    third.UnderwriterId = 3;
                    third.Name = "Sam Underwriter";
                    third.DateOfBirth = new DateTime(1995, 3, 20);
                    third.JoiningDate = DateTime.Today.AddYears(-1);
                    third.Password = "Sam@123";
                    Underwriters.Add(third);
                }

                Save();
            }
        }

        public int GetNextUnderwriterId()
        {
            int max = 0;
            foreach (object item in Underwriters)
            {
                Underwriter underwriter = item as Underwriter;
                if (underwriter != null)
                {
                    if (underwriter.UnderwriterId > max)
                    {
                        max = underwriter.UnderwriterId;
                    }
                }
            }

            return max + 1;
        }

        public int GetNextPolicyNumber()
        {
            int max = 0;
            foreach (object item in VehicleInsurances)
            {
                VehicleInsurance insurance = item as VehicleInsurance;
                if (insurance != null)
                {
                    if (insurance.PolicyNumber > max)
                    {
                        max = insurance.PolicyNumber;
                    }
                }
            }

            return max + 1;
        }

        private class DataTransferObject
        {
            public List<Admin>? Admins { get; set; }
            public List<Underwriter>? Underwriters { get; set; }
            public List<VehicleInsurance>? VehicleInsurances { get; set; }
        }
    }
}

