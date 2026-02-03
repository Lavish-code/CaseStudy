using System;

namespace VehicleManagementConsole
{
    public static class PasswordValidator
    {
        public static bool IsValid(string? password)
        {
            if (password == null)
            {
                return false;
            }

            if (password.Length < 6)
            {
                return false;
            }

            bool hasLetter = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                else
                {
                    hasSpecial = true;
                }
            }

            if (!hasLetter)
            {
                return false;
            }

            if (!hasDigit)
            {
                return false;
            }

            if (!hasSpecial)
            {
                return false;
            }

            return true;
        }
    }
}

