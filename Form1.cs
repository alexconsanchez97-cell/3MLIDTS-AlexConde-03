using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AlexConde_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presiono el boton limpiar", "lol", MessageBoxButtons.OK, MessageBoxIcon.Information);
       // txtCelsius.Text = "0,0";
          //  txtFahrenheit.Text = "0,0";
            //txtKelvin.Text = ",00";
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presiono el boton convertir", "lol", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (txtCelsius.Text !=""||txtFahrenheit.Text!=""||txtKelvin.Text!="") {
            }
            if (!string.IsNullOrEmpty(txtCelsius.Text))
            {
                MessageBox.Show("Celsius");
                //
                float celsius = float.Parse(txtCelsius.Text);
                float fahrenheit = (celsius * 9.0f / 5.0f) + 32;
                txtFahrenheit.Text = fahrenheit.ToString();
                float kelvin = celsius + 273.15f;
                txtKelvin.Text = kelvin.ToString();
            } if (!string.IsNullOrEmpty(txtFahrenheit.Text))
            { 
                MessageBox.Show("Farenheit"); 
                //
                float fahrenheit = float.Parse(txtFahrenheit.Text);
                float celsius = (fahrenheit - 32) * 5.0f / 9.0f;
                txtCelsius.Text = celsius.ToString();
                float kelvin = celsius + 273.15f;
                txtKelvin.Text = kelvin.ToString();

            }
           else if (!string.IsNullOrEmpty(txtKelvin.Text))
            {
                MessageBox.Show("Kelvin");
                //
                float kelvin = float.Parse(txtKelvin.Text);
                float celsius = kelvin - 273.15f;
                txtCelsius.Text = celsius.ToString();
                float fahrenheit = (celsius * 9.0f / 5.0f) + 32;
                txtFahrenheit.Text = fahrenheit.ToString();


            }
        }
    }
}
