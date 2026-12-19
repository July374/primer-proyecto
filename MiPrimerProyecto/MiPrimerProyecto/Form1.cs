using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiPrimerProyecto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboTipo.Items.Add("Normal");
            cboTipo.Items.Add("Urgente");
            cboTipo.SelectedIndex = -1;
        }
        Lista lista = new Lista();
        Pila pila = new Pila();
        Cola cola = new Cola();
        Medicamento[] medicamentos = new Medicamento[100];
        int CantMed;
        FileStream fsLector;
        StreamReader lector;
        FileStream fsEscritor;
        StreamWriter escritor;
        string ruta1 = Application.StartupPath + "\\Medicamentos.csv";
        string ruta2 = Application.StartupPath + "\\Pedidos.csv";
        string rutaInf = Application.StartupPath + "\\Informe_Farmacia.txt";

        private void MostrarEstructuras()
        {
            lstLista.Items.Clear();
            lstPila.Items.Clear();
            lstCola.Items.Clear();
            Nodo aux = lista.Inicio;
            while (aux != null) { lstLista.Items.Add(aux); aux = aux.Siguiente; }
            aux = pila.Tope;
            while (aux != null) { lstPila.Items.Add(aux); aux = aux.Siguiente; }
            aux = cola.Frente;
            while (aux != null) { lstCola.Items.Add(aux); aux = aux.Siguiente; }

            lblLista.Text = "Cantidad: " + lista.Cant;
            lblPila.Text = "Cantidad: " + pila.Cant;
            lblCola.Text = "Cantidad: " + cola.Cant;
        }
        private void Limpiar()
        {
            txtIdP.Clear();
            txtIdM.Clear();
            txtCant.Clear();
            cboTipo.SelectedIndex = -1;
            numPos.Value = 0;
            chkPos.Checked = false;
        }
        private void Enrutar(Nodo nuevo, bool rev)
        {
            switch (nuevo.DatoPedido.tipo)
            {
                case Tipo.Urgente: cola.Encolar(nuevo); break;
                default:
                    if (rev) { pila.Apilar(nuevo); }
                    else { lista.AgregarInicio(nuevo); }
                    break;
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ruta1) || !File.Exists(ruta2)) return;
            fsLector = new FileStream(ruta1, FileMode.Open, FileAccess.Read);
            lector = new StreamReader(fsLector);

            string linea = lector.ReadLine();
            linea = lector.ReadLine();
            string[] datos = new string[0];

            while (linea != null)
            {
                datos = linea.Split(';');
                Medicamento med = new Medicamento();
                med.IdMed = datos[0];
                med.Nombre = datos[1];
                med.Laboratorio = datos[2];
                if (int.TryParse(datos[3], out int stock)) med.Stock = stock;

                medicamentos[CantMed] = med;
                CantMed++;
                linea = lector.ReadLine();
            }
            lector.Close(); fsLector.Close();

            fsLector = new FileStream(ruta2, FileMode.Open, FileAccess.Read);
            lector = new StreamReader(fsLector);

            linea = lector.ReadLine();
            linea = lector.ReadLine();
            while (linea != null)
            {
                datos = linea.Split(';');
                Pedido pe = new Pedido();
                pe.IdPedido = datos[0];
                pe.IdMed = datos[1];
                if (int.TryParse(datos[2], out int cant)) pe.Cantidad = cant;
                string tipo = datos[3].ToLower();
                switch (tipo)
                {
                    case "urgente": pe.tipo = Tipo.Urgente; break;
                    default: pe.tipo = Tipo.Normal; break;
                }
                bool revisar = cant > 50;

                Nodo nuevo = new Nodo(pe);
                Enrutar(nuevo, revisar);
                linea = lector.ReadLine();
            }
            lector.Close(); fsLector.Close();
            MostrarEstructuras();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            Pedido pe = new Pedido();
            pe.IdPedido = txtIdP.Text.Trim();
            pe.IdMed = txtIdM.Text.Trim();
            pe.Cantidad = int.Parse(txtCant.Text.Trim());
            pe.tipo = (Tipo)cboTipo.SelectedIndex;

            Nodo nuevo = new Nodo(pe);
            if (chkPos.Checked)
            {
                int pos = (int)numPos.Value;
                lista.AgregarPos(nuevo, pos);
            }
            else
            {
                Enrutar(nuevo, pe.Cantidad > 50);
            }
            MostrarEstructuras();
            Limpiar();
        }
        private bool Validar()
        {
            if (txtIdP.Text.Trim() == "" || txtIdM.Text.Trim() == "" || txtCant.Text.Trim() == "") return false;
            if (!int.TryParse(txtCant.Text.Trim(), out int cant)) return false;
            if (cboTipo.SelectedIndex == -1) return false;
            return true;
        }

        private void btnAtender_Click(object sender, EventArgs e)
        {
            Nodo eliminado = cola.Desencolar();
            if (eliminado == null)
            {
                MessageBox.Show("No hay mas Pedidos Urgentes."); return;
            }
            MessageBox.Show("Atendido: " + eliminado.DatoPedido.IdPedido);
            MostrarEstructuras();
        }

        private void btnResolver_Click(object sender, EventArgs e)
        {
            Nodo eliminado = pila.Desapilar();
            if (eliminado == null) { MessageBox.Show("Ya se revisaron todos los Pedidos"); return; }
            MessageBox.Show("Resuelto:" + eliminado.DatoPedido.IdPedido);
            MostrarEstructuras();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtIdP.Text.Trim() == "") return;
            string id = txtIdP.Text.Trim();
            Nodo buscado = lista.Buscar(id);
            if (buscado == null) buscado = pila.Buscar(id);
            if (buscado == null) buscado = cola.Buscar(id);
            if (buscado == null) { MessageBox.Show("Id no encontrado."); }
            else { MessageBox.Show($"Id: {buscado.DatoPedido.IdPedido} || Cantidad: {buscado.DatoPedido.Cantidad} || Tipo: {buscado.DatoPedido.tipo}", "Encontrado"); }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtIdP.Text.Trim() == "") return;
        }

        private void btnInforme_Click(object sender, EventArgs e)
        {
            fsEscritor = new FileStream(rutaInf, FileMode.Append, FileAccess.Write);
            escritor = new StreamWriter(fsEscritor);
            escritor.WriteLine("IdPedido;NombreMedicamento;Cantidad");
            Nodo aux = lista.Inicio;
            while (aux != null)
            {
                string nombre = "xx";
                for (int i = 0; i < CantMed; i++)
                {
                    if (aux.DatoPedido.IdMed == medicamentos[i].IdMed)
                    {
                        nombre = medicamentos[i].Nombre; break;
                    }
                }
                escritor.WriteLine(aux.DatoPedido.IdPedido + ";" + nombre + ";" + aux.DatoPedido.Cantidad);
                aux = aux.Siguiente;
            }
            escritor.Close(); fsEscritor.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (File.Exists(rutaInf))
            {
                string fecha = DateTime.Now.ToString("yyyy-MM-dd");
                string rutaB = Application.StartupPath + "\\Informe_farmacia" + fecha + ".bak";
                File.Copy(rutaInf, rutaB, true);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV|*.csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ruta1 = ofd.FileName;
                txtRuta.Text = ruta1; // Un textbox para que el usuario vea la ruta
            }
        }
    }
}
