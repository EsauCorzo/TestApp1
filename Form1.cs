using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        volatile String lastText1 = "";

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox1.ForeColor == Color.Gray)
            {
                MessageBox.Show("Escribe tu primer nombre");
            }
            else
            {
                label1.Text = "¡Bienvenido, " + textBox1.Text + "!";
                textBox1.Text = "";
                lastText1 = textBox1.Text;
                textBox1_Leave(sender, e);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lastText1 = "Reset";
            textBox1_Leave(sender, e);
        }

        private void label1_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void label1_MouseEnter(object sender, EventArgs e)
        {
            lastText1 = label1.Text;
            label1.Text = "Haz clic para resetear";
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.Text = lastText1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "¡Bienvenido!";
            textBox1.Text = "Escribe tu nombre";
            textBox1.ForeColor = Color.Gray;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Escribe tu nombre")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Escribe tu nombre";
                textBox1.ForeColor = Color.Gray;
            }
        }
    }
}
