using Agenda.Core;

namespace Agenda.UI
{
    public partial class Form1 : Form
    {
        // Declara uma instância do nosso serviço de contatos.
        // A interface IContatoService permite que a UI não dependa da implementação concreta.
        private readonly IContatoService _contatoService;

        public Form1()
        {
            // O método InitializeComponent() é definido no arquivo Form1.Designer.cs
            // e é responsável por criar e configurar todos os componentes visuais.
            InitializeComponent();

            // Instancia o serviço que contém a lógica de negócio.
            _contatoService = new ContatoService();

            // Conecta os métodos aos eventos de clique dos botões e de texto alterado.
            // Isso é o que faz os botões e a busca funcionarem.
            btnAdicionar.Click += btnAdicionar_Click;
            txtBusca.TextChanged += txtBusca_TextChanged;
            btnExportarCsv.Click += btnExportarCsv_Click;
            btnImportarCsv.Click += btnImportarCsv_Click;
            btnExportarJson.Click += btnExportarJson_Click;
            btnImportarJson.Click += btnImportarJson_Click;

            // Carrega os contatos existentes (se houver) ao iniciar a aplicação.
            AtualizarGrid();
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            try
            {
                var novoContato = new Contato(txtNome.Text, txtTelefone.Text, txtEmail.Text);
                _contatoService.AdicionarContato(novoContato);
                AtualizarGrid();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBusca_TextChanged(object? sender, EventArgs e)
        {
            AtualizarGrid(txtBusca.Text);
        }

        private void btnExportarCsv_Click(object? sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog() { Filter = "Arquivo CSV|*.csv", ValidateNames = true })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ExportarParaCsv(sfd.FileName);
                    MessageBox.Show("Exportado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImportarCsv_Click(object? sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog() { Filter = "Arquivo CSV|*.csv", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ImportarDeCsv(ofd.FileName);
                    AtualizarGrid();
                }
            }
        }

        private void btnExportarJson_Click(object? sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog() { Filter = "Arquivo JSON|*.json", ValidateNames = true })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ExportarParaJson(sfd.FileName);
                    MessageBox.Show("Exportado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImportarJson_Click(object? sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog() { Filter = "Arquivo JSON|*.json", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _contatoService.ImportarDeJson(ofd.FileName);
                    AtualizarGrid();
                }
            }
        }

        /// <summary>
        /// Atualiza o DataGridView com a lista de contatos.
        /// </summary>
        /// <param name="termoBusca">Se fornecido, filtra a lista de contatos.</param>
        private void AtualizarGrid(string? termoBusca = null)
        {
            // Para evitar um aviso de nulabilidade, usamos o operador "null-forgiving" (!)
            // É uma forma de dizer ao compilador: "Eu sei que isso pode ser nulo, mas confie em mim neste caso".
            // A outra forma seria atribuir uma nova lista vazia, mas o null é mais eficaz para forçar a atualização do componente.
            dgvContatos.DataSource = null!;

            dgvContatos.DataSource = string.IsNullOrWhiteSpace(termoBusca)
                ? _contatoService.ObterTodosContatos()
                : _contatoService.BuscarContatos(termoBusca);
        }

        /// <summary>
        /// Limpa os campos de texto do formulário.
        /// </summary>
        private void LimparCampos()
        {
            txtNome.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
        }
    }
}