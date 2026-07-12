using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace trabajoPractico
{
    partial class Configuracion
    {

        public void llenarMatriz()  // lleno toda la matriz con false para indicar que no hay copos y hago una "caja"
        {
            for(int f = 0; f < matriz.GetLength(0); f++)
            {
                for (int c = 0; c < matriz.GetLength(1); c++)
                {
                    matriz[f, c] = false;
                    if (c == 0)
                    {
                        Console.SetCursorPosition(posicionX - 1, posicionY + f);
                        Console.Write("|");
                    }
                    if (c == matriz.GetLength(1) - 1)
                    {
                        Console.SetCursorPosition(posicionX + c + 1, posicionY + f);
                        Console.Write("|");
                    }
                    if (f == matriz.GetLength(0) - 1)
                    {
                        Console.SetCursorPosition(c + posicionX, f + posicionY + 1);
                        Console.Write("-");
                    }
                }
            }
        }


        public void simulacion()
        {
            bool repeticion = true; // condicion para que el programa se ejecute infinitamente
            do {
                int posColumna = posicionRandom();  // consigo una posicion random para la columna
                Copo nuevoCopo = new Copo(posColumna, posicionX, posicionY, matriz);    // creo el copo y paso la columna, x, y para el setcursorposition y la matriz
                copos.Add(nuevoCopo);
                int cantidad = copos.Count;
                Console.SetCursorPosition(0, 0);
                Console.Write("               ");
                Console.SetCursorPosition(0, 0);
                Console.Write($"Copos: {cantidad}");
                foreach (Copo copoAct in copos) // desplazo todos los copos existentes
                {
                    copoAct.desplazar(matriz, posicionX, posicionY);
                    bool estado = ultimaFilaVerificacion(); // verifico que no este llena la ultima fila y si lo esta la elimino y desplazo todos los demas copos hacia abajo ademas de romper el bucle
                    if(estado == true) 
                    {
                        eliminarFila();
                        break;     
                    }
                }
                Thread.Sleep(velocidad);    // Velocidad en la que se desplaza todos los copos (mas bajo mas rapido)
            } while (repeticion == true);
        }

        public int posicionRandom()
        {
            bool verificacionCopo = true;   // variable para que el bucle siga ejecutandose hasta que la posicion generada no este ocupada
            int posColumna = 0;
            do
            {
               Random aleatorio = new Random();
               posColumna = aleatorio.Next(0, matriz.GetLength(1)); // consigo una columna
                if (matriz[0, posColumna] == false) // verifico que este vacia
                {
                    verificacionCopo = false;           
                }
            } while (verificacionCopo == true);
            return posColumna;
        }

        public bool ultimaFilaVerificacion()
        {
            int contador = 0;   // saber cuantos copos hay en la ultima fila
            for (int c = 0; c < matriz.GetLength(1); c++)
            {
                if (matriz[matriz.GetLength(0) - 1, c] == true)
                {
                    contador++;
                }
            }
            if (contador == matriz.GetLength(1))    // si todas las filas estan llenas retornar un true sino un false
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void eliminarFila()
        {
            for (int c = 0; c < matriz.GetLength(1); c++)   // hago que las posiciones de la matriz esten vacios indicando que no hay copos y saco el asterisco
            {
                matriz[matriz.GetLength(0) - 1, c] = false;
                Console.SetCursorPosition(c + posicionX, matriz.GetLength(0) - 1 + posicionY);
                Console.Write(" ");
            }
            copos.RemoveAll(c => c.Y == matriz.GetLength(0) - 1 + posicionY);   // elimino los copos (objetos) de la lista
            Thread.Sleep(200);
            foreach (Copo copoAct in copos) // desplazo todos los copos hacia abajo
            {
                copoAct.desplazar(matriz, posicionX, posicionY);
            }
        }
    }
}
