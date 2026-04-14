using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//Libreria para lectura de archivos de TXT
using System.Text.RegularExpressions; // Libreria para evaluaciones de estructuras de texto
using MySql.Data.MySqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace _3MLIDTS_DamianRamos_04
{
    public partial class Form1 : Form
    {
        string SQLConection = "Server=127.0.0.1;Port=3306;Database=Programacion_Avanzada;Uid=root;Pwd=1234;";
        public Form1()
        {
            InitializeComponent();
            tbEdad.TextChanged += ValidarEdad;
            tbApellidos.TextChanged += ValidarApellidos;
            tbNombre.TextChanged += ValidarNombre;
            tbEstatura.TextChanged += ValidarEstatura;
            tbTelefono.Leave += ValidarTelefono;
        }
        private void insertarRegistros(string Nombre, string Apellidos, int Edad, decimal Estatura, string Telefono, string Genero)
        {
            using (MySqlConnection conectar = new MySqlConnection(SQLConection))
            {
                conectar.Open();
                string insertQuery = "INSERT INTO registros (Nombre, Apellidos, Telefono, Estatura, Edad, Genero) " +
                "VALUES (@Nombre, @Apellidos, @Telefono, @Estatura, @Edad, @Genero)";

                using (MySqlCommand comando = new MySqlCommand(insertQuery, conectar))
                {
                    comando.Parameters.AddWithValue("@Nombre", Nombre);
                    comando.Parameters.AddWithValue("@Apellidos", Apellidos);
                    comando.Parameters.AddWithValue("@Telefono", Telefono);
                    comando.Parameters.AddWithValue("@Estatura", Estatura);
                    comando.Parameters.AddWithValue("@Edad", Edad);
                    comando.Parameters.AddWithValue("@Genero", Genero);
                    comando.ExecuteNonQuery();
                }
            }
        }
        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox cajaNombre = (TextBox)sender;
            if (!EsTextoValido(cajaNombre.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el Nombre",
                "Error Nombre", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                cajaNombre.Clear();
            }
        }
        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox cajaApellidos = (TextBox)sender;
            if (!EsTextoValido(cajaApellidos.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el apellido",
                "Error Apellido", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                cajaApellidos.Clear();
            }
        }
        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textboxEdad = (TextBox)sender;
            if (!EsEnteroValido(textboxEdad.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la edad",
                "Error edad", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textboxEdad.Clear();
            }
        }
        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox textboxEstatura = (TextBox)sender;

            if (!EsFlotanteValido(textboxEstatura.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la estatura",
                "Error Estatura", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textboxEstatura.Clear();
            }
        }
        private bool EsFlotanteValido(string valor)
        {
            float resultado;
            return float.TryParse(valor, out resultado);
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;

            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    textBox.BackColor = Color.Red;
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                textBox.BackColor = Color.Yellow;
            }
            else
            {
                textBox.BackColor = Color.SeaGreen;
            }
        }

        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";

            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }

            if (EsEnteroValido(edad) && EsFlotanteValido(estatura) &&
                EsEnteroValidoDe10Digitos(telefono) &&
                EsTextoValido(nombre) && EsTextoValido(apellidos))
            {
                string datos = $"Nombres: {nombre}\r\nApellidos: {apellidos}\r\nTelefono: {telefono} " +
                $"\r\nEstatura: {estatura} cm\r\nEdad: {edad} anos\r\nGenero: {genero}\r\n";

                string rutaArchivo = @"C:\Users\adria\source\repos\3MLIDTS-AdrianCruz-04.1\3MLIDTS-AdrianCruz-04.1\3o12.txt";

                bool archivoExiste = File.Exists(rutaArchivo);

                if (archivoExiste == false)
                {
                    File.WriteAllText(rutaArchivo, datos);
                }
                else
                {
                    using (StreamWriter writer = new StreamWriter(rutaArchivo, true))
                    {
                        if (archivoExiste)
                        {
                            writer.WriteLine();
                        }

                        writer.WriteLine(datos);
                    }
                }

                insertarRegistros(nombre, apellidos, int.Parse(edad), decimal.Parse(estatura), telefono, genero);

                MessageBox.Show("Datos insertados en la Base de Datos:\n\n" + datos, "Informacion BD",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Por favor, ingrese datos validos en los campos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
    }
}