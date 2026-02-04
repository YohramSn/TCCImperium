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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace TCCImperium
{
    public partial class Form9 : Form
    {
        public string sql;
        public string mostrar;
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter adaptador;
        DataTable dados;
        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            Listar();
            tb_nasc.Format = DateTimePickerFormat.Custom;
            tb_nasc.CustomFormat = "yyyy/MM/dd";
            DateTime data = tb_nasc.Value;
            string dataFormatada = data.ToString("yyyy-MM-dd HH:mm:ss");
        }
        public void Listar()
        {
            tb_nasc.Format = DateTimePickerFormat.Custom;
            tb_nasc.CustomFormat = "yyyy/MM/dd";
            conexao = new MySqlConnection("server=localhost; user=root; password= ; database=imperium");//Cria uma nova conexão com o banco de dados MySQL, fornecendo informações como o servidor (localhost), usuário (root), senha (vazia) e o nome do banco de dados (usuario).

            sql = "SELECT * FROM estoqueproduto";//Define a instrução SQL que irá buscar todos os dados da tabela funcionario.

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
            dataGridView1.Columns[0].HeaderText = "EstProId";
            dataGridView1.Columns[1].HeaderText = "EstProQtd";
            dataGridView1.Columns[2].HeaderText = "EstProDataAtu";
            dataGridView1.Columns[3].HeaderText = "EstoId";
            dataGridView1.Columns[4].HeaderText = "RoupaId";
            
            //Modifica o texto do cabeçalho de cada coluna para descritivos mais legíveis (por exemplo, "Código", "Nome", etc.).

            //Largura das colunas
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 100;
            dataGridView1.Columns[4].Width = 70;
            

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

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            DateTime data = tb_nasc.Value;
            string dataFormatada = data.ToString("yyyy-MM-dd HH:mm:ss");
            sql = "USE imperium; UPDATE estoqueproduto SET EstProQtd='" + this.tb_quant.Text + "',EstProDataAtu='" + dataFormatada+ "' WHERE EstProId = " + tb_id.Text; //Cria uma string com um comando SQL de atualização (UPDATE) que vai atualizar o registro do funcionário na tabela funcionario. Os valores a serem atualizados são lidos dos campos de texto do formulário.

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

            tb_quant.Clear();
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
                string sql = "SELECT * FROM estoqueproduto WHERE EstProId = @id";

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
                                tb_id.Text = r["EstProId"].ToString();
                                tb_quant.Text = r["EstProQtd"].ToString();
                                tb_nasc.Text = Convert.ToDateTime(r["EstProDataAtu"]).ToString("yyyy-MM-dd");                                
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
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> colunas = new List<string>();
            if (rd_quant.Checked) colunas.Add("EstProQtd");      // Se marcado, incluir coluna UsuNome
            if (rd_data.Checked) colunas.Add("EstProDataAtu");  // Se marcado, incluir coluna UsuDataNasc

            // ---------- 2. Define quais colunas serão selecionadas na query ----------
            // Se nenhuma coluna foi marcada, seleciona todas (*), senão seleciona UsuId + as escolhidas
            string selecionar = colunas.Count > 0 ? "EstProId, " + string.Join(", ", colunas) : "*";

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
                        where = "WHERE EstProId = @EstProId"; // filtro por UsuId
                        parametros.Add(new MySqlParameter("@EstProId", UsuId)); // adiciona parâmetro seguro
                    }
                    else
                    {
                        MessageBox.Show("Digite um número válido para o ProdutoId.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // sai do método se não for número
                    }
                }
            }

            // ---------- 4. Monta a query final ----------
            string sql = $"SELECT {selecionar} FROM estoqueproduto {where} ORDER BY EstProId ASC";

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

        private void button4_Click(object sender, EventArgs e)
        {
            Form17 form17 = new Form17();
            form17.Show();
            this.Hide();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                tb_pesq.Clear();
            }
        }
    }
}
