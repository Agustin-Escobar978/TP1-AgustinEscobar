using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace trabajoPractico
{
    partial class Copo
    {
        public void desplazar(bool[,] matriz, int posicionX, int posicionY)
        {
            int cMat = X - posicionX;   
            int fMat = Y - posicionY;
            if (fMat < matriz.GetLength(0) - 1 && matriz[fMat + 1, cMat] == false)  // el copo no este en la ultima posicion y en la siguiente posicion no hay ningun copo
            {
                Console.SetCursorPosition(X, Y);    // elimino la posicion vieja del copo 
                Console.Write(" ");
                matriz[fMat, cMat] = false;

                Y += 1;
                Console.SetCursorPosition(X, Y);    // imprimo la nueva posicion del copo
                Console.Write("*");
                matriz[fMat + 1, cMat] = true;
                
            }
        }
    }
}
