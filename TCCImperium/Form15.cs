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
    public partial class Form15 : Form
    {
        public string sql;
        public string mostrar;
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter adaptador;
        DataTable dados;
        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form15()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();   
            form13.Show();
            this.Hide();
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tb_id.Text.Trim(), out int usuId))
            {
                MessageBox.Show("ID inválido.");
                return;
            }

            // 2) validar salário (aceita vírgula pt-BR)
            if (!decimal.TryParse(tb_salario.Text.Trim(),
                NumberStyles.Any,
                new CultureInfo("pt-BR"),
                out decimal salario))
            {
                MessageBox.Show("Salário inválido.");
                return;
            }

            // 3) pegar cargo e data
            string cargo = txtCargo.Text.Trim();
            
           // <-- seu DateTimePicker

            // 4) UPDATE com parâmetros (NÃO concatena)
            string sql = @"
        UPDATE funcionario
        SET FunSalario = @salario,
            
            FunCargo = @cargo
        WHERE UsuId = @id;";

            try
            {
                using (var conexao = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.Add("@salario", MySqlDbType.Decimal).Value = salario;                    
                    cmd.Parameters.Add("@cargo", MySqlDbType.VarChar).Value = cargo;
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = usuId;

                    conexao.Open();
                    int linhas = cmd.ExecuteNonQuery();

                    if (linhas == 0)
                        MessageBox.Show("Nenhum registro foi atualizado. Verifique o ID.");
                    else
                        MessageBox.Show("Dados atualizados com sucesso!");
                }

                Listar(); // se esse método recarrega o grid, ok

                // Limpar campos (opcional)
                tb_salario.Clear();
                tb_id.Clear();
                txtCargo.Clear();
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message + "\n\nDetalhes: " + (erro.InnerException?.Message ?? "sem detalhes"),
                    "Erro ao atualizar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        public void Listar()
        {
            conexao = new MySqlConnection("server=localhost; user=root; password= ; database=imperium");//Cria uma nova conexão com o banco de dados MySQL, fornecendo informações como o servidor (localhost), usuário (root), senha (vazia) e o nome do banco de dados (usuario).

            sql = "SELECT * FROM funcionario";//Define a instrução SQL que irá buscar todos os dados da tabela funcionario.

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
            dataGridView1.Columns[1].HeaderText = "FunSalario";
            dataGridView1.Columns[2].HeaderText = "FunDataAdmssao";
            dataGridView1.Columns[3].HeaderText = "FunCargo";            

            //Modifica o texto do cabeçalho de cada coluna para descritivos mais legíveis (por exemplo, "Código", "Nome", etc.).

            //Largura das colunas
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 100;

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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Sempre pega o UsuId da primeira coluna
                string mostrar = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Monta a query para trazer todos os dados do usuário
                string sql = "SELECT * FROM funcionario WHERE UsuId = @id";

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
                                tb_salario.Text = r["FunSalario"].ToString();                                
                                txtCargo.Text = r["FunCargo"].ToString();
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                tb_pesq.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> colunas = new List<string>();
            if (rd_cargo.Checked) colunas.Add("FunCargo");      
            if (rd_data.Checked) colunas.Add("FunDataAdmissao"); 
            if (rd_salario.Checked) colunas.Add("FunSalario"); 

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
                        where = "WHERE UsuID = @UsuId"; // filtro por UsuId
                        parametros.Add(new MySqlParameter("@UsuId", UsuId)); // adiciona parâmetro seguro
                    }
                    else
                    {
                        MessageBox.Show("Digite um número válido para o UsuId.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // sai do método se não for número
                    }
                }
            }

            // ---------- 4. Monta a query final ----------
            string filtroCargo = "FunCargo IN ('funcionario','gerente')";

            // se 'where' já vem com "WHERE ..." então concatena com AND.
            // se 'where' vier vazio, cria o WHERE do zero.
            string whereFinal;
            if (string.IsNullOrWhiteSpace(where))
                whereFinal = "WHERE " + filtroCargo;
            else
                whereFinal = where + " AND " + filtroCargo;

            string sql = $"SELECT {selecionar} FROM funcionario {whereFinal} ORDER BY FunCargo ASC;";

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

        private void Form15_Load(object sender, EventArgs e)
        {
            Listar();
        }
    }
    }
