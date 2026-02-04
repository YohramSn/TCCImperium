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
    public partial class Form14 : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;;";
        public Form14()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int usuId))
            {
                MessageBox.Show("Informe um ID de funcionário válido.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            // 2) Validar cargo
            string cargo = txtCargo.Text.Trim();
            if (string.IsNullOrEmpty(cargo))
            {
                MessageBox.Show("Informe o cargo.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCargo.Focus();
                return;
            }

            // 3) Validar salário (decimal)
            string salarioTexto = txtSalario.Text.Trim();
            if (!decimal.TryParse(
                    salarioTexto.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal salario))
            {
                MessageBox.Show("Informe um salário válido.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalario.Focus();
                return;
            }

            // 4) Data de admissão
            DateTime dataAdmissao = dtpAdmissao.Value.Date;

            // 5) Comando INSERT
            string sql = @"
                INSERT INTO funcionario
                    (UsuId, FunSalario, FunDataAdmissao, FunCargo)
                VALUES
                    (@id, @salario, @dataAdmi, @cargo);";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = usuId;
                    cmd.Parameters.Add("@salario", MySqlDbType.Decimal).Value = salario;
                    cmd.Parameters.Add("@dataAdmi", MySqlDbType.Date).Value = dataAdmissao;
                    cmd.Parameters.Add("@cargo", MySqlDbType.VarChar).Value = cargo;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Salário cadastrado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // se quiser limpar os campos:
                // txtCargo.Clear();
                // txtSalario.Clear();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                // 1062 = chave duplicada (por exemplo, UsuId já existe na tabela de salário)
                MessageBox.Show("Já existe um registro de salário para esse funcionário.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                // 1452 = violação de FK (UsuId não existe na tabela de usuários)
                MessageBox.Show("Esse ID de funcionário não existe. Verifique o cadastro.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar salário:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtCargo.Clear();
            txtId.Clear();  
            txtSalario.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form13 form6 = new Form13();
            form6.Show();
            this.Hide();
        }

        private void Form14_Load(object sender, EventArgs e)
        {

        }
    }
}
