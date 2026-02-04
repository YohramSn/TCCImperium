namespace TCCImperium
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_pesq = new System.Windows.Forms.TextBox();
            this.rd_nome = new System.Windows.Forms.CheckBox();
            this.rd_email = new System.Windows.Forms.CheckBox();
            this.rd_cpf = new System.Windows.Forms.CheckBox();
            this.rd_telef = new System.Windows.Forms.CheckBox();
            this.rd_funcao = new System.Windows.Forms.CheckBox();
            this.rd_nasc = new System.Windows.Forms.CheckBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tb_nome = new System.Windows.Forms.TextBox();
            this.tb_email = new System.Windows.Forms.TextBox();
            this.tb_cpf = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tb_telef = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tb_senha = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tb_nasc = new System.Windows.Forms.DateTimePicker();
            this.tb_id = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tb_funcao = new System.Windows.Forms.TextBox();
            this.btn_salvar = new System.Windows.Forms.Button();
            this.btn_excluir = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30.25F);
            this.label1.Location = new System.Drawing.Point(413, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(495, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Listagem de Funcionários";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label2.Location = new System.Drawing.Point(12, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pesquisar:";
            // 
            // tb_pesq
            // 
            this.tb_pesq.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_pesq.Location = new System.Drawing.Point(132, 182);
            this.tb_pesq.Name = "tb_pesq";
            this.tb_pesq.Size = new System.Drawing.Size(257, 31);
            this.tb_pesq.TabIndex = 2;
            // 
            // rd_nome
            // 
            this.rd_nome.AutoSize = true;
            this.rd_nome.BackColor = System.Drawing.Color.Transparent;
            this.rd_nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_nome.Location = new System.Drawing.Point(497, 175);
            this.rd_nome.Name = "rd_nome";
            this.rd_nome.Size = new System.Drawing.Size(87, 29);
            this.rd_nome.TabIndex = 3;
            this.rd_nome.Text = "Nome";
            this.rd_nome.UseVisualStyleBackColor = false;
            // 
            // rd_email
            // 
            this.rd_email.AutoSize = true;
            this.rd_email.BackColor = System.Drawing.Color.Transparent;
            this.rd_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_email.Location = new System.Drawing.Point(609, 175);
            this.rd_email.Name = "rd_email";
            this.rd_email.Size = new System.Drawing.Size(91, 29);
            this.rd_email.TabIndex = 4;
            this.rd_email.Text = "E-mail";
            this.rd_email.UseVisualStyleBackColor = false;
            // 
            // rd_cpf
            // 
            this.rd_cpf.AutoSize = true;
            this.rd_cpf.BackColor = System.Drawing.Color.Transparent;
            this.rd_cpf.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_cpf.Location = new System.Drawing.Point(718, 175);
            this.rd_cpf.Name = "rd_cpf";
            this.rd_cpf.Size = new System.Drawing.Size(73, 29);
            this.rd_cpf.TabIndex = 5;
            this.rd_cpf.Text = "CPF";
            this.rd_cpf.UseVisualStyleBackColor = false;
            // 
            // rd_telef
            // 
            this.rd_telef.AutoSize = true;
            this.rd_telef.BackColor = System.Drawing.Color.Transparent;
            this.rd_telef.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_telef.Location = new System.Drawing.Point(808, 175);
            this.rd_telef.Name = "rd_telef";
            this.rd_telef.Size = new System.Drawing.Size(115, 29);
            this.rd_telef.TabIndex = 6;
            this.rd_telef.Text = "Telefone";
            this.rd_telef.UseVisualStyleBackColor = false;
            // 
            // rd_funcao
            // 
            this.rd_funcao.AutoSize = true;
            this.rd_funcao.BackColor = System.Drawing.Color.Transparent;
            this.rd_funcao.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_funcao.Location = new System.Drawing.Point(929, 175);
            this.rd_funcao.Name = "rd_funcao";
            this.rd_funcao.Size = new System.Drawing.Size(103, 29);
            this.rd_funcao.TabIndex = 7;
            this.rd_funcao.Text = "Função";
            this.rd_funcao.UseVisualStyleBackColor = false;
            // 
            // rd_nasc
            // 
            this.rd_nasc.AutoSize = true;
            this.rd_nasc.BackColor = System.Drawing.Color.Transparent;
            this.rd_nasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.rd_nasc.Location = new System.Drawing.Point(1047, 175);
            this.rd_nasc.Name = "rd_nasc";
            this.rd_nasc.Size = new System.Drawing.Size(222, 29);
            this.rd_nasc.TabIndex = 8;
            this.rd_nasc.Text = "Data de nascimento";
            this.rd_nasc.UseVisualStyleBackColor = false;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.BackColor = System.Drawing.Color.Transparent;
            this.radioButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.radioButton1.Location = new System.Drawing.Point(17, 138);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(50, 29);
            this.radioButton1.TabIndex = 9;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "ID";
            this.radioButton1.UseVisualStyleBackColor = false;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.BackColor = System.Drawing.Color.Transparent;
            this.radioButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.radioButton2.Location = new System.Drawing.Point(78, 138);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(72, 29);
            this.radioButton2.TabIndex = 10;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "CPF";
            this.radioButton2.UseVisualStyleBackColor = false;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.BackColor = System.Drawing.Color.Transparent;
            this.radioButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.radioButton3.Location = new System.Drawing.Point(156, 138);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(86, 29);
            this.radioButton3.TabIndex = 11;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "Nome";
            this.radioButton3.UseVisualStyleBackColor = false;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(17, 252);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(1322, 199);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::TCCImperium.Properties.Resources.browser_1286019;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(413, 166);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(48, 48);
            this.button1.TabIndex = 13;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label3.Location = new System.Drawing.Point(24, 465);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 25);
            this.label3.TabIndex = 14;
            this.label3.Text = "Nome:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label4.Location = new System.Drawing.Point(24, 509);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 25);
            this.label4.TabIndex = 15;
            this.label4.Text = "E-mail:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label5.Location = new System.Drawing.Point(24, 556);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "CPF:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label6.Location = new System.Drawing.Point(24, 606);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(209, 25);
            this.label6.TabIndex = 17;
            this.label6.Text = "Data de nascimento:";
            // 
            // tb_nome
            // 
            this.tb_nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_nome.Location = new System.Drawing.Point(104, 465);
            this.tb_nome.Name = "tb_nome";
            this.tb_nome.Size = new System.Drawing.Size(335, 31);
            this.tb_nome.TabIndex = 18;
            // 
            // tb_email
            // 
            this.tb_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_email.Location = new System.Drawing.Point(104, 506);
            this.tb_email.Name = "tb_email";
            this.tb_email.Size = new System.Drawing.Size(335, 31);
            this.tb_email.TabIndex = 19;
            // 
            // tb_cpf
            // 
            this.tb_cpf.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_cpf.Location = new System.Drawing.Point(104, 554);
            this.tb_cpf.Name = "tb_cpf";
            this.tb_cpf.Size = new System.Drawing.Size(335, 31);
            this.tb_cpf.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label9.Location = new System.Drawing.Point(541, 556);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 25);
            this.label9.TabIndex = 23;
            this.label9.Text = "Telefone:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // tb_telef
            // 
            this.tb_telef.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_telef.Location = new System.Drawing.Point(721, 554);
            this.tb_telef.Name = "tb_telef";
            this.tb_telef.Size = new System.Drawing.Size(335, 31);
            this.tb_telef.TabIndex = 26;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label10.Location = new System.Drawing.Point(541, 507);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 25);
            this.label10.TabIndex = 27;
            this.label10.Text = "Senha:";
            // 
            // tb_senha
            // 
            this.tb_senha.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_senha.Location = new System.Drawing.Point(721, 504);
            this.tb_senha.Name = "tb_senha";
            this.tb_senha.Size = new System.Drawing.Size(335, 31);
            this.tb_senha.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label11.Location = new System.Drawing.Point(551, 606);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(38, 25);
            this.label11.TabIndex = 29;
            this.label11.Text = "ID:";
            // 
            // tb_nasc
            // 
            this.tb_nasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_nasc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tb_nasc.Location = new System.Drawing.Point(239, 604);
            this.tb_nasc.Name = "tb_nasc";
            this.tb_nasc.Size = new System.Drawing.Size(200, 31);
            this.tb_nasc.TabIndex = 30;
            // 
            // tb_id
            // 
            this.tb_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_id.Location = new System.Drawing.Point(730, 606);
            this.tb_id.Name = "tb_id";
            this.tb_id.Size = new System.Drawing.Size(115, 31);
            this.tb_id.TabIndex = 31;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.label12.Location = new System.Drawing.Point(541, 468);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 25);
            this.label12.TabIndex = 32;
            this.label12.Text = "Função:";
            // 
            // tb_funcao
            // 
            this.tb_funcao.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.tb_funcao.Location = new System.Drawing.Point(721, 465);
            this.tb_funcao.Name = "tb_funcao";
            this.tb_funcao.Size = new System.Drawing.Size(189, 31);
            this.tb_funcao.TabIndex = 33;
            // 
            // btn_salvar
            // 
            this.btn_salvar.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_salvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_salvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.btn_salvar.Location = new System.Drawing.Point(1147, 507);
            this.btn_salvar.Name = "btn_salvar";
            this.btn_salvar.Size = new System.Drawing.Size(94, 45);
            this.btn_salvar.TabIndex = 34;
            this.btn_salvar.Text = "Alterar";
            this.btn_salvar.UseVisualStyleBackColor = false;
            this.btn_salvar.Click += new System.EventHandler(this.btn_salvar_Click);
            // 
            // btn_excluir
            // 
            this.btn_excluir.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_excluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_excluir.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.btn_excluir.Location = new System.Drawing.Point(1147, 572);
            this.btn_excluir.Name = "btn_excluir";
            this.btn_excluir.Size = new System.Drawing.Size(94, 45);
            this.btn_excluir.TabIndex = 35;
            this.btn_excluir.Text = "Excluir";
            this.btn_excluir.UseVisualStyleBackColor = false;
            this.btn_excluir.Click += new System.EventHandler(this.btn_excluir_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.button4.BackgroundImage = global::TCCImperium.Properties.Resources.go_back_2997901;
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
            this.button4.Location = new System.Drawing.Point(1185, 22);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(61, 45);
            this.button4.TabIndex = 36;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::TCCImperium.Properties.Resources.listar3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1269, 677);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btn_excluir);
            this.Controls.Add(this.btn_salvar);
            this.Controls.Add(this.tb_funcao);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.tb_id);
            this.Controls.Add(this.tb_nasc);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.tb_senha);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tb_telef);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tb_cpf);
            this.Controls.Add(this.tb_email);
            this.Controls.Add(this.tb_nome);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.radioButton3);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.rd_nasc);
            this.Controls.Add(this.rd_funcao);
            this.Controls.Add(this.rd_telef);
            this.Controls.Add(this.rd_cpf);
            this.Controls.Add(this.rd_email);
            this.Controls.Add(this.rd_nome);
            this.Controls.Add(this.tb_pesq);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1285, 716);
            this.MinimumSize = new System.Drawing.Size(1285, 716);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultar ";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_pesq;
        private System.Windows.Forms.CheckBox rd_nome;
        private System.Windows.Forms.CheckBox rd_email;
        private System.Windows.Forms.CheckBox rd_cpf;
        private System.Windows.Forms.CheckBox rd_telef;
        private System.Windows.Forms.CheckBox rd_funcao;
        private System.Windows.Forms.CheckBox rd_nasc;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tb_nome;
        private System.Windows.Forms.TextBox tb_email;
        private System.Windows.Forms.TextBox tb_cpf;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tb_telef;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tb_senha;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker tb_nasc;
        private System.Windows.Forms.TextBox tb_id;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tb_funcao;
        private System.Windows.Forms.Button btn_salvar;
        private System.Windows.Forms.Button btn_excluir;
        private System.Windows.Forms.Button button4;
    }
}