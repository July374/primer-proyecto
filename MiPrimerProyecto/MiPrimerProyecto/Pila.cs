using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimerProyecto
{
    internal class Pila
    {
        public Nodo Tope { get; set; }
        public int Cant { get; set; }

        public void Apilar(Nodo nuevo)
        {
            nuevo.Siguiente = Tope;
            Tope = nuevo;
            Cant++;
        }
        public Nodo Desapilar()
        {
            if (Tope == null) return null;
            Nodo aux = Tope;
            Tope = Tope.Siguiente;
            aux.Siguiente = null;
            Cant--;
            return aux;
        }
        public Nodo Buscar(string id)
        {
            Nodo aux = Tope;
            while (aux != null)
            {
                if (aux.DatoPedido.IdPedido == id) return aux;
                aux = aux.Siguiente;
            }
            return null;
        }
    }
}
