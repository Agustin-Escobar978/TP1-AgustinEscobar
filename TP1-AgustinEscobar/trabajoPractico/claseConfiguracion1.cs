using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajoPractico
{
    partial class Configuracion    // atributos y propidades de la simulacion
    {
        private int filas;
        private int columnas;
        private int velocidad;
        private bool[,] matriz;
        private int posicionX = 30;
        private int posicionY = 5;

 /*       public int Filas
        {
            set { filas = value; }
            get { return filas; }
        }
        public int Columnas
        {
            set { columnas = value; }
            get { return columnas; }
        }
        public int Velocidad
        {
            set { velocidad = value; }
            get { return velocidad; }
        }*/

        List<Copo> copos = new List<Copo>();    // lista de los copos

        public Configuracion(int filas, int columnas, int velocidad)
        {
            this.filas = filas;     // Asigno los valores a los atributos
            this.columnas = columnas;
            this.velocidad = velocidad;
            matriz = new bool[filas, columnas];

            // Ejecuto los metodos y limpio la consola
            Console.Clear();    
            Console.CursorVisible = false;
            llenarMatriz();
            simulacion();
        }
    }
}
