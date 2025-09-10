using Agenda.Core;
using System;
using System.Windows.Forms;

namespace Agenda.UI
{
    public partial class Form1 : Form
    {
        // Injeção de dependência "manual". Em projetos maiores, usaríamos um contêiner de DI.
        private readonly IContatoService _contatoService;

        public Form1()
        {
            InitializeComponent();
            _contatoService = new ContatoService();
            AtualizarGrid();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            var novoContato = new Contato(txtNome.Text, txtTelefone.Text, txtEmail.Text);
            _contatoService.AdicionarContato(novoContato);
            AtualizarGrid();
            LimparCampos();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            AtualizarGrid(txtBusca.Text);
        }

        private void AtualizarGrid(string termoBusca = null)
        {
            dgvContatos.DataSource = null;
            dgvContatos.DataSource = string.IsNullOrWhiteSpace(termoBusca)
                ? _contatoService.ObterTodosContatos()
                : _contatoService.BuscarContatos(termoBusca);
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
        }

        // Exemplo para o botão de exportar CSV
        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog() { Filter = "CSV|*.csv", ValidateNames = true })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ExportarParaCsv(sfd.FileName);
                    MessageBox.Show("Exportado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Exemplo para o botão de importar CSV
        private void btnImportarCsv_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog() { Filter = "CSV|*.csv", ValidateNames = true })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ImportarDeCsv(ofd.FileName);
                    AtualizarGrid();
                }
            }
        }
    }
}