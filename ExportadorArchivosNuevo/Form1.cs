using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ExportadorArchivosNuevo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private DataTable LeerCSV(string ruta)
        {
            DataTable tabla = new DataTable();
            string[] lineas = File.ReadAllLines(ruta);

            if (lineas.Length == 0)
                return tabla;

            // Crear columnas
            string[] encabezados = lineas[0].Split(',');
            foreach (string col in encabezados)
                tabla.Columns.Add(col);

            // Crear filas
            for (int i = 1; i < lineas.Length; i++)
            {
                string[] datos = lineas[i].Split(',');
                tabla.Rows.Add(datos);
            }

            return tabla;
        }
        private DataTable ObtenerTabla(DataGridView dgv)
        {
            DataTable tabla = new DataTable();

            foreach (DataGridViewColumn col in dgv.Columns)
                tabla.Columns.Add(col.HeaderText);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    DataRow fila = tabla.NewRow();
                    for (int i = 0; i < dgv.Columns.Count; i++)
                        fila[i] = row.Cells[i].Value;
                    tabla.Rows.Add(fila);
                }
            }

            return tabla;
        }


        private void GuardarArchivo(DataGridView dgv, string tipo, string mensaje)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = $"Archivo {tipo.ToUpper()}|*.{tipo}";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Exportador ex = new Exportador();
                DataTable tabla = ObtenerTabla(dgv);

                if (tipo == "txt")
                    ex.ExportarTXT(sfd.FileName, tabla);
                else if (tipo == "csv")
                    ex.ExportarCSV(sfd.FileName, tabla);
                else if (tipo == "json")
                    ex.ExportarJSON(sfd.FileName, tabla);

                MessageBox.Show($"{mensaje} exportado correctamente");
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                // Seleccionar archivo Personas
                OpenFileDialog ofdPersonas = new OpenFileDialog();
                ofdPersonas.Filter = "Archivos CSV|*.csv";
                ofdPersonas.Title = "Selecciona el archivo de PERSONAS";

                if (ofdPersonas.ShowDialog() == DialogResult.OK)
                {
                    dgvPersonas.DataSource = LeerCSV(ofdPersonas.FileName);
                }

                // Seleccionar archivo Productos
                OpenFileDialog ofdProductos = new OpenFileDialog();
                ofdProductos.Filter = "Archivos CSV|*.csv";
                ofdProductos.Title = "Selecciona el archivo de PRODUCTOS";

                if (ofdProductos.ShowDialog() == DialogResult.OK)
                {
                    dgvProductos.DataSource = LeerCSV(ofdProductos.FileName);
                }

                MessageBox.Show("Archivos cargados correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar archivos: " + ex.Message);
            }
        }

        private void btnTXT1_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvPersonas, "txt", "TXT Personas");
        }

        private void btnCSV1_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvPersonas, "csv", "CSV Personas");
        }

        private void btnJSON1_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvPersonas, "json", "JSON Personas");
        }

        private void btnTXT2_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvProductos, "txt", "TXT Productos");
        }

        private void btnCSV2_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvProductos, "csv", "CSV Productos");
        }

        private void btnJSON2_Click(object sender, EventArgs e)
        {
            GuardarArchivo(dgvProductos, "json", "JSON Productos");
        }
    }
}
