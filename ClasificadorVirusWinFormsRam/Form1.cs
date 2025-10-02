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

namespace ClasificadorVirusWinFormsRam
{
    public partial class Form1 : Form
    {
        private List<Virus> listaVirus = new List<Virus>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Llenar ComboBox Tipo
            cmbTipo.Items.AddRange(new string[] { "Archivo", "Macro", "Boot", "Polimórfico", "Otros" });

            // Llenar ComboBox Propagación
            cmbPropagacion.Items.AddRange(new string[] { "Residente", "Acción directa", "Red", "Otros" });

            // Configuración DataGridView
            dgvVirus.AutoGenerateColumns = true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            Virus nuevo = new Virus(
               txtNombre.Text,
               cmbTipo.Text,
               cmbPropagacion.Text,
               txtAccion.Text
           );

            // Agregar a la lista
            listaVirus.Add(nuevo);

            // Refrescar DataGridView
            dgvVirus.DataSource = null;
            dgvVirus.DataSource = listaVirus;

            // Limpiar campos
            txtNombre.Clear();
            txtAccion.Clear();
            cmbTipo.SelectedIndex = -1;
            cmbPropagacion.SelectedIndex = -1;
        }

        private void btnExportar_Click_1(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("virus.txt"))
            {
                foreach (var v in listaVirus)
                {
                    sw.WriteLine($"{v.Nombre} | {v.Tipo} | {v.Propagacion} | {v.Accion}");
                }
            }
            MessageBox.Show("Datos exportados en virus.txt");
        }
    }
}

