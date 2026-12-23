using System;

namespace AuroraStation
{
    public static class Navigation
    {
        public static double GetDistance()
        {
            double x = 120;
            double y = 160;
            double z = 90;

            return Math.Sqrt(
                x * x +
                y * y +
                z * z
            );
        }

        public static string GetCoordinates()
        {
            return "X: 120, Y: 160, Z: 90";
        }

        public static void ShowInfo()
        {
            Console.WriteLine("=== НАВИГАЦИЯ ===");

            Console.WriteLine(
                $"Координаты станции: {GetCoordinates()}"
            );

            Console.WriteLine(
                $"Расстояние до базы: {GetDistance():F2} км"
            );
        }
    }
}
