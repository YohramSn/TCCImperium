using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCImperium
{
    public partial class Form3 : Form
    {
        private readonly string _funcao;
        private readonly int _id;
        private readonly string _nome;
        public Form3()
        {
            InitializeComponent();
            
        }

        private void AplicarPermissoes()
        {
            string funcaoLower = (SessaoUsuario.Funcao ?? "").ToLower();

            if (funcaoLower == "funcionario")
            {
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
            }
            else
            {
                // gerente (ou qualquer outra função futura) vê normalmente
                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                label3.Visible = true;
                label2.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Tem certeza que deseja sair da sua conta?",
        "Confirmar Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                
                this.Hide();

                
                Form2 frmLogin = new Form2();
                frmLogin.Show();

                
                this.Close();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form17 form17 = new Form17();
            form17.Show();
            this.Hide();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            AplicarPermissoes();
        }

        private void Form3_Activated(object sender, EventArgs e)
        {
            AplicarPermissoes();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
