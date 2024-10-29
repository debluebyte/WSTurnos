using DentalSystem.Cross.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EncriptaDesencripta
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

        private void cmdEncriptar_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtEncriptarResultado.Text = crypto.GetInstance.cifrar(this.txtEncriptar.Text);
            }
            catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmdDesencriptar_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtDesencriptarResultado.Text = crypto.GetInstance.descifrar(this.txtDesencriptar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}