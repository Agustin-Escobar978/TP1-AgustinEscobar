using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajoPractico
{
    partial class Copo
    {
        private int x;
        private int y;

        public int X
        {
            set { x = value; }
            get { return x; }
        }
        public int Y
        {
            set { y = value; }
            get { return y; }
        }
        public Copo(int posColumna, int x, int y, bool[,] matriz)
        {
            X = posColumna + x;
            Y = y;
            Console.SetCursorPosition(X, Y);
            Console.Write("*");
            matriz[0, posColumna] = true;
        }
    }
}
