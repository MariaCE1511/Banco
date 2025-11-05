using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Banco
{
    public partial class Form1 : Form
    {
        // Campo privado para la cola de clientes
        private Queue<string> filaClientes;

        public Form1()
        {
            InitializeComponent();
            // Inicializar la cola en el constructor
            filaClientes = new Queue<string>();
        }

        // Evento click del botón "Agregar Cliente"
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            string nombreCliente = txtNombreCliente.Text;

            if (!string.IsNullOrWhiteSpace(nombreCliente))
            {
                filaClientes.Enqueue(nombreCliente); // Añadir al final
                ActualizarLista(); // Refrescar la vista
                txtNombreCliente.Clear();
                txtNombreCliente.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un nombre.");
            }
        }

        // Evento click del botón "Atender Siguiente"
        private void btnAtenderSiguiente_Click(object sender, EventArgs e)
        {
            if (filaClientes.Count > 0)
            {
                string clienteAtendido = filaClientes.Dequeue(); // Sacar del inicio
                MessageBox.Show($"Atendiendo a: {clienteAtendido}");
                ActualizarLista(); // Refrescar la vista
            }
            else
            {
                MessageBox.Show("No hay clientes en la fila.");
            }
        }

        // Método auxiliar para sincronizar la ListBox con la Queue
        private void ActualizarLista()
        {
            lstFilaClientes.Items.Clear();

            // Recorrer la cola para mostrar su estado actual
            foreach (string cliente in filaClientes)
            {
                lstFilaClientes.Items.Add(cliente);
            }
        }
    }
}
