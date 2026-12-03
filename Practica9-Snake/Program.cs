using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практика_9__змейка_
{
    internal class Program
    {
        static Random random = new Random();
        static int n = 20;
        static Cords food = new Cords();
        static bool cont = true;
        static int option = 1;

        static void Menu()
        {
            Console.Clear();
            Console.SetWindowSize(35, 15);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tДОБРО ПОЖАЛОВАТЬ!");
            if (option == 1)
            {
                Console.WriteLine("\n\n\t>ИГРАТЬ");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\n\n\tВЫХОД");
            }
            else if (option == 2)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\n\n\tИГРАТЬ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\n\n\t>ВЫХОД");
            }

            Console.CursorVisible = false;
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.W && option > 1)
            {
                option--;
                Menu();
            }
            else if (key == ConsoleKey.S && option < 2)
            {
                option++;
                Menu();
            }
            else if (key == ConsoleKey.Enter && option == 2)
                cont = false;
            else if (key == ConsoleKey.Enter && option == 1) 
            {
                Console.Clear();
                return; 
            }
            else
                Menu();
        }
        static void Main()
        {
            Menu();
            Console.SetWindowSize(44, 23);

            var button = ConsoleKey.Z;
            Snaik.Field_size = n;
            Cords.n = n;
            food.X = random.Next(2, 2 * n);
            food.Y = random.Next(random.Next(3, n - 2));

            Field();
            Snaik.Body.Add(new Cords 
            { 
                X = random.Next(3, 2 * n), 
                Y = random.Next(random.Next(3, n))
            });
            Console.SetCursorPosition(Snaik.Body[0].X, Snaik.Body[0].Y);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\b█");
            Console.ForegroundColor = ConsoleColor.White;

            while (cont)
            {
                Console.CursorVisible = false;

                Console.SetCursorPosition(0, n + 1);
                Console.WriteLine($"Ваш текущий счёт: {Snaik.Length}");
                button = Console.ReadKey(true).Key;
                if (button == ConsoleKey.W && Snaik.Direction != "вниз")
                    Snaik.Direction = "вверх";
                else if (button == ConsoleKey.D && Snaik.Direction != "влево")
                    Snaik.Direction = "вправо";
                else if (button == ConsoleKey.S && Snaik.Direction != "вверх")
                    Snaik.Direction = "вниз";
                else if (button == ConsoleKey.A && Snaik.Direction != "вправо")
                    Snaik.Direction = "влево";

                Movemant();
            }
            Console.Clear();
        }

        static void Field()
        {
            for (int Y = 0; Y <= n; Y++)
            {
                if (Y == 0 || Y == n)
                {
                    Console.Write(" ");
                    for (int X = 0; X <= 2*n; X++)
                    {
                        Console.Write("=");
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.Write("|");
                    Console.SetCursorPosition(2 * n + 2, Y);
                    Console.WriteLine("|");
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(food.X, food.Y);
            Console.Write("\b*");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Movemant ()
        {
            int delta_X = 0;
            int delta_Y = 0;
            int snaik_length = Snaik.Body.Count;

            Cords oldcords1 = new Cords();
            Cords oldcords2 = new Cords();

            if (Snaik.Direction == "вверх")
                delta_Y = -1;       //инвертировано из-за несовподеения координатных плоскостей
            else if (Snaik.Direction == "вправо")
                delta_X = 1;
            else if (Snaik.Direction == "вниз")
                delta_Y = 1;
            else if (Snaik.Direction == "влево")
                delta_X = -1;

            //смещение головы
            Console.SetCursorPosition(Snaik.Body[snaik_length - 1].X, Snaik.Body[snaik_length - 1].Y);
            Console.Write("\b ");
            oldcords1 = new Cords { X = Snaik.Body[0].X, Y = Snaik.Body[0].Y };
            Snaik.Body[0].X += delta_X;
            Snaik.Body[0].Y += delta_Y;

            //врезался? 
            for (int i = 1; i < Snaik.Body.Count; i++)
            {
                if (Snaik.Body[0] == Snaik.Body[i])
                {
                    GameOver();
                }
            }

            //поедание
            if (Snaik.Body[0].X == food.X && Snaik.Body[0].Y == food.Y)
            {
                Snaik.Body.Add(new Cords
                {
                    X = Snaik.Body[Snaik.Body.Count - 1].X - delta_X,
                    Y = Snaik.Body[Snaik.Body.Count - 1].Y - delta_Y
                });
                food = new Cords() { X = random.Next(1, 2 * n), Y = random.Next(random.Next(2, n)) };
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(food.X, food.Y);
                Console.Write("\b*");
                Console.ForegroundColor = ConsoleColor.White;

                Snaik.Length ++;
                snaik_length = Snaik.Body.Count;
            }

            //смещение хвоста
            for (int k = 1; k < snaik_length; k++)
            {
                oldcords2 = new Cords { X = Snaik.Body[k].X, Y = Snaik.Body[k].Y };
                Snaik.Body[k] = oldcords1;
                oldcords1 = new Cords { X = oldcords2.X, Y = oldcords2.Y };
            }


            //отрисовка змеи
            Console.ForegroundColor= ConsoleColor.Green;
            for (int k = 0; k < snaik_length; k++)
            {
                Console.SetCursorPosition(Snaik.Body[k].X, Snaik.Body[k].Y);
                Console.Write("\b█");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
            }
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void GameOver ()
        {

            Console.Clear();
            Console.SetWindowSize(37, 28);
            Console.WriteLine("" +
                "┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "███▀▀▀██┼███▀▀▀███┼███▀█▄█▀███┼██▀▀▀\r\n" +
                "██┼┼┼┼██┼██┼┼┼┼┼██┼██┼┼┼█┼┼┼██┼██┼┼┼\r\n" +
                "██┼┼┼▄▄▄┼██▄▄▄▄▄██┼██┼┼┼▀┼┼┼██┼██▀▀▀\r\n" +
                "██┼┼┼┼██┼██┼┼┼┼┼██┼██┼┼┼┼┼┼┼██┼██┼┼┼\r\n" +
                "███▄▄▄██┼██┼┼┼┼┼██┼██┼┼┼┼┼┼┼██┼██▄▄▄\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "███▀▀▀███┼▀███┼┼██▀┼██▀▀▀┼██▀▀▀▀██▄┼\r\n" +
                "██┼┼┼┼┼██┼┼┼██┼┼██┼┼██┼┼┼┼██┼┼┼┼┼██┼\r\n" +
                "██┼┼┼┼┼██┼┼┼██┼┼██┼┼██▀▀▀┼██▄▄▄▄▄▀▀┼\r\n" +
                "██┼┼┼┼┼██┼┼┼██┼┼█▀┼┼██┼┼┼┼██┼┼┼┼┼██┼\r\n" +
                "███▄▄▄███┼┼┼─▀█▀┼┼─┼██▄▄▄┼██┼┼┼┼┼██▄\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼██┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼██┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼████▄┼┼┼▄▄▄▄▄▄▄┼┼┼▄████┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼▀▀█▄█████████▄█▀▀┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼█████████████┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼██▀▀▀███▀▀▀██┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼██┼┼┼███┼┼┼██┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼█████▀▄▀█████┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼┼███████████┼┼┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼▄▄▄██┼┼█▀█▀█┼┼██▄▄▄┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼▀▀██┼┼┼┼┼┼┼┼┼┼┼██▀▀┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼▀▀┼┼┼┼┼┼┼┼┼┼┼▀▀┼┼┼┼┼┼┼┼┼┼┼\r\n" +
                "┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼┼");
            Console.WriteLine("\n >НАЧАТЬ ИГРУ ЗАНОВО?(Y/N)<");
            var button = Console.ReadKey().Key;

            if (button == ConsoleKey.Y)
            {
                Console.Clear ();
                Snaik.Length = 0;
                Snaik.Direction = "";
                Snaik.Body.Clear();
                Main();
            }
            else if (button == ConsoleKey.N) 
            {
                Console.Clear();
                cont = false;
                Main();
            }
        }
    }
}
