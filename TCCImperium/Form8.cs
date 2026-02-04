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
    public partial class Form8 : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form8()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string cpf = txtCpf.Text.Trim();
            string novaSenha = txtNovaSenha.Text;
            string confirmarSenha = txtConfirmarSenha.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(cpf) ||
                string.IsNullOrEmpty(novaSenha) || string.IsNullOrEmpty(confirmarSenha))
            {
                MessageBox.Show("Preencha todos os campos.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (novaSenha != confirmarSenha)
            {
                MessageBox.Show("A nova senha e a confirmação não conferem.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNovaSenha.Clear();
                txtConfirmarSenha.Clear();
                txtNovaSenha.Focus();
                return;
            }
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1) Verifica se existe usuário com esse e-mail + CPF
                    string sqlSelect = @"
                        SELECT UsuId
                        FROM usuario
                        WHERE UsuEmail = @email AND UsuCpf = @cpf
                        LIMIT 1;";

                    int usuarioId = 0;

                    using (var cmdSelect = new MySqlCommand(sqlSelect, conn))
                    {
                        cmdSelect.Parameters.AddWithValue("@email", email);
                        cmdSelect.Parameters.AddWithValue("@cpf", cpf);

                        var result = cmdSelect.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Usuário não encontrado com esse e-mail e CPF.",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        usuarioId = Convert.ToInt32(result);
                    }

                    // 2) Atualiza a senha do usuário encontrado
                    string sqlUpdate = @"
                        UPDATE usuario
                        SET UsuUID = @senha
                        WHERE UsuId = @id;";

                    using (var cmdUpdate = new MySqlCommand(sqlUpdate, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@senha", novaSenha); // (ideal: usar hash)
                        cmdUpdate.Parameters.AddWithValue("@id", usuarioId);

                        cmdUpdate.ExecuteNonQuery();
                    }

                    MessageBox.Show("Senha alterada com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    Form2 form2 = new Form2();
                    form2.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar a senha:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if(txtEmail.Text == "E-mail")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.LightGray;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if(txtEmail.Text == "")
            {
                txtEmail.Text = "E-mail";
                txtEmail.ForeColor = Color.DimGray;
            }
        }

        private void txtCpf_Enter(object sender, EventArgs e)
        {
            if(txtCpf.Text == "CPF")
            {
                txtCpf.Text = "";
                txtCpf.ForeColor = Color.LightGray;
            }
        }

        private void txtCpf_Leave(object sender, EventArgs e)
        {
            if(txtCpf.Text == "")
            {
                txtCpf.Text = "CPF";
                txtCpf.ForeColor = Color.DimGray;
            }
        }

        private void txtNovaSenha_Enter(object sender, EventArgs e)
        {
            if(txtNovaSenha.Text == "Nova Senha")
            {
                txtNovaSenha.Text = "";
                txtNovaSenha.ForeColor = Color.LightGray;
                txtNovaSenha.UseSystemPasswordChar = true;
            }
        }

        private void txtNovaSenha_Leave(object sender, EventArgs e)
        {
            if(txtNovaSenha.Text == "")
            {
                txtNovaSenha.Text = "Nova Senha";
                txtNovaSenha.ForeColor = Color.DimGray;
                txtNovaSenha.UseSystemPasswordChar = false;
            }
        }

        private void txtConfirmarSenha_Enter(object sender, EventArgs e)
        {
            if(txtConfirmarSenha.Text == "Confirmar Senha")
            {
                txtConfirmarSenha.Text = "";
                txtConfirmarSenha.ForeColor = Color.LightGray;
                txtConfirmarSenha.UseSystemPasswordChar = true;
            }
        }

        private void txtConfirmarSenha_Leave(object sender, EventArgs e)
        {
            if(txtConfirmarSenha.Text == "")
            {
                txtConfirmarSenha.Text = "Confirmar Senha";
                txtConfirmarSenha.ForeColor = Color.DimGray;
                txtConfirmarSenha.UseSystemPasswordChar = false;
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
    }
    }

