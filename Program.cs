using System;

namespace AuroraStation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("========================================");
            Console.WriteLine("       КОСМИЧЕСКАЯ СТАНЦИЯ АВРОРА");
            Console.WriteLine("========================================");

            Console.WriteLine();
            Console.WriteLine("Система управления станцией запущена.");

            Console.WriteLine();

            LifeSupport.ShowInfo();

            Console.WriteLine();

            Navigation.ShowInfo();

            Console.WriteLine();

            Cargo.ShowInfo();

            Console.WriteLine();

            Communications.ShowInfo();

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          ОБЩИЙ ОТЧЁТ СТАНЦИИ");
            Console.WriteLine("========================================");

            Console.WriteLine(
                $"Жизнеобеспечение: {(LifeSupport.CheckNorm() ? "Исправно" : "Ошибка")}"
            );

            Console.WriteLine(
                $"Навигация: {Navigation.GetDistance():F2} км до базы"
            );

            Console.WriteLine(
                $"Груз: {Cargo.GetContainers()} контейнеров"
            );

            Console.WriteLine(
                $"Связь: {(Communications.CheckConnection() ? "Активна" : "Отсутствует")}"
            );

            Console.WriteLine();
            Console.WriteLine("Все подсистемы проверены.");
            Console.WriteLine("Работа программы завершена.");
        }
    }
}
