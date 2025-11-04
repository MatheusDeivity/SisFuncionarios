namespace SisFuncionarios.Views {
    partial class FormCrudProfissional {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            label1 = new Label();
            txtNome = new TextBox();
            txtTelefone = new TextBox();
            label2 = new Label();
            txtRG = new TextBox();
            label3 = new Label();
            txtEndereco = new TextBox();
            label4 = new Label();
            txtSalario = new TextBox();
            label5 = new Label();
            btnSalvar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            dgvProfissionais = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProfissionais).BeginInit();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new Point(22, 22);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 12;
            label1.Text = "Nome completo:";

            txtNome.Location = new Point(120, 19);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(300, 23);
            txtNome.TabIndex = 13;

            txtTelefone.Location = new Point(120, 58);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(300, 23);
            txtTelefone.TabIndex = 11;

            label2.AutoSize = true;
            label2.Location = new Point(22, 61);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 10;
            label2.Text = "Telefone:";

            txtRG.Location = new Point(120, 97);
            txtRG.Name = "txtRG";
            txtRG.Size = new Size(300, 23);
            txtRG.TabIndex = 9;

            label3.AutoSize = true;
            label3.Location = new Point(22, 100);
            label3.Name = "label3";
            label3.Size = new Size(25, 15);
            label3.TabIndex = 8;
            label3.Text = "RG:";

            txtEndereco.Location = new Point(120, 136);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(300, 23);
            txtEndereco.TabIndex = 7;

            label4.AutoSize = true;
            label4.Location = new Point(22, 139);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 6;
            label4.Text = "Endereço:";

            txtSalario.Location = new Point(120, 175);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(300, 23);
            txtSalario.TabIndex = 5;

            label5.AutoSize = true;
            label5.Location = new Point(22, 178);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 4;
            label5.Text = "Salário:";

            btnSalvar.Location = new Point(120, 215);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(87, 23);
            btnSalvar.TabIndex = 3;
            btnSalvar.Text = "Salvar / Editar";
            btnSalvar.Click += btnSalvar_Click;

            btnExcluir.Location = new Point(239, 215);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.Click += btnExcluir_Click;

            btnLimpar.Location = new Point(345, 215);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 1;
            btnLimpar.Text = "Limpar";
            btnLimpar.Click += btnLimpar_Click;

            dgvProfissionais.Location = new Point(25, 260);
            dgvProfissionais.Name = "dgvProfissionais";
            dgvProfissionais.ReadOnly = true;
            dgvProfissionais.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProfissionais.Size = new Size(600, 200);
            dgvProfissionais.TabIndex = 0;
            dgvProfissionais.CellClick += dgvProfissionais_CellClick;

            ClientSize = new Size(650, 480);
            Controls.Add(dgvProfissionais);
            Controls.Add(btnLimpar);
            Controls.Add(btnExcluir);
            Controls.Add(btnSalvar);
            Controls.Add(label5);
            Controls.Add(txtSalario);
            Controls.Add(label4);
            Controls.Add(txtEndereco);
            Controls.Add(label3);
            Controls.Add(txtRG);
            Controls.Add(label2);
            Controls.Add(txtTelefone);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Name = "FormCrudProfissional";
            Text = "Cadastrar Profissional";
            ((System.ComponentModel.ISupportInitialize)dgvProfissionais).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private TextBox txtTelefone;
        private Label label2;
        private TextBox txtRG;
        private Label label3;
        private TextBox txtEndereco;
        private Label label4;
        private TextBox txtSalario;
        private Label label5;
        private Button btnSalvar;
        private Button btnExcluir;
        private Button btnLimpar;
        private DataGridView dgvProfissionais;
    }
}
