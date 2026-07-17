using System;
using System.Collections.Generic;
using System.Diagnostics;

// 1. Iniciamos un cronómetro para medir el tiempo de ejecución (Requisito de la guía)
Stopwatch tiempo = new Stopwatch();
tiempo.Start();

// 2. Creamos la Cola (Queue) que simula la fila de la atracción
Queue<Persona> filaAtraccion = new Queue<Persona>();
int totalAsientos = 30;

Console.WriteLine("--- LLEGADA A LA FILA ---");

// 3. Encolar: Llegan 30 personas y se forman en orden
for (int i = 1; i <= totalAsientos; i++)
{
    Persona visitante = new Persona("Visitante " + i);
    filaAtraccion.Enqueue(visitante); // Enqueue mete a la persona al final de la cola
    Console.WriteLine(visitante.Nombre + " se formó.");
}

// 4. Reportería: Ver datos sin modificar la cola (Requisito de la guía)
Console.WriteLine("\n--- REPORTERÍA DE LA ESTRUCTURA ---");
Console.WriteLine("Total de personas esperando: " + filaAtraccion.Count);
// Usamos Peek() para ver quién es el primero sin sacarlo de la fila
Console.WriteLine("El siguiente en subir es: " + filaAtraccion.Peek().Nombre);

// 5. Desencolar: Las personas suben a la atracción (Orden FIFO)
Console.WriteLine("\n--- SUBIENDO A LA ATRACCIÓN ---");
while (filaAtraccion.Count > 0)
{
    // Dequeue saca al primero de la fila
    Persona personaSubiendo = filaAtraccion.Dequeue();
    Console.WriteLine(personaSubiendo.Nombre + " ocupó un asiento.");
}

// 6. Detenemos el tiempo y mostramos el resultado final
tiempo.Stop();
Console.WriteLine("\n--- FIN DE LA SIMULACIÓN ---");
Console.WriteLine("Todos los " + totalAsientos + " asientos fueron ocupados.");
Console.WriteLine("Tiempo de ejecución: " + tiempo.ElapsedMilliseconds + " ms.");


// =================================================================
// 7. Aplicación de POO: Clase Persona (Requisito de la guía)
// =================================================================
class Persona
{
    public string Nombre { get; set; }

    // Constructor
    public Persona(string nombre)
    {
        Nombre = nombre;
    }
}