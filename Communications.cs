using System;

namespace AuroraStation
{
    public static class Communications
    {
        public static string FormatSignal()
        {
            return "Сигнал станции Аврора";
        }

        public static bool CheckConnection()
        {
            return true;
        }

        public static void ShowInfo()
        {
            Console.WriteLine("=== СИСТЕМА СВЯЗИ ===");

            Console.WriteLine(
                $"Сообщение: {FormatSignal()}"
            );

            Console.WriteLine(
                $"Состояние связи: {(CheckConnection() ? "Стабильная" : "Нестабильная")}"
            );
        }
    }
}
