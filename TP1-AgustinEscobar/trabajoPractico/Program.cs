using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace trabajoPractico
{
    /*Realizar un programa que represente una simulación de copos de nieve cayendo en la consola, utilizando el símbolo "*" para cada copo.

        El programa debe cumplir con las siguientes condiciones:
        Definir una clase Configuracion que almacene parámetros de la simulación, como la cantidad de filas, columnas y la velocidad de caída de los copos.
        Definir una clase Copo que modele el comportamiento de un copo de nieve. Cada copo debe tener una posición en la consola y un método para mostrarse y desplazarse hacia abajo.
        Usar una lista para administrar todos los copos activos durante la simulación.
        Implementar una lógica que controle la caída de los copos de nieve, evitando que se superpongan en la misma posición.
        Al completarse una fila con copos en todas las columnas, esta debe eliminarse para permitir que continúe la simulación.
        El programa debe ejecutarse en un ciclo continuo, simulando de manera animada la caída de los copos.
        Adicionalmente, se les llamará individualmente para que expliquen brevemente el funcionamiento del código y realicen alguna modificación al mismo dictada en el momento por el docente. Para dicho cambio en el código tendrán 7 minutos cada alumno. En caso de no poder realizarlo, deberán recuperar el trabajo.

        La defensa de este trabajo se realiza de manera PRESENCIAL.*/


    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = true;   // "Interfaz grafica"
            Console.SetCursorPosition(43, 5);
            Console.Write("Feliz");
            Console.SetCursorPosition(42, 6);
            Console.Write("Navidad");
            Console.SetCursorPosition(32, 8);
            Console.Write("***Simulacion de copos de nieve***");
            Console.SetCursorPosition(32, 10);

            Console.Write("Ingrese la cantidad de filas: ");    //Empiezo a pedir datos de la cantidad de filas y columnas que tendra la matriz y la velocidad de la simulacion
            int filas = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(32, 12);
            Console.Write("Ingrese la cantidad de columnas: ");
            int columnas = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(17, 14);
            Console.Write("Ingrese la velocidad de la simulacion en milisegundos (recomendamos 200): ");
            int velocidad = int.Parse(Console.ReadLine());

            Configuracion configuracion1 = new Configuracion(filas,columnas,velocidad); // Instancio la simulacion

            Console.ReadKey();
        }
    }
}
