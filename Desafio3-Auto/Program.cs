using System;
using System.IO;

namespace Desafio3
{
    public class Auto
    {
        public string Placa { get; set; }
        public int HP { get; set; }
        public string Color { get; set; }

        public Auto(string placa, int hp, string color)
        {
            Placa = placa;
            HP = hp;
            Color = color;
        }

        public virtual void MostrarDetalles()
        {
            Console.WriteLine($"Placa: {Placa} - {Color} - {HP} HP");
        }

        public virtual void Reparar()
        {
            Console.WriteLine("El vehículo ha sido reparado");
        }

        public virtual void HistorialDeReparaciones(string archivoReparaciones = "reparaciones.txt")
        {
            Console.WriteLine($"\n── Historial de Reparaciones [{Placa}] ──");

            if (!File.Exists(archivoReparaciones))
            {
                Console.WriteLine("Sin reparaciones registradas");
                return;
            }

            var lineas = File.ReadAllLines(archivoReparaciones);
            if (lineas.Length == 0)
            {
                Console.WriteLine("Sin reparaciones registradas");
                return;
            }

            foreach (var line in lineas)
                Console.WriteLine($" {line}");
        }
    }

    public class BMW : Auto
    {
        private readonly string _archivoReparaciones = "reparaciones.txt";

        public BMW(string placa, int hp, string color) : base(placa, hp, color) { }

        public override void Reparar()
        {
            string registro = $"[{DateTime.Now:MM/dd/yyyy HH:mm:ss}] BMW {Placa} - Reparación realizada";
            File.AppendAllText(_archivoReparaciones, registro + Environment.NewLine);
            Console.WriteLine(registro);
        }

        public override void HistorialDeReparaciones(string archivoReparaciones = "")
        {
            string archivo = string.IsNullOrEmpty(archivoReparaciones)
                ? _archivoReparaciones
                : archivoReparaciones;

            base.HistorialDeReparaciones(archivo);
        }
    }

    class Program
    {
        static void Main()
        {
            var auto = new Auto("GTM-4838", 150, "Gris");
            auto.MostrarDetalles();
            auto.Reparar();
            auto.HistorialDeReparaciones();

            Console.WriteLine();

            var bmw = new BMW("BAL-3829", 300, "Negro");

            bmw.MostrarDetalles();
            bmw.Reparar();
            bmw.Reparar();
            bmw.Reparar();
            bmw.HistorialDeReparaciones();
        }
    }
}