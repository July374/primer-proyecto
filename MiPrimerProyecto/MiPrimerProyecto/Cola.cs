using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimerProyecto
{
    internal class Cola
    {
        public Nodo Frente { get; set; }
        public Nodo Fin { get; set; }
        public int Cant { get; set; }
        public void Encolar(Nodo nuevo)
        {
            nuevo.Siguiente = null;
            if (Frente == null) { Frente = nuevo; Fin = nuevo; }
            else
            {
                Fin.Siguiente = nuevo;
                Fin = nuevo;
            }
            Cant++;
        }
        public Nodo Desencolar()
        {
            if (Frente == null) return null;
            Nodo aux = Frente;
            Frente = Frente.Siguiente;
            aux.Siguiente = null;
            Cant--;
            return aux;
        }
        public Nodo Buscar(string id)
        {
            Nodo aux = Frente;
            while (aux != null)
            {
                if (aux.DatoPedido.IdPedido == id) return aux;
                aux = aux.Siguiente;
            }
            return null;
        }
    }
}
