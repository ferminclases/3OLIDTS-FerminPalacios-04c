using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;//libreria de apertura y escritura
using System.Text.RegularExpressions;//libreria para validacion de formatos de texto
using MySql.Data.MySqlClient;//libreria de conexion a mysql - base de datos.


namespace _3OLIDTS_FerminPalacios_04c
{
    public partial class Form1 : Form
    {
                                  //servido y port             //nombre de base de daton     //usuario y contraseña
        string conexionMySQL = "Server = localhost; Port =3306; Database= registros;Uid=root;Pwd=;";
        public Form1()
        {
            InitializeComponent();
            //cramos los controladors de eventos
            TbxName.TextChanged += validarnombre;
            TbxApe.TextChanged += validarapellido;
            TbxEst.TextChanged += validarestatura;
            TbxEdad.TextChanged += validaredad;
            TbxTel.Leave += validartelefono;
        }
        
        private void InsertarRegistro (string Nombre, string Apellido, int edad, decimal estatura, string tel, string Genero)
        {
            using (MySqlConnection conection = new MySqlConnection(conexionMySQL))
            {
                conection.Open();
                string insertQuery = "INSERT INTO usuario (Nombre, Apellido, Edad, Estatura, Telefono, Genero)" + " VALUES (@Nombre, @Apellido, @Edad, @Estatura, @Telefono, @Genero)";

                using (MySqlCommand command = new MySqlCommand(insertQuery, conection))
                {
                    command.Parameters.AddWithValue("@Nombre", Nombre);
                    command.Parameters.AddWithValue("@Apellido", Apellido);
                    command.Parameters.AddWithValue("@Edad", edad);
                    command.Parameters.AddWithValue("@Estatura", estatura);
                    command.Parameters.AddWithValue("@Telefono", tel);
                    command.Parameters.AddWithValue("@Genero", Genero);

                    command.ExecuteNonQuery();

                }
                conection.Close();
            }

            
        }
        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);


        }
        private bool EsDecimalValido(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
        }

        private bool EsDecimalValido10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;


        }
        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[A-Za-z\s]+$");


        }
        private void validarnombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Ingrese valores validos para Nombre.","error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validarapellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Ingrese valores validos para Apellido.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validarestatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsDecimalValido(textBox.Text))
            {
                MessageBox.Show("Ingrese valores validos para Estatura.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validaredad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsEnteroValido(textBox.Text))
            {
                MessageBox.Show("Ingrese valores validos para Edad.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validartelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsDecimalValido10Digitos(textBox.Text))
            {
                MessageBox.Show("Ingrese valores validos para Telefono.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void limpiar ()
        {
            TbxName.Clear();
            TbxApe.Clear();
            TbxTel.Clear();
            TbxEst.Clear();
            TbxEdad.Clear();
            RbtnM.Checked = false;
            RbtnF.Checked = false;
        }

        private void BtnLim_Click(object sender, EventArgs e)
        {
            TbxName.Clear();
            TbxApe.Clear();
            TbxTel.Clear();
            TbxEst.Clear();
            TbxEdad.Clear();   
            RbtnM.Checked = false;
            RbtnF.Checked = false; 
            
        }

        private void BtnGuar_Click(object sender, EventArgs e)
        {
            string Apellido = TbxApe.Text;
            string Nombre = TbxName.Text;
            string tel = TbxTel.Text;
            string edad = TbxEdad.Text;
            string Estatura = TbxEst.Text;
            string Genero = "";
            if (RbtnF.Checked)
            {
                Genero = "Femenino";
            }
            else if (RbtnM.Checked)
            {
                Genero = "Masculino";
            }
            string datos = $"Nombre : {Nombre}\n\r Apellidos : {Apellido}\n\rTelefono : {tel}\n\rEdad: {edad}\n\rGenero{Genero}\n\rEstatura{Estatura}\r\n";
            string ruta = "C:\\Guardados\\3OLIDTS2025.txt";
            bool archivoexiste = File.Exists(ruta);

            if (archivoexiste == false)
            {
                //si el archivo existe agregar un separador antes del nuevo registro.
                File.WriteAllText(ruta, datos);
                InsertarRegistro(Nombre, Apellido, int.Parse(edad), decimal.Parse(Estatura), tel, Genero);
                MessageBox.Show("Datos ingresados exitosamente");

            }
            else
            {

                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoexiste)
                    {
                        writer.WriteLine();
                        InsertarRegistro(Nombre, Apellido, int.Parse(edad), decimal.Parse(Estatura), tel, Genero);
                        MessageBox.Show("Datos ingresados exitosamente");

                    }
                    else
                    {
                        writer.WriteLine(datos);
                        InsertarRegistro(Nombre, Apellido, int.Parse(edad), decimal.Parse(Estatura), tel, Genero);
                        MessageBox.Show("Datos ingresados exitosamente");
                    }

                }

            }
            MessageBox.Show(datos, "valores ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            limpiar();

        }

        private void TbxName_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
