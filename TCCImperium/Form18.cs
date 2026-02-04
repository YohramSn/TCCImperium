using Google.Protobuf.WellKnownTypes;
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
using System.Windows.Forms.VisualStyles;

namespace TCCImperium
{
    public partial class Form18 : Form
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
        public Form18()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form16 form16 = new Form16();
            form16.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = @"
            INSERT INTO catroupa
                   (CatRSexo, CatRTipo, CatRSessao)
                   VALUES
                   (@sexo, @tipo, @sessao);";
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@sexo", MySqlDbType.VarChar).Value = tb_sexo.Text.Trim();
                    cmd.Parameters.Add("@tipo", MySqlDbType.VarChar).Value = tb_tipo.Text.Trim();
                    cmd.Parameters.Add("@sessao", MySqlDbType.VarChar).Value = tb_sessao.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Dados salvos com sucesso!", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            tb_sessao.Clear();
            tb_sexo.Clear();    
            tb_tipo.Clear();
            Listar();
        }
        public void Listar()
        {
            conexao = new MySqlConnection("server=localhost; user=root; password= ; database=imperium");//Cria uma nova conexão com o banco de dados MySQL, fornecendo informações como o servidor (localhost), usuário (root), senha (vazia) e o nome do banco de dados (usuario).

            sql = "SELECT * FROM catroupa";//Define a instrução SQL que irá buscar todos os dados da tabela funcionario.

            try
            {
                conexao.Open(); // Abre a conexão com o banco de dados.
                cmd = new MySqlCommand(sql, conexao); //Cria um comando SQL utilizando a consulta SQL e a conexão com o banco.
                da = new MySqlDataAdapter(cmd); //Cria um adaptador de dados para preencher um DataTable com os dados retornados da consulta.
                dados = new DataTable(); //Cria um DataTable para armazenar os dados retornados.
                da.Fill(dados); //Preenche o DataTable com os resultados da consulta.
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
            dataGridView1.Columns[0].HeaderText = "CatRId";
            dataGridView1.Columns[1].HeaderText = "CatRSexo";
            dataGridView1.Columns[2].HeaderText = "CatRTipo";
            dataGridView1.Columns[3].HeaderText = "CatRSessao";

            //Modifica o texto do cabeçalho de cada coluna para descritivos mais legíveis (por exemplo, "Código", "Nome", etc.).

            //Largura das colunas
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 200;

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

        private void Form18_Load(object sender, EventArgs e)
        {
            Listar();
        }
    }
}
