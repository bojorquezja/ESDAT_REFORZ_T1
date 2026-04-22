using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace preparacionexamen {
    internal class Gato {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double PrecioCompra { get; set; }

        public Gato(string nombre, int edad, double precioCompra) {
            Nombre = nombre;
            Edad = edad;
            PrecioCompra = precioCompra;
        }

        public Gato() {
        }

        public override string? ToString() {
            return $"Soy {Nombre}, tengo {Edad}, cuesto S/{PrecioCompra}";
        }
    }
}
