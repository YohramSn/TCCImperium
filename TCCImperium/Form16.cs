using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCCImperium
{
    public partial class Form16 : Form
    {
        MySqlConnection conexao;
        MySqlCommand cmd;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        DataTable dados;
        string sql;
        int funcao;

        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form16()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form17 form17 = new Form17();
            form17.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string sql = @"
INSERT INTO roupa
    (RoupaNome, RoupaModelUrl, RoupaImgUrl, RoupaValor, CatRId)
VALUES
    (@nome, @modelo, @imagem, @valor, @cat);";

            try
            {
                // valida valor
                if (!decimal.TryParse(tb_valor.Text.Trim(),
                    NumberStyles.Any,
                    new CultureInfo("pt-BR"),
                    out decimal valor))
                {
                    MessageBox.Show("Valor inválido.");
                    tb_valor.Focus();
                    return;
                }

                // valida categoria (id)
                if (!int.TryParse(tb_cate.Text.Trim(), out int catId))
                {
                    MessageBox.Show("Categoria inválida (informe o ID numérico).");
                    tb_cate.Focus();
                    return;
                }

                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@nome", MySqlDbType.VarChar).Value = tb_nome.Text.Trim();
                    cmd.Parameters.Add("@modelo", MySqlDbType.VarChar).Value = tb_modelo.Text.Trim();
                    cmd.Parameters.Add("@imagem", MySqlDbType.VarChar).Value = tb_imagem.Text.Trim();
                    cmd.Parameters.Add("@valor", MySqlDbType.Decimal).Value = valor;     // ✅ decimal
                    cmd.Parameters.Add("@cat", MySqlDbType.Int32).Value = catId;         // ✅ int

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Dados salvos com sucesso!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException mex) when (mex.Number == 1062)
            {
                MessageBox.Show("Já existe um cadastro com esse dado único (ex: imagem ou nome).",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            tb_nome.Clear();
            tb_cate.Clear();
            tb_modelo.Clear();
            tb_imagem.Clear();
            tb_valor.Clear();
            
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form18 form18 = new Form18();
            form18.Show();
            this.Hide();
        }
    }
}
