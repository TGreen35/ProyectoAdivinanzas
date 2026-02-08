using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.Data.Sqlite;

namespace ProyectoAdivinanzas
{
    public partial class Form2 : Form
    {
        Form1 formulariojuego;

        public Form2(Form1 form1)
        {
            InitializeComponent();
            formulariojuego = form1;
        }

        private void btvolver_Click(object sender, EventArgs e)
        {

            formulariojuego.Show();
            this.Hide();

        }

        private void btconsulta_Click(object sender, EventArgs e)
        {
            int consulta = int.Parse(txtconsulta.Text);
            string rutaBaseDatos = Path.Combine(Application.StartupPath, "sistema.db");
            string connectionString = $"Data Source={rutaBaseDatos};";

            using (var conexion = new SqliteConnection(connectionString))
            {
                conexion.Open();
                string query = "SELECT * FROM HISTORIAL WHERE numID = @id";
                using (var comando = new SqliteCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", consulta);
                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            string pista1 = lector["pista1"].ToString();
                            string pista2 = lector["pista2"].ToString();
                            string sumaP = lector["sumaP"].ToString();
                            string numIntentos = lector["numIntentos"].ToString();
                            string numSecreto = lector["numSecreto"].ToString();
                            txtresultadoC.Text = $"Pista 1: {pista1}\r\nPista 2: {pista2}\r\nSuma Pistas: {sumaP}\r\nNúmero de Intentos: {numIntentos}\r\nNúmero Secreto: {numSecreto}";
                        }
                        else
                        {
                            txtresultadoC.Text = "No se encontró ningún registro con ese ID.";
                        }
                    }
                }
            }
        }
    }

}
