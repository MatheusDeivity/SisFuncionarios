using SisFuncionarios.Model;
using SisFuncionarios.Service;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisFuncionarios.Views {
    public partial class FormCrudProfissional : Form {
        private readonly IProfissionalService _service;
        private int profissionalId = 0;

        public FormCrudProfissional(IProfissionalService service) {
            InitializeComponent();
            _service = service;

            this.Load += async (s, e) => await CarregarTabelaAsync();

            txtNome.KeyPress += txtSomenteLetras_KeyPress;
            txtTelefone.KeyPress += txtNumerico_KeyPress;
            txtRG.KeyPress += txtNumerico_KeyPress;
            txtSalario.TextChanged += txtSalario_TextChanged;
            txtSalario.Text = "R$ 0,00";
        }

        private async Task CarregarTabelaAsync() {
            var lista = await _service.ListarTodosAsync();
            dgvProfissionais.DataSource = lista
                .Select(x => new {
                    x.Id,
                    x.NomeCompleto,
                    x.Telefone,
                    x.RG,
                    x.Endereco,
                    x.Salario
                }).ToList();
        }

        private async void btnSalvar_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text) ||
                string.IsNullOrWhiteSpace(txtRG.Text) ||
                string.IsNullOrWhiteSpace(txtEndereco.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text) ||
                txtSalario.Text == "R$ 0,00") {
                MessageBox.Show("Preencha todos os campos corretamente antes de salvar.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal salario = decimal.Parse(
                txtSalario.Text.Replace("R$", "").Trim(),
                System.Globalization.CultureInfo.GetCultureInfo("pt-BR")
            );

            if (salario <= 0) {
                MessageBox.Show("O valor do salário deve ser maior que zero.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var profissional = new Profissional {
                Id = profissionalId,
                NomeCompleto = txtNome.Text,
                Telefone = txtTelefone.Text,
                RG = txtRG.Text,
                Endereco = txtEndereco.Text,
                Salario = salario
            };

            await _service.SalvarAsync(profissional);

            MessageBox.Show("Profissional salvo com sucesso!",
                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimparCampos();
            await CarregarTabelaAsync();
        }

        private void txtSomenteLetras_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ') {
                e.Handled = true;
            }
        }

        private void txtNumerico_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
            }
        }

        private void txtSalario_TextChanged(object sender, EventArgs e) {
            string texto = txtSalario.Text.Replace("R$", "").Replace(".", "").Replace(",", "").Trim();

            if (decimal.TryParse(texto, out decimal valor)) {
                valor /= 100;
                txtSalario.TextChanged -= txtSalario_TextChanged;
                txtSalario.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "R$ {0:N2}", valor);
                txtSalario.SelectionStart = txtSalario.Text.Length;
                txtSalario.TextChanged += txtSalario_TextChanged;
            }
            else {
                txtSalario.Text = "R$ 0,00";
                txtSalario.SelectionStart = txtSalario.Text.Length;
            }
        }

        private void dgvProfissionais_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProfissionais.Rows.Count)
                return;

            DataGridViewRow row = dgvProfissionais.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            profissionalId = Convert.ToInt32(row.Cells[0].Value);
            txtNome.Text = row.Cells[1].Value?.ToString() ?? "";
            txtTelefone.Text = row.Cells[2].Value?.ToString() ?? "";
            txtRG.Text = row.Cells[3].Value?.ToString() ?? "";
            txtEndereco.Text = row.Cells[4].Value?.ToString() ?? "";
            txtSalario.Text = row.Cells[5].Value?.ToString() ?? "";
        }

        private async void btnExcluir_Click(object sender, EventArgs e) {
            if (profissionalId > 0) {
                await _service.DeletarAsync(profissionalId);
                LimparCampos();
                await CarregarTabelaAsync();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e) {
            LimparCampos();
        }

        private void LimparCampos() {
            profissionalId = 0;
            txtNome.Clear();
            txtTelefone.Clear();
            txtRG.Clear();
            txtEndereco.Clear();
            txtSalario.Text = "R$ 0,00";
        }
    }
}
