using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCImperium
{
    public partial class Form5 : Form
    {
        MySqlConnection conexao;
        MySqlCommand cmd;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string sql;
        int funcao;

        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            dtp_nasc.Format = DateTimePickerFormat.Custom;
            dtp_nasc.CustomFormat = "yyyy/MM/dd";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string funcao = cbFuncao.Text.Trim();
            sql = "INSERT INTO usuario(UsuCpf, UsuDataNasc, UsuUID, UsuEmail, UsuTel, UsuNome, UsuFuncao) VALUES ('" + tb_cpf.Text + "', '" + dtp_nasc.Text
                + "', '" + tb_senha.Text + "', '" + tb_email.Text + "', '" + tb_telef.Text + "', '" + tb_nome.Text + "', '" + cbFuncao.Text + "');"
                ;//Cria uma string SQL que insere os dados do formulário (tb_nome.Text, tb_rua.Text, etc.) na tabela funcionario
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@cpf", MySqlDbType.VarChar).Value = tb_cpf.Text.Trim();                    
                    cmd.Parameters.Add("@nasc", MySqlDbType.Date).Value = dtp_nasc.Text.Trim();
                    cmd.Parameters.Add("@senha", MySqlDbType.VarChar).Value = tb_senha.Text;   // (ideal: salvar com hash)
                    cmd.Parameters.Add("@email", MySqlDbType.VarChar).Value = tb_email.Text.Trim();
                    cmd.Parameters.Add("@tel", MySqlDbType.VarChar).Value = tb_telef.Text.Trim();
                    cmd.Parameters.Add("@nome", MySqlDbType.VarChar).Value = tb_nome.Text.Trim();                    
                    cmd.Parameters.Add("@funcao", MySqlDbType.Enum).Value = cbFuncao.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Dados salvos com sucesso!", "Atenção",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (MySqlException mex) when (mex.Number == 1062) // Duplicate entry
            {
                MessageBox.Show("CPF/Email/Telefone já cadastrado (índice único).",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
             tb_nome.Clear();             
             tb_cpf.Clear();
             tb_telef.Clear();
             tb_email.Clear();             
             tb_senha.Clear();
             dtp_nasc.Text = "";
        }





        private void button2_Click(object sender, EventArgs e)
        {
            Form3 frm3 = new Form3();
            frm3.Show();
            this.Hide();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 frm4 = new Form4();
            frm4.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }
}
