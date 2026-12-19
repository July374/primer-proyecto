using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimerProyecto
{
    internal class Lista
    {
        public Nodo Inicio { get; set; }
        public int Cant { get; set; }
        public void AgregarInicio(Nodo nuevo)
        {
            nuevo.Siguiente = Inicio;
            Inicio = nuevo;
            Cant++;
        }
        public void AgregarFinal(Nodo nuevo)
        {
            nuevo.Siguiente = null;
            if (Inicio == null) { Inicio = nuevo; }
            else
            {
                Nodo actual = Inicio;
                while (actual.Siguiente != null) actual = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            Cant++;
        }
        public bool AgregarPos(Nodo nuevo, int pos)
        {
            if (pos < 0 || pos > Cant) return false;
            if (pos == 0) { AgregarInicio(nuevo); return true; }
            Nodo actual = Inicio;
            for (int i = 0; i < pos - 1; i++) actual = actual.Siguiente;
            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
            Cant++;
            return true;
        }
        public bool EliminarInicio()
        {
            if (Inicio == null) return false;
            Inicio = Inicio.Siguiente;
            Cant--;
            return true;
        }
        public bool EliminarFinal()
        {
            if (Inicio == null) return false;
            if (Inicio.Siguiente == null) { Inicio = null; }
            else
            {
                Nodo actual = Inicio;
                while (actual.Siguiente.Siguiente != null) actual = actual.Siguiente;
                actual.Siguiente = null;
            }
            Cant--;
            return true;
        }
        public Nodo Buscar(string id)
        {
            Nodo aux = Inicio;
            while (aux != null)
            {
                if (aux.DatoPedido.IdPedido == id) return aux;
                aux = aux.Siguiente;
            }
            return null;
        }
    }
}
