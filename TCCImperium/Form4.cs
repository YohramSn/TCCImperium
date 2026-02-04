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
    public partial class Form4 : Form
    {
        public string sql;
        public string mostrar;
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter adaptador;
        DataTable dados;
        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Listar();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        public void Listar()
        {
            tb_nasc.Format = DateTimePickerFormat.Custom;
            tb_nasc.CustomFormat = "yyyy/MM/dd";
            conexao = new MySqlConnection("server=localhost; user=root; password= ; database=imperium");//Cria uma nova conexão com o banco de dados MySQL, fornecendo informações como o servidor (localhost), usuário (root), senha (vazia) e o nome do banco de dados (usuario).

            sql = "SELECT * FROM Usuario Where UsuFuncao IN ('FUNCIONARIO','GERENTE')";//Define a instrução SQL que irá buscar todos os dados da tabela funcionario.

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
            dataGridView1.Columns[0].Visible = true; //Torna a primeira coluna (índice 0, que provavelmente é o código) invisível na interface.
            dataGridView1.Columns[0].HeaderText = "UsuId";
            dataGridView1.Columns[1].HeaderText = "UsuUID";
            dataGridView1.Columns[2].HeaderText = "UsuEmail";
            dataGridView1.Columns[3].HeaderText = "UsuNome";
            dataGridView1.Columns[4].HeaderText = "UsuCpf";
            dataGridView1.Columns[5].HeaderText = "UsuTel";
            dataGridView1.Columns[6].HeaderText = "UsuDataNasc";
            dataGridView1.Columns[7].HeaderText = "UsuFuncao";
            //Modifica o texto do cabeçalho de cada coluna para descritivos mais legíveis (por exemplo, "Código", "Nome", etc.).

            //Largura das colunas
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 70;
            dataGridView1.Columns[4].Width = 100;
            dataGridView1.Columns[5].Width = 200;
            dataGridView1.Columns[6].Width = 100;
            dataGridView1.Columns[7].Width = 100;                    

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                //Alinhamento das colunas
                dataGridView1.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //Mudar tipo de fonte tamanho e deixar negrito
                dataGridView1.Columns[1].HeaderCell.Style.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            }

            //Mudar cor das linhas
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightCyan;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
        }
        private void Consulta_Load(object sender, EventArgs e) //Consulta_Load: Esse método é chamado quando o formulário é carregado. 
        {
            Listar();// Ele chama o método Listar() para preencher o DataGridView com os dados da tabela funcionario.
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            sql = "USE imperium; UPDATE usuario SET UsuCpf='" + this.tb_cpf.Text + "',UsuUID='" +
                this.tb_senha.Text + "',UsuEmail='" + this.tb_email.Text + "',UsuTel='" + this.tb_telef.Text + "',UsuNome='" + 
                tb_nome.Text + "',UsuFuncao='" + this.tb_funcao.Text + "',UsuDataNasc='" + 
                this.tb_nasc.Text + "' WHERE UsuId = " + tb_id.Text; //Cria uma string com um comando SQL de atualização (UPDATE) que vai atualizar o registro do funcionário na tabela funcionario. Os valores a serem atualizados são lidos dos campos de texto do formulário.

            try
            {
                // Abre a conexão com o banco de dados.
                comando = new MySqlCommand(sql, conexao);
                adaptador = new MySqlDataAdapter(comando);// executa o comando SQL para atualizar o funcionário
                dados = new DataTable();//preenche o DataTable(embora, tecnicamente o Fill não seja necessário para um comando UPDATE).
                adaptador.Fill(dados);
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
            tb_funcao.Clear();
            tb_senha.Clear();
            tb_id.Clear();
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
                                tb_senha.Text = r["UsuUID"].ToString();
                                tb_email.Text = r["UsuEmail"].ToString();
                                tb_telef.Text = r["UsuTel"].ToString();
                                tb_nome.Text = r["UsuNome"].ToString();                                
                                tb_funcao.Text = r["UsuFuncao"].ToString();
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
                conexao.Open();

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@UsuId", tb_id.Text); // adiciona parâmetro seguro
                    int linhasAfetadas = cmd.ExecuteNonQuery(); // executa o DELETE e retorna qtde de linhas afetadas

                    if (linhasAfetadas > 0)
                        MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Nenhum registro foi encontrado com este UsuId.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            // ---------- 4. Atualiza a lista e limpa os campos ----------
            Listar(); // Atualiza os dados na interface
            //limpa
            tb_id.Clear();
            tb_nome.Clear();            
            tb_cpf.Clear();
            tb_telef.Clear();
            tb_email.Clear();
            tb_funcao.Clear();
            tb_senha.Clear();
            tb_nasc.Text = "";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                tb_pesq.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> colunas = new List<string>();
            if (rd_nome.Checked) colunas.Add("UsuNome");      // Se marcado, incluir coluna UsuNome
            if (rd_email.Checked) colunas.Add("UsuEmail");     // Se marcado, incluir coluna UsuEmail
            if (rd_cpf.Checked) colunas.Add("UsuCpf");       // Se marcado, incluir coluna UsuCpf
            if (rd_telef.Checked) colunas.Add("UsuTel");       // Se marcado, incluir coluna UsuTel
            if (rd_funcao.Checked) colunas.Add("UsuFuncao");    // Se marcado, incluir coluna UsuFuncao
            if (rd_nasc.Checked) colunas.Add("UsuDataNasc");  // Se marcado, incluir coluna UsuDataNasc

            // ---------- 2. Define quais colunas serão selecionadas na query ----------
            // Se nenhuma coluna foi marcada, seleciona todas (*), senão seleciona UsuId + as escolhidas
            string selecionar = colunas.Count > 0 ? "UsuId, " + string.Join(", ", colunas) : "*";

            // ---------- 3. Monta o filtro de pesquisa (cláusula WHERE) ----------
            string where = ""; // inicializa sem filtro
            var parametros = new List<MySqlParameter>(); // lista para parâmetros da query

            if (!string.IsNullOrWhiteSpace(tb_pesq.Text)) // se o usuário digitou algo na pesquisa
            {
                if (radioButton1.Checked) // pesquisa por UsuId
                {
                    // ---------- 3.1 Valida se o UsuId digitado é número ----------
                    if (int.TryParse(tb_pesq.Text, out int UsuId))
                    {
                        where = "WHERE UsuId = @UsuId"; // filtro por UsuId
                        parametros.Add(new MySqlParameter("@UsuId", UsuId)); // adiciona parâmetro seguro
                    }
                    else
                    {
                        MessageBox.Show("Digite um número válido para o UsuId.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // sai do método se não for número
                    }
                }
                else if (radioButton2.Checked) // pesquisa por CPF
                {
                    where = "WHERE UsuCpf LIKE @cpf";
                    parametros.Add(new MySqlParameter("@cpf", tb_pesq.Text + "%")); // busca iniciando com o texto digitado
                }
                else if (radioButton3.Checked) // pesquisa por Nome
                {
                    where = "WHERE UsuNome LIKE @nome";
                    parametros.Add(new MySqlParameter("@nome", tb_pesq.Text + "%")); // busca iniciando com o texto digitado
                }
            }

            // ---------- 4. Monta a query final ----------
            string sql = $"SELECT {selecionar} FROM usuario {where} ORDER BY UsuId ASC";

            // ---------- 5. Executa a query e popula o DataGridView ----------
            try
            {

                // abre a conexão com o banco

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    
                    // adiciona parâmetros se houver
                    if (parametros.Count > 0) cmd.Parameters.AddRange(parametros.ToArray());

                    using (var da = new MySqlDataAdapter(cmd))
                    {
                        var dt = new DataTable(); // DataTable temporário para armazenar os dados
                        da.Fill(dt);              // preenche o DataTable com os resultados da query
                        dataGridView1.DataSource = dt; // vincula o DataGridView ao DataTable
                    }
                }
            }
            catch (Exception erro) // caso ocorra algum erro na conexão ou query
            {
                MessageBox.Show(erro.Message, "Erro ao conectar ao banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conexao.Close(); // garante que a conexão será fechada
            }

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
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

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 frm6 = new Form6();
            frm6.Show();
            this.Hide();
        }
    }
}
