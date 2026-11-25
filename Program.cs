/*
*Назначения задачи
*Выходные данные-сумма и срок вклада
*Результаты
*/

using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

namespace ConsoleBank
{
     internal class Program
    {   ///<summary>
        ///Точка кода-выхода без программы
        ///</summary>
        static void Main(string[] args)
        {

            //Объявление величин

            double summa = 0;
            int Percent;
            string temp;
            bool IsNotError;

            //Ввод данных
            do
            {
                Console.Write("Введите свою начальную сумму вклада:");
                temp = Console.ReadLine();
                try
                {
                    summa = Convert.ToDouble(temp);
                    IsNotError = true;

                }


                catch
                {
                    Console.WriteLine("Вы ввели неправильно.Повторите ввод");
                    //temp = Console.ReadLine();
                    IsNotError = false;
                }
            }
            while (IsNotError == false);
            do
            {
                Console.WriteLine("Введите свою начальную срок вклада:");
                temp = Console.ReadLine();
                try
                {
                    Percent = Convert.ToInt32(temp);
                    IsNotError = true;

                }


                catch
                {
                    Console.WriteLine("Вы ввели неправильно.Повторите ввод");
                    //temp = Console.ReadLine();
                    IsNotError = false;
                }
            }
            while (IsNotError == false);

            Console.WriteLine("Ваши данные приняты");

            // Получение банковского % через ДСЧ
            Random Rand = new Random();
            double persent = 5.25 + Rand.NextDouble() * 11.61;
            Console.WriteLine($"Вам назначен банковский процент = " + persent.ToString());


            //Банковские расчёты
            profitInDay


            //Вывод результатов



            Console.ReadKey(); //Остановить консоль
        }
    }
}

