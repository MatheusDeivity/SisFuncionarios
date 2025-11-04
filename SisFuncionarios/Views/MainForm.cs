using Microsoft.Extensions.DependencyInjection;
using SisFuncionarios.Model;
using SisFuncionarios.Service;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisFuncionarios.Views {
    public partial class MainForm : Form {
        private readonly IProfissionalService _service;

        public MainForm(IProfissionalService service) {
            InitializeComponent();
            _service = service;

            this.Load += async (s, e) => await CarregarProfissionaisAsync();
            this.txtHorasExtras.KeyPress += new KeyPressEventHandler(this.txtHorasExtras_KeyPress);
        }

        private async Task CarregarProfissionaisAsync() {
            var profissionais = await _service.ListarTodosAsync();
            comboProfissionais.DataSource = profissionais;
            comboProfissionais.DisplayMember = "NomeCompleto";
            comboProfissionais.ValueMember = "Id";
            comboProfissionais.SelectedIndex = -1;
        }

        private void comboProfissionais_SelectedIndexChanged(object sender, EventArgs e) {
            if (comboProfissionais.SelectedItem is Profissional p)
                txtSalario.Text = p.Salario.ToString("C");
            else
                txtSalario.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e) {
            if (comboProfissionais.SelectedItem == null) {
                MessageBox.Show("Selecione um profissional antes de calcular.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHorasExtras.Text)) {
                MessageBox.Show("Informe a quantidade de horas extras antes de calcular.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtHorasExtras.Text, out int horas)) {
                MessageBox.Show("Digite um número válido de horas extras.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboProfissionais.SelectedItem is Profissional p) {
                var total = _service.CalcularHoraExtra(p, horas);
                txtTotal.Text = total.ToString("C");
            }
        }

        private void txtHorasExtras_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
            }
        }

        private async void btnCrud_Click(object sender, EventArgs e) {
            using (var form = Program.ServiceProvider.GetRequiredService<FormCrudProfissional>()) {
                form.FormClosed += async (s, args) => await CarregarProfissionaisAsync();
                form.ShowDialog();
            }
        }


        private void LimparFormulario() {
            comboProfissionais.SelectedIndex = -1;
            txtSalario.Clear();
            txtHorasExtras.Clear();
            txtTotal.Clear();
        }

        private void btnNovoCalculo_Click(object sender, EventArgs e) {
            LimparFormulario();
        }
    }
}
