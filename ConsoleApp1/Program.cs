using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

class Program
{
    static void Main()
    {
        var occupiedIPs = new List<string> { "1.2.3.5", "1.2.3.4", "1.2.3.9" };

        Console.WriteLine("Занятые IP:");
        foreach (var ip in occupiedIPs.OrderBy(x => x))
            Console.WriteLine($"  {ip}");

        string result = FindSmallestFreeIP(occupiedIPs);
        Console.WriteLine($"Наименьший свободный IP: {result}");
    }

    static string FindSmallestFreeIP(List<string> occupiedIPs)
    {
        // Преобразуем в числа и сортируем
        var occupiedNumbers = occupiedIPs
            .Select(ip => IPAddress.Parse(ip))
            .Select(ip =>
            {
                var bytes = ip.GetAddressBytes();
                return (uint)(bytes[0] << 24) | (uint)(bytes[1] << 16) | (uint)(bytes[2] << 8) | bytes[3];
            })
            .OrderBy(x => x)
            .ToList();

        // Определяем подсеть из первого IP
        uint network = occupiedNumbers.First() & 0xFFFFFF00;

        // Ищем первую "дырку" в последовательности занятых IP
        for (uint i = 1; i <= 254; i++)
        {
            uint candidate = network + i;

            // Если этот адрес свободен И он больше минимального занятого
            if (!occupiedNumbers.Contains(candidate) && candidate > occupiedNumbers.First())
            {
                return UintToIP(candidate);
            }
        }

        // Если дырок нет, берем следующий после максимального
        return UintToIP(occupiedNumbers.Last() + 1);
    }

    static string UintToIP(uint ip)
    {
        return $"{(ip >> 24) & 0xFF}.{(ip >> 16) & 0xFF}.{(ip >> 8) & 0xFF}.{ip & 0xFF}";
    }
}