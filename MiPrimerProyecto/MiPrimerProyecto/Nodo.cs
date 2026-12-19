using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimerProyecto
{
    internal class Nodo
    {
        public Pedido DatoPedido { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Pedido p)
        {
            DatoPedido = p;
            Siguiente = null;
        }
        public override string ToString() { return $"Pedido: {DatoPedido.IdPedido} - {DatoPedido.tipo}"; }
    }

    public class Pedido
    {
        public string IdPedido { get; set; }
        public string IdMed { get; set; }
        public int Cantidad { get; set; }
        public Tipo tipo { get; set; }
    }
    public enum Tipo { Normal, Urgente }
    public class Medicamento
    {
        public string IdMed { get; set; }
        public string Nombre { get; set; }
        public string Laboratorio { get; set; }
        public int Stock { get; set; }
    }
}
