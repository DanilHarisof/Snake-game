using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Практика_9__змейка_
{
    internal class Cords
    {
        static public int n {  get; set; }
        private int x;
        public int X 
        {
            get => x;
            set
            {
                if (value > 2 * n+2)
                    x = 2;
                else if (value < 2)
                    x = 2 * n+2;
                else x = value;
            }
        }
        private int y;
        public int Y
        {
            get => y;
            set
            {
                if (value > n - 1)
                    y = 1;
                else if (value < 1)
                    y = n - 1;
                else y = value;
            }
        }

        public static Cords operator +(Cords one, Cords two)
        {
            return new Cords { X = one.X + two.X, Y =  one.Y + two.Y };
        }

        public static Cords operator -(Cords one, Cords two)
        {
            return new Cords { X = one.X - two.X, Y = one.Y - two.Y };
        }

        public static Cords operator /(Cords one, int two)
        {
            return new Cords { X = one.X / two, Y = one.Y / two };
        }

        public static Cords operator *(Cords one, int two)
        {
            return new Cords { X = one.X * two, Y = one.Y * two };
        }

        public static bool operator ==(Cords one, Cords two)
        {
            if ((one.X == two.X) && (one.Y == two.Y))
                return true;
            else return false;
        }

        public static bool operator !=(Cords one, Cords two)
        {
            if ((one.X != two.X) || (one.Y != two.Y))
                return true;
            else return false;
        }
    }
}
