using System;


namespace ipChecker
{
    internal class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Введите строку: ");
                string input = Console.ReadLine();

                if (IsValidIP(input))
                    Console.WriteLine("Корректный IP-адрес");
                else
                    Console.WriteLine("Некорректный IP-адрес");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        static bool IsValidIP(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return false;

            string[] parts = ip.Split('.');

            if (parts.Length != 4)
                return false;

            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int num))
                    return false;

                if (num < 0 || num > 255)
                    return false;

                // запрещаем ведущие нули (например 01)
                if (part.Length > 1 && part.StartsWith("0"))
                    return false;
            }

            return true;
        }
    }
}