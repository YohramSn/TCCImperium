using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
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
    public partial class Form7 : Form
    {
        public string sql;
        public string mostrar;
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter adaptador;
        DataTable dados;
        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form7()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            Listar();
        }
        public void Listar()
        {
            tb_nasc.Format = DateTimePickerFormat.Custom;
            tb_nasc.CustomFormat = "yyyy/MM/dd";
            // usa connectionString declarado na classe
            conexao = new MySqlConnection(connectionString);//Cria uma nova conexão com o banco de dados MySQL, fornecendo informações como o servidor (localhost), usuário (root), senha (vazia) e o nome do banco de dados (usuario).

            sql = "SELECT * FROM Usuario Where UsuFuncao = 'CLIENTE'";//Define a instrução SQL que irá buscar todos os dados da tabela funcionario.

            try
            {
                conexao.Open(); // Abre a conexão com o banco de dados.
                comando = new MySqlCommand(sql, conexao); //Cria um comando SQL utilizando a consulta SQL e a conexão com o banco.
                adaptador = new MySqlDataAdapter(comando); //Cria um adaptador de dados para preencher um DataTable com os dados retornados da consulta.
                dados = new DataTable(); //Cria um DataTable para armazenar os dados retornados.
                adaptador.Fill(dados); //Preenche o DataTable com os resultados da consulta.
                dataGridView1.DataSource = dados; //Atribui o DataTable como a fonte de dados do controle DataGridView para exibir os dados na interface.
                FormatarDG(); //Chama o método que formata a exibição do DataGridView.

            }
            catch (Exception erro) //se ocorrer algum erro durante a execução da consulta ou da conexão, ele será capturado e exibido em uma caixa de mensagem.
            {
                MessageBox.Show(erro.Message, "Erro ao conectar ao banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally //independentemente de ter ocorrido um erro ou não.
            {
                conexao.Close(); //Garante que a conexão seja fechada
            }
        }
        public void FormatarDG()
        {
            //Formatação da legenda
            // Protege acesso caso a consulta retorne menos colunas
            if (dataGridView1.Columns == null || dataGridView1.Columns.Count == 0)
                return;

            // Ajusta títulos e larguras com base no nome real da coluna (mais seguro quando há seleção parcial)
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                switch (col.Name)
                {
                    case "UsuId":
                        col.Visible = true;
                        col.HeaderText = "UsuId";
                        col.Width = 60;
                        break;
                    case "UsuUID":
                        col.HeaderText = "UsuUID";
                        col.Width = 200;
                        break;
                    case "UsuEmail":
                        col.HeaderText = "UsuEmail";
                        col.Width = 200;
                        break;
                    case "UsuNome":
                        col.HeaderText = "UsuNome";
                        col.Width = 200;
                        break;
                    case "UsuCpf":
                        col.HeaderText = "UsuCpf";
                        col.Width = 150;
                        break;
                    case "UsuTel":
                        col.HeaderText = "UsuTel";
                        col.Width = 150;
                        break;
                    case "UsuDataNasc":
                        col.HeaderText = "UsuDataNasc";
                        col.Width = 120;
                        break;
                    case "UsuFuncao":
                        col.HeaderText = "UsuFuncao";
                        col.Width = 120;
                        break;
                    default:
                        // Mantém o nome original e aplica largura padrão
                        col.Width = Math.Min(250, Math.Max(60, col.Width));
                        break;
                }

                //Alinhamento das colunas
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //Fonte do cabeçalho
                col.HeaderCell.Style.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            }

            //Mudar cor das linhas
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightCyan;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            // Mantive a string SQL com os comentários originais, mas agora uso parâmetros e executo o comando corretamente.
            sql = "UPDATE usuario SET UsuCpf=@cpf, UsuEmail=@email, UsuTel=@tel, UsuNome=@nome, UsuDataNasc=@nasc WHERE UsuId = @id;"; //Cria uma string com um comando SQL de atualização (UPDATE) que vai atualizar o registro do funcionário na tabela funcionario. Os valores a serem atualizados são lidos dos campos de texto do formulário.

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cpf", this.tb_cpf.Text);
                        cmd.Parameters.AddWithValue("@email", this.tb_email.Text);
                        cmd.Parameters.AddWithValue("@tel", this.tb_telef.Text);
                        cmd.Parameters.AddWithValue("@nome", this.tb_nome.Text);
                        cmd.Parameters.AddWithValue("@nasc", this.tb_nasc.Text);
                        cmd.Parameters.AddWithValue("@id", this.tb_id.Text);

                        int rows = cmd.ExecuteNonQuery(); // executa o UPDATE
                        // opcional: informar sucesso/falha
                        if (rows > 0)
                        {
                            // sucesso
                        }
                    }
                }
            }
            catch (Exception erro) //Captura de erro: Se ocorrer algum erro durante o processo, ele será capturado e exibido em uma caixa de mensagem.
            {
                MessageBox.Show(erro.Message, "Erro ao conectar ao banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Listar();//Atualiza os dados na interface: Após salvar, chama o método Listar() para recarregar os dados na interface.

            tb_nome.Clear();
            tb_cpf.Clear();
            tb_telef.Clear();
            tb_email.Clear();
            tb_id.Clear();
            tb_nasc.Text = "";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                tb_pesq.Clear();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                tb_pesq.Clear();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                tb_pesq.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Monta lista de colunas a selecionar conforme checkboxes
            List<string> colunas = new List<string>();
            if (rd_nome.Checked) colunas.Add("UsuNome");      // Se marcado, incluir coluna UsuNome
            if (rd_email.Checked) colunas.Add("UsuEmail");     // Se marcado, incluir coluna UsuEmail
            if (rd_cpf.Checked) colunas.Add("UsuCpf");       // Se marcado, incluir coluna UsuCpf
            if (rd_telef.Checked) colunas.Add("UsuTel");      // Se marcado, incluir coluna UsuTel                
            if (rd_nasc.Checked) colunas.Add("UsuDataNasc");  // Se marcado, incluir coluna UsuDataNasc

            // Se nenhuma coluna foi marcada, seleciona todas (*), senão seleciona UsuId + as escolhidas
            string selecionar = colunas.Count > 0 ? "UsuId, " + string.Join(", ", colunas) : "*";

            // Monta cláusula WHERE (sempre filtra CLIENTE)
            var whereClauses = new List<string> { "UsuFuncao = 'CLIENTE'" };
            var parametros = new List<MySqlParameter>();

            if (!string.IsNullOrWhiteSpace(tb_pesq.Text))
            {
                if (radioButton1.Checked) // pesquisa por UsuId
                {
                    if (int.TryParse(tb_pesq.Text, out int UsuId))
                    {
                        whereClauses.Add("UsuId = @UsuId");
                        parametros.Add(new MySqlParameter("@UsuId", UsuId));
                    }
                    else
                    {
                        MessageBox.Show("Digite um número válido para o UsuId.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (radioButton2.Checked) // pesquisa por CPF
                {
                    whereClauses.Add("UsuCpf LIKE @cpf");
                    parametros.Add(new MySqlParameter("@cpf", tb_pesq.Text + "%"));
                }
                else if (radioButton3.Checked) // pesquisa por Nome
                {
                    whereClauses.Add("UsuNome LIKE @nome");
                    parametros.Add(new MySqlParameter("@nome", tb_pesq.Text + "%"));
                }
            }

            string where = whereClauses.Count > 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";
            string query = $"SELECT {selecionar} FROM usuario {where};";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        foreach (var p in parametros)
                            cmd.Parameters.Add(p);

                        adaptador = new MySqlDataAdapter(cmd);
                        dados = new DataTable();
                        adaptador.Fill(dados);
                        dataGridView1.DataSource = dados;
                        FormatarDG();
                    }
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao consultar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_id.Text))
            {
                MessageBox.Show("Selecione um registro para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ---------- 2. Confirmação do usuário ----------
            var resultado = MessageBox.Show("Deseja realmente excluir este usuário?", "Confirmação",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado != DialogResult.Yes) return; // se não confirmar, sai do método

            // ---------- 3. Monta a query DELETE usando parâmetro ----------
            string sql = "DELETE FROM usuario WHERE UsuId = @UsuId";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UsuId", tb_id.Text); // adiciona parâmetro seguro
                        int linhasAfetadas = cmd.ExecuteNonQuery(); // executa o DELETE e retorna qtde de linhas afetadas

                        if (linhasAfetadas > 0)
                            MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Nenhum registro foi encontrado com este UsuId.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao conectar ao banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // ---------- 4. Atualiza a lista e limpa os campos ----------
            Listar(); // Atualiza os dados na interface
            //limpa
            tb_id.Clear();
            tb_nome.Clear();
            tb_cpf.Clear();
            tb_telef.Clear();
            tb_email.Clear();            
            tb_nasc.Text = "";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Sempre pega o UsuId da primeira coluna
                string mostrar = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Monta a query para trazer todos os dados do usuário
                string sql = "SELECT * FROM usuario WHERE UsuId = @id";

                try
                {


                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        conexao.Open();
                        cmd.Parameters.AddWithValue("@id", mostrar);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                // Preenche as TextBox com os dados do banco
                                tb_id.Text = r["UsuId"].ToString();
                                tb_cpf.Text = r["UsuCpf"].ToString();
                                tb_nasc.Text = Convert.ToDateTime(r["UsuDataNasc"]).ToString("yyyy-MM-dd");                                
                                tb_email.Text = r["UsuEmail"].ToString();
                                tb_telef.Text = r["UsuTel"].ToString();
                                tb_nome.Text = r["UsuNome"].ToString();                                
                            }
                        }
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show(erro.Message, "Erro ao conectar ao banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conexao.Close();
                }
            }
        }
    }
}
