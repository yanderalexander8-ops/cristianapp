namespace ProyectoIMC.Modelo
{
    public class Persona
    {
        private string nombre;
        private int edad;
        private double peso;
        private double estatura;
        private double imc;

        public Persona(string nombre, int edad, double peso, double estatura)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.peso = peso;
            this.estatura = estatura;
            CalcularIMC();
        }

        public void CalcularIMC()
        {
            imc = peso / (estatura * estatura);
        }

        public string GetClasificacion()
        {
            if (imc < 18.5) return "Bajo peso";
            else if (imc < 25) return "Normal";
            else if (imc < 30) return "Sobrepeso";
            else return "Obesidad";
        }

        public string Nombre => nombre;
        public int Edad => edad;
        public double Peso => peso;
        public double Estatura => estatura;
        public double IMC => imc;
    }
}