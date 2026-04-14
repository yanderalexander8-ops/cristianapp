using ProyectoIMC.Controlador;

namespace ProyectoIMC.Vista
{
    public class Menu
    {
       private Controlador.Controlador controlador = new Controlador.Controlador();

        public void Iniciar()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Registrar datos");
                Console.WriteLine("2. Ver datos");
                Console.WriteLine("3. Acerca de");
                Console.WriteLine("0. Salir");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        controlador.Registrar();
                        break;
                    case 2:
                        controlador.Mostrar();
                        break;
                    case 3:
                        AcercaDe();
                        break;
                }

            } while (opcion != 0);
        }

        private void AcercaDe()
        {
            Console.WriteLine("\nDesarrollador: Tu Nombre");
            Console.WriteLine("Programa: Tu carrera");
            Console.WriteLine("Año: 2026");
            Console.WriteLine("Aplicación de cálculo de IMC");
        }
    }
}