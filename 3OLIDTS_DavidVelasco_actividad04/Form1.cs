using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Librería para manejar archivos

namespace _3OLIDTS_DavidVelasco_actividad04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LNombre_Click(object sender, EventArgs e)
        {

        }

        private void Lapellidos_Click(object sender, EventArgs e)
        {

        }

        private void Ltelefono_Click(object sender, EventArgs e)
        {

        }

        private void Lestatura_Click(object sender, EventArgs e)
        {

        }

        private void Ledad_Click(object sender, EventArgs e)
        {

        }

        private void tbnombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbapellidos_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbtelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbestatura_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbedad_TextChanged(object sender, EventArgs e)
        {

        }

        private void btguardar_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text;
            string apellidos = tbapellidos.Text;
            string edad = tbedad.Text;
            string estatura = tbestatura.Text;
            string telefono = tbtelefono.Text;
            string genero = "";

            if (rbfemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbmasculino.Checked)
            {
                genero = "Masculino";
            }

            string datos = $"Nombre: {nombre}\r\nApellido: {apellidos}\r\n" +
                $"Telefono: {telefono}\r\nEstatura: {estatura}\r\n" +
                $"Edad: {edad}\r\nGenero: {genero}\r\n";

            MessageBox.Show(datos, "Valores ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ✅ Corregido: ruta debe estar con @ para evitar errores con '\'
            string ruta = @"C:\Users\velas\OneDrive\Desktop\Tercer Semestre\Programacion_Avanzada.txt";

            // Guardar en archivo
            using (StreamWriter write = new StreamWriter(ruta, true))
            {
                write.WriteLine("----- NUEVO REGISTRO -----");
                write.WriteLine(datos);
            }
        }

        private void btlimpiar_Click(object sender, EventArgs e)
        {
            tbnombre.Clear();
            tbestatura.Clear();
            tbedad.Clear();
            tbapellidos.Clear();
            tbtelefono.Clear();
            rbmasculino.Checked = false;
            rbfemenino.Checked = false;
        }

        private void Rbmasculino_CheckedChanged(object sender, EventArgs e)
        {
            // Código opcional si quieres manejar el cambio de estado
        }

        private void Rbfemenino_CheckedChanged(object sender, EventArgs e)
        {
            // Código opcional si quieres manejar el cambio de estado
        }
    }
}
