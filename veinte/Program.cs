/* Cree un diccionario donde la clave sea el carné (int) y el valor sea una tupla con Nombre, Edad y Carrera. 
 * Permita agregar 3 estudiantes y luego muestre toda la información usando foreach.
 * Una tupla es una estructura ligera que permite agrupar varios valores en una sola variable.*/
    
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Dictionary<int, (string nombre, int edad, string carrera)> estudiantes = new Dictionary<int, (string, int, string)>();

       
        estudiantes.Add(1001, ("Ana", 20, "Ingeniería")); // Agregar 3 estudiantes al diccionario
        estudiantes.Add(1002, ("Carlos", 22, "Derecho"));
        estudiantes.Add(1003, ("María", 21, "Arquitectura"));

        
        Console.WriteLine("| LISTADO DE ESTUDIANTES |"); // Mostrar toda la información usando foreach
        foreach (var estudiante in estudiantes)
        {
            Console.WriteLine("Carné: " + estudiante.Key);
            Console.WriteLine("Nombre: " + estudiante.Value.nombre);
            Console.WriteLine("Edad: " + estudiante.Value.edad);
            Console.WriteLine("Carrera: " + estudiante.Value.carrera);
            Console.WriteLine();
        }
    }
}