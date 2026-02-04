using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCImperium
{

    public partial class Form2 : Form
    {
        
        MySqlConnection conexao;
        MySqlCommand cmd;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string sql;

        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Usuário")
            {
                textBox1.Text = " ";
                textBox1.ForeColor = Color.LightGray;
            }
        }

        private void TextBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == " ")
            {
                textBox1.Text = "Usuário";
                textBox1.ForeColor = Color.DimGray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Senha")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.LightGray;
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "Senha";
                textBox2.ForeColor = Color.DimGray;
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();
            this.Hide();   
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                string strConexao = "server=localhost;uid=root;pwd=;database=imperium";
                using (var conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();
                }

            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "Usuário")
            {
                if (textBox2.Text != "Senha")
                {
                }
                else msgError("Por Favor, digite a Senha");
            }
            else msgError("Por Favor, digite o Usuário");
            string usuario = textBox1.Text.Trim();
            string senha = textBox2.Text.Trim();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT UsuId, UsuNome, UsuFuncao
                        FROM usuario
                        WHERE (UsuEmail = @user OR UsuCpf = @user)
                          AND UsuUID = @senha
                        LIMIT 1;";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", usuario);
                        cmd.Parameters.AddWithValue("@senha", senha);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int id = reader.GetInt32("UsuId");
                                string nome = reader["UsuNome"].ToString();
                                string funcao = reader.IsDBNull(reader.GetOrdinal("UsuFuncao"))
                                ? ""
                                : reader.GetString(reader.GetOrdinal("UsuFuncao"));
                                SessaoUsuario.Id = id;
                                SessaoUsuario.Nome = nome;
                                SessaoUsuario.Funcao = funcao;

                                MessageBox.Show($"Bem-vindo, {nome}!", "Login realizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Exemplo: abre o formulário principal e passa dados
                                var frm = new Form3();
                                this.Hide();
                                frm.FormClosed += (s2, _) => this.Close();
                                frm.Show();
                            }
                            else
                            {
                                label1.Visible = true;
                                label1.Text = "Usuário ou senha inválidos.";
                                textBox1.ForeColor = Color.DimGray;
                                textBox1.Text = "Usuário";
                                textBox2.ForeColor = Color.DimGray;
                                textBox2.Text = "Senha";
                                textBox2.UseSystemPasswordChar = false;    
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void msgError(string msg)
        {
            label1.Text = " " + msg;
            label1.Visible = true;
        }
    }

}

