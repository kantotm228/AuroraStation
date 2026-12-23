using System;

namespace AuroraStation
{
    public static class LifeSupport
    {
        public static double GetOxygen()
        {
            return 21.0;
        }

        public static double GetTemperature()
        {
            return 22.5;
        }

        public static bool CheckNorm()
        {
            return GetOxygen() >= 19.5 &&
                   GetOxygen() <= 23.5 &&
                   GetTemperature() >= 18 &&
                   GetTemperature() <= 26;
        }

        public static void ShowInfo()
        {
            Console.WriteLine("=== ЖИЗНЕОБЕСПЕЧЕНИЕ ===");
            Console.WriteLine($"Кислород: {GetOxygen()}%");
            Console.WriteLine($"Температура: {GetTemperature()}°C");

            Console.WriteLine(
                $"Состояние: {(CheckNorm() ? "Норма" : "Отклонение")}"
            );
        }
    }
}
