using System;

namespace AuroraStation
{
    public static class Cargo
    {
        public static int GetContainers()
        {
            return 12;
        }

        public static double GetTotalWeight()
        {
            return 850.5;
        }

        public static void ShowInfo()
        {
            Console.WriteLine("=== ГРУЗОВОЙ ОТСЕК ===");

            Console.WriteLine(
                $"Количество контейнеров: {GetContainers()}"
            );

            Console.WriteLine(
                $"Общий вес груза: {GetTotalWeight()} кг"
            );
        }
    }
}
