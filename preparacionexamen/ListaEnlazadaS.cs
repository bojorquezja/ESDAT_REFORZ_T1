using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace preparacionexamen {
    internal class ListaEnlazadaS {
        private NodoS Primero { get; set; }
        public void Agrega2daPos(string nombre, int edad, double precioCompra) {
            //crear nodo

            NodoS nuevo = new NodoS(new Gato(nombre,edad,precioCompra));
            if (this.Primero == null) {
                //no habia nodos
                this.Primero = nuevo;
            }else if (this.Primero.Sig == null) {
                //si habia 1 nodo
                this.Primero.Sig = nuevo;
            } else {
                NodoS segundo = Primero.Sig;
                nuevo.Sig = segundo;
                Primero.Sig = nuevo;
            }
            
            //si habian varios >2
        }

        public int Cantidad() {
            NodoS tmp = Primero;
            int cont = 0;
            while (tmp != null) {
                cont++;
                tmp = tmp.Sig;
            }
            return cont;
        }

        public string Imprime() {
            NodoS tmp = Primero;
            string str = "";
            while (tmp != null) {
                str += tmp.Dato + ", ";
                tmp = tmp.Sig;
            }
            return str;
        }

        public ListaEnlazadaS SegundaMitad() {
            int mitad = (int)(Cantidad() / 2);
            ListaEnlazadaS nueva = new ListaEnlazadaS();
            NodoS tmp = Primero;
            
            for (int cont = 1; cont <= mitad; cont++) {
                
                tmp = tmp.Sig;
            }
            nueva.Primero = tmp;
            return nueva;

        }
    }
}
