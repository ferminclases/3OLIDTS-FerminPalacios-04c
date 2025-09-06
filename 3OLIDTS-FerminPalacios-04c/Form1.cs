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

namespace _3OLIDTS_FerminPalacios_04c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
            string tel= TbxTel.Text;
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
            MessageBox.Show(datos,"valores ingresados",MessageBoxButtons.OK, MessageBoxIcon.Information);

            string ruta = "C:\\Guardados\\3OLIDTS2025.txt";
            bool archivoexiste = File.Exists(ruta);

            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if(archivoexiste)
                {
                    writer.WriteLine();

                }
                writer.WriteLine(datos);
            }



        }
    }
}
