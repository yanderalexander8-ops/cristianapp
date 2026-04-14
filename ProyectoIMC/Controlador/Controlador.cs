using ProyectoIMC.Modelo;

namespace ProyectoIMC.Controlador
{
    public class Controlador
    {
        private Persona persona;

        public void Registrar()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Peso: ");
            double peso = double.Parse(Console.ReadLine());

            Console.Write("Estatura: ");
            double estatura = double.Parse(Console.ReadLine());

            if (edad < 0 || peso <= 0 || estatura <= 0)
            {
                Console.WriteLine("Datos inválidos");
                return;
            }

            persona = new Persona(nombre, edad, peso, estatura);
            Console.WriteLine("Datos guardados correctamente");
        }

        public void Mostrar()
        {
            if (persona == null)
            {
                Console.WriteLine("No hay datos registrados");
                return;
            }

            Console.WriteLine("\n--- DATOS ---");
            Console.WriteLine("Nombre: " + persona.Nombre);
            Console.WriteLine("Edad: " + persona.Edad);
            Console.WriteLine("Peso: " + persona.Peso);
            Console.WriteLine("Estatura: " + persona.Estatura);
            Console.WriteLine("IMC: " + persona.IMC.ToString("0.00"));
            Console.WriteLine("Clasificación: " + persona.GetClasificacion());
        }
    }
}