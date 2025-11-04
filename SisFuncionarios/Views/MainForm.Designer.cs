namespace SisFuncionarios.Views {
    partial class MainForm {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            comboProfissionais = new ComboBox();
            label1 = new Label();
            txtSalario = new TextBox();
            label2 = new Label();
            txtHorasExtras = new TextBox();
            label3 = new Label();
            btnCalcular = new Button();
            label4 = new Label();
            txtTotal = new TextBox();
            btnCrud = new Button();
            btnNovoCalculo = new Button();
            SuspendLayout();

            comboProfissionais.DropDownStyle = ComboBoxStyle.DropDownList;
            comboProfissionais.FormattingEnabled = true;
            comboProfissionais.Location = new Point(167, 25);
            comboProfissionais.Name = "comboProfissionais";
            comboProfissionais.Size = new Size(239, 23);
            comboProfissionais.TabIndex = 0;
            comboProfissionais.SelectedIndexChanged += comboProfissionais_SelectedIndexChanged;

            label1.AutoSize = true;
            label1.Location = new Point(16, 28);
            label1.Name = "label1";
            label1.Size = new Size(145, 15);
            label1.TabIndex = 1;
            label1.Text = "Selecione um profissional:";

            txtSalario.Location = new Point(167, 63);
            txtSalario.Name = "txtSalario";
            txtSalario.ReadOnly = true;
            txtSalario.Size = new Size(239, 23);
            txtSalario.TabIndex = 2;

            label2.AutoSize = true;
            label2.Location = new Point(116, 66);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "Salário:";

            txtHorasExtras.Location = new Point(167, 101);
            txtHorasExtras.Name = "txtHorasExtras";
            txtHorasExtras.Size = new Size(239, 23);
            txtHorasExtras.TabIndex = 4;

            label3.AutoSize = true;
            label3.Location = new Point(87, 104);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 5;
            label3.Text = "Horas extras:";

            btnCalcular.Location = new Point(167, 139);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(239, 23);
            btnCalcular.TabIndex = 6;
            btnCalcular.Text = "Calcular Total";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;

            label4.AutoSize = true;
            label4.Location = new Point(52, 180);
            label4.Name = "label4";
            label4.Size = new Size(109, 15);
            label4.TabIndex = 7;
            label4.Text = "Total com extras R$";

            txtTotal.Location = new Point(167, 177);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(239, 23);
            txtTotal.TabIndex = 8;

            btnCrud.Location = new Point(275, 228);
            btnCrud.Name = "btnCrud";
            btnCrud.Size = new Size(145, 23);
            btnCrud.TabIndex = 9;
            btnCrud.Text = "Cadastrar Profissional";
            btnCrud.UseVisualStyleBackColor = true;
            btnCrud.Click += btnCrud_Click;

            btnNovoCalculo.Location = new Point(158, 228);
            btnNovoCalculo.Name = "btnNovoCalculo";
            btnNovoCalculo.Size = new Size(111, 23);
            btnNovoCalculo.TabIndex = 10;
            btnNovoCalculo.Text = "Novo Cálculo";
            btnNovoCalculo.UseVisualStyleBackColor = true;
            btnNovoCalculo.Click += btnNovoCalculo_Click;

            ClientSize = new Size(450, 279);
            Controls.Add(btnNovoCalculo);
            Controls.Add(btnCrud);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(btnCalcular);
            Controls.Add(label3);
            Controls.Add(txtHorasExtras);
            Controls.Add(label2);
            Controls.Add(txtSalario);
            Controls.Add(label1);
            Controls.Add(comboProfissionais);
            Name = "Form1";
            Text = "Cálculo de Hora Extra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboProfissionais;
        private Label label1;
        private TextBox txtSalario;
        private Label label2;
        private TextBox txtHorasExtras;
        private Label label3;
        private Button btnCalcular;
        private Label label4;
        private TextBox txtTotal;
        private Button btnCrud;
        private Button btnNovoCalculo;
    }
}
