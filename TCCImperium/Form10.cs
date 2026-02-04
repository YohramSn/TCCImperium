using MySql.Data.MySqlClient;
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
    public partial class Form10 : Form
    {
        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form10()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tipo = cbTipo.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(tipo))
            {
                MessageBox.Show("Selecione o tipo (ENTRADA ou SAÍDA).", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Descrição obrigatória
            string descricao = txtDescricao.Text.Trim();
            if (string.IsNullOrEmpty(descricao))
            {
                MessageBox.Show("Informe a descrição da despesa.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Valor
            if (!decimal.TryParse(
                    txtValor.Text.Trim().Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal valor))
            {
                MessageBox.Show("Informe um valor válido.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValor.Focus();
                return;
            }

            // Forma de pagamento
            

            // Data
            DateTime dataMov = dtpDataMov.Value;

            string sql = @"
                INSERT INTO CaixaMovimento
                    (UsuId, CaxMovDataHora, CaxMovTipo, CaxMovDescricao, CaxMovValor)
                VALUES
                    (@usuid, @data, @tipo, @desc, @valor);";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@usuId", SessaoUsuario.Id);
                    cmd.Parameters.AddWithValue("@data", dataMov);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@desc", descricao);
                    cmd.Parameters.AddWithValue("@valor", valor);
                    
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Despesa lançada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpa campos
                txtDescricao.Clear();
                txtValor.Clear();
                cbTipo.SelectedIndex = -1;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao lançar despesa:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();
            this.Hide();
        }

        private void Form10_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
    

