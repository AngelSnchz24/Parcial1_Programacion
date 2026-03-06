using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }
	public class Carro : Vehiculo
	{
		public int NumeroPuertas { get; set; }

		public Carro(string marca, string modelo, int anio, int numeroPuertas)
			: base(marca, modelo, anio)
		{
			NumeroPuertas = numeroPuertas;
		}

		public override void MostrarInformacion()
		{
			Console.WriteLine("Carro:");
			Console.WriteLine("Marca: " + Marca);
			Console.WriteLine("Modelo: " + Modelo);
			Console.WriteLine("Año: " + Anio);
			Console.WriteLine("Número de puertas: " + NumeroPuertas);
		}

		public override void Encender()
		{
			Console.WriteLine("El carro se encendió con llave.");
		}
	}

	public class Moto : Vehiculo
	{
		public int Cilindraje { get; set; }

		public Moto(string marca, string modelo, int anio, int cilindraje)
			: base(marca, modelo, anio)
		{
			Cilindraje = cilindraje;
		}

		public override void MostrarInformacion()
		{
			Console.WriteLine("Moto:");
			Console.WriteLine("Marca: " + Marca);
			Console.WriteLine("Modelo: " + Modelo);
			Console.WriteLine("Año: " + Anio);
			Console.WriteLine("Cilindraje: " + Cilindraje);
		}

		public override void Encender()
		{
			Console.WriteLine("La moto se encendió con botón.");
		}
	}
	internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================");
            Console.WriteLine();

			// Se crea la lista de vehiculos
			List<Vehiculo> vehiculos = new List<Vehiculo>();

			// Aqui creamos los objetos de tipo Carro y Moto
			Carro Micarro = new Carro("Honda", "Civic", 1998, 2);
			Moto Mimoto = new Moto("Kawasaki Ninja", "H2R", 2015, 998);

			// Agregamos a la lista
			vehiculos.Add(Micarro);
			vehiculos.Add(Mimoto);

			// Recorrenos la lista con un foreach
			foreach (Vehiculo v in vehiculos)
			{
				v.MostrarInformacion();
				v.Encender();
				Console.WriteLine("----------------------------");
			}

			Console.WriteLine();
			Console.WriteLine("Programa finalizado.");
			Console.ReadKey();
		}
	}
}