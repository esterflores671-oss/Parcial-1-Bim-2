using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial_1_Bim_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }

            // checar si lo ingresado es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }

            double resultado = num1 + num2;
            label3.Text = "Resultado: " + resultado.ToString();


        }

        private void label3_Click(object sender, EventArgs e)
        {

<<<<<<< HEAD
=======
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }

            // checar si lo ingresado es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }

            double resultado = num1 - num2;
            label4.Text = resultado.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }

            // checar si lo ingresado es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }

            double resultado = num1 * num2;
            label4.Text = resultado.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }
            // checar si lo ingresado es un numero
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }
            double resultado = num1 / num2;
            label4.Text = resultado.ToString();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Math.Pow(if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }

            // checar si lo ingresado es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }

            double resultado = num1  num2;
            label4.Text = resultado.ToString();
        
        {
           private void button6_Click(object sender, EventArgs e)
        {
            PowerLineStatus SQRT(if (textBox1.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el primer campo");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Error, Ingrese un numero en el segundo campo");
            }

            // checar si lo ingresado es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, Ingrese un numero valido en el segundo campo");
                return;
            }

            double resultado = num1  num2;
            label4.Text = resultado.ToString();

>>>>>>> suma
        }
    }
    }
}
