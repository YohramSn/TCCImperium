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
    public partial class Form11 : Form
    {
        private int _printRowIndex = 0;      // controla qual linha do grid está imprimindo
        private int _pageNumber = 1;

        private string connectionString =
            "Server=localhost;Database=imperium;Uid=root;Pwd=;";
        public Form11()
        {
            InitializeComponent();
            printDocument1.PrintPage += printDocument1_PrintPage;
            printDocument1.BeginPrint += printDocument1_BeginPrint;

            // configura o preview dialog
            printPreviewDialog1.Document = printDocument1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime ini = dtpInicio.Value.Date;
            DateTime fim = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1); // até o fim do dia

            CarregarMovimentos(ini, fim);
            CalcularTotais(ini, fim);
        }
        private void CarregarMovimentos(DateTime ini, DateTime fim)
        {
            string sql = @"
                SELECT
                    CaxMovId,
                    CaxMovDataHora    AS 'Data',
                    CaxMovTipo        AS 'Tipo',
                    CaxMovDescricao   AS 'Descrição',
                    CaxMovValor       AS 'Valor'                    
                FROM CaixaMovimento
                WHERE CaxMovDataHora BETWEEN @ini AND @fim
                ORDER BY CaxMovDataHora;";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var da = new MySqlDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@ini", ini);
                    da.SelectCommand.Parameters.AddWithValue("@fim", fim);

                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvMovimentos.DataSource = dt;

                    // algumas configurações visuais básicas
                    if (dgvMovimentos.Columns.Count > 0)
                    {
                        dgvMovimentos.Columns["CaxMovId"].Visible = false; // esconde ID, se quiser
                        dgvMovimentos.Columns["Valor"].DefaultCellStyle.Format = "C2";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar movimentos:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CalcularTotais(DateTime ini, DateTime fim)
        {
            string sql = @"
                SELECT
                    SUM(CASE WHEN CaxMovTipo = 'ENTRADA' THEN CaxMovValor ELSE 0 END) AS TotalEntradas,
                    SUM(CASE WHEN CaxMovTipo = 'SAIDA'   THEN CaxMovValor ELSE 0 END) AS TotalSaidas
                FROM CaixaMovimento
                WHERE CaxMovDataHora BETWEEN @ini AND @fim;";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ini", ini);
                    cmd.Parameters.AddWithValue("@fim", fim);

                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            decimal totalE = r.IsDBNull(0) ? 0 : r.GetDecimal(0);
                            decimal totalS = r.IsDBNull(1) ? 0 : r.GetDecimal(1);
                            decimal saldo = totalE - totalS;

                            lblTotalEntradas.Text = $"Entradas: {totalE:C2}";
                            lblTotalSaidas.Text = $"Saídas: {totalS:C2}";
                            lblSaldo.Text = $"Saldo: {saldo:C2}";
                        }
                        else
                        {
                            lblTotalEntradas.Text = "Entradas: R$ 0,00";
                            lblTotalSaidas.Text = "Saídas: R$ 0,00";
                            lblSaldo.Text = "Saldo: R$ 0,00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao calcular totais:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form11_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();
            this.Hide();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            _printRowIndex = 0;
            _pageNumber = 1;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int right = e.MarginBounds.Right;
            int bottom = e.MarginBounds.Bottom;

            int y = top;

            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontSub = new Font("Arial", 10, FontStyle.Regular);
            Font fontHeader = new Font("Arial", 9, FontStyle.Bold);
            Font fontCell = new Font("Arial", 9, FontStyle.Regular);

            try
            {
                // ... seu código de impressão aqui ...
                e.Graphics.DrawString("Fluxo de Caixa", fontTitle, Brushes.Black, left, y);
                y += 30;
                string periodo = $"Período: {dtpInicio.Value:dd/MM/yyyy} até {dateTimePicker2.Value:dd/MM/yyyy}";
                e.Graphics.DrawString(periodo, fontSub, Brushes.Black, left, y);
                y += 18;

                // Totais (labels do seu form)
                e.Graphics.DrawString(lblTotalEntradas.Text, fontSub, Brushes.Black, left, y); y += 16;
                e.Graphics.DrawString(lblTotalSaidas.Text, fontSub, Brushes.Black, left, y); y += 16;
                e.Graphics.DrawString(lblSaldo.Text, fontSub, Brushes.Black, left, y); y += 22;

                // linha separadora
                e.Graphics.DrawLine(Pens.Black, left, y, right, y);
                y += 10;

                // ===== Tabela =====
                // escolher quais colunas imprimir (todas visíveis)
                var cols = new System.Collections.Generic.List<DataGridViewColumn>();
                foreach (DataGridViewColumn c in dgvMovimentos.Columns)
                    if (c.Visible) cols.Add(c);

                // largura proporcional por coluna
                int totalGridWidth = 0;
                foreach (var c in cols) totalGridWidth += c.Width;

                // calcula as larguras na área de impressão
                int printableWidth = right - left;
                int[] colWidths = new int[cols.Count];
                for (int i = 0; i < cols.Count; i++)
                {
                    colWidths[i] = (int)Math.Floor((cols[i].Width / (double)totalGridWidth) * printableWidth);
                    if (colWidths[i] < 60) colWidths[i] = 60; // mínimo
                }

                // imprime cabeçalho da tabela
                int x = left;
                int headerHeight = 22;
                for (int i = 0; i < cols.Count; i++)
                {
                    var rect = new Rectangle(x, y, colWidths[i], headerHeight);
                    e.Graphics.FillRectangle(Brushes.LightGray, rect);
                    e.Graphics.DrawRectangle(Pens.Black, rect);
                    e.Graphics.DrawString(cols[i].HeaderText, fontHeader, Brushes.Black,
                        new RectangleF(rect.X + 3, rect.Y + 4, rect.Width - 6, rect.Height - 6));
                    x += colWidths[i];
                }
                y += headerHeight;

                // imprime linhas até acabar a página
                int rowHeight = 20;
                while (_printRowIndex < dgvMovimentos.Rows.Count)
                {
                    var row = dgvMovimentos.Rows[_printRowIndex];
                    if (row.IsNewRow) { _printRowIndex++; continue; }

                    // se não couber mais na página, quebra
                    if (y + rowHeight > bottom - 30)
                    {
                        e.HasMorePages = true;
                        _pageNumber++;
                        return;
                    }

                    x = left;

                    for (int i = 0; i < cols.Count; i++)
                    {
                        var col = cols[i];
                        var value = row.Cells[col.Index].Value?.ToString() ?? "";

                        var rect = new Rectangle(x, y, colWidths[i], rowHeight);
                        e.Graphics.DrawRectangle(Pens.Black, rect);

                        // alinhamento simples: se for "Valor", alinha à direita
                        bool isValor = col.HeaderText.ToLower().Contains("valor");
                        var sf = new StringFormat
                        {
                            LineAlignment = StringAlignment.Center,
                            Alignment = isValor ? StringAlignment.Far : StringAlignment.Near
                        };

                        var paddingRect = new RectangleF(rect.X + 3, rect.Y + 1, rect.Width - 6, rect.Height - 2);
                        e.Graphics.DrawString(value, fontCell, Brushes.Black, paddingRect, sf);

                        x += colWidths[i];
                    }

                    y += rowHeight;
                    _printRowIndex++;
                }

                // Rodapé com numeração
                e.Graphics.DrawString($"Página {_pageNumber}", fontSub, Brushes.Black, left, bottom - 20);

                e.HasMorePages = false;
            }
            finally
            {
                fontTitle.Dispose();
                fontSub.Dispose();
                fontHeader.Dispose();
                fontCell.Dispose();
            }

            // ===== Cabeçalho =====


            
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvMovimentos.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para imprimir.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // abre a pré-visualização
            printPreviewDialog1.WindowState = FormWindowState.Maximized;
            printPreviewDialog1.ShowDialog();
        }
    }
}
