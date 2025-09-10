namespace Agenda.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // Declaração dos nossos componentes
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtBusca = new System.Windows.Forms.TextBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnExportarCsv = new System.Windows.Forms.Button();
            this.btnImportarCsv = new System.Windows.Forms.Button();
            this.btnExportarJson = new System.Windows.Forms.Button();
            this.btnImportarJson = new System.Windows.Forms.Button();
            this.dgvContatos = new System.Windows.Forms.DataGridView();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblBusca = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContatos)).BeginInit();
            this.SuspendLayout();

            // Configuração do txtNome
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(12, 15);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(43, 15);
            this.lblNome.Text = "Nome:";
            this.txtNome.Location = new System.Drawing.Point(70, 12);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(200, 23);

            // Configuração do lblTelefone
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(12, 45);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(54, 15);
            this.lblTelefone.Text = "Telefone:";
            this.txtTelefone.Location = new System.Drawing.Point(70, 42);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(200, 23);

            // Configuração do lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 75);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 15);
            this.lblEmail.Text = "E-mail:";
            this.txtEmail.Location = new System.Drawing.Point(70, 72);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 23);

            // Configuração do btnAdicionar
            this.btnAdicionar.Location = new System.Drawing.Point(280, 71);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(100, 23);
            this.btnAdicionar.Text = "Adicionar";

            // Configuração do lblBusca
            this.lblBusca.AutoSize = true;
            this.lblBusca.Location = new System.Drawing.Point(12, 120);
            this.lblBusca.Name = "lblBusca";
            this.lblBusca.Size = new System.Drawing.Size(42, 15);
            this.lblBusca.Text = "Busca:";
            this.txtBusca.Location = new System.Drawing.Point(70, 117);
            this.txtBusca.Name = "txtBusca";
            this.txtBusca.Size = new System.Drawing.Size(310, 23);

            // Configuração do dgvContatos
            this.dgvContatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContatos.Location = new System.Drawing.Point(12, 150);
            this.dgvContatos.Name = "dgvContatos";
            this.dgvContatos.Size = new System.Drawing.Size(560, 250);
            this.dgvContatos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));


            // Configuração dos botões de Import/Export
            this.btnImportarCsv.Location = new System.Drawing.Point(12, 410);
            this.btnImportarCsv.Name = "btnImportarCsv";
            this.btnImportarCsv.Size = new System.Drawing.Size(100, 23);
            this.btnImportarCsv.Text = "Importar CSV";

            this.btnExportarCsv.Location = new System.Drawing.Point(122, 410);
            this.btnExportarCsv.Name = "btnExportarCsv";
            this.btnExportarCsv.Size = new System.Drawing.Size(100, 23);
            this.btnExportarCsv.Text = "Exportar CSV";

            this.btnImportarJson.Location = new System.Drawing.Point(232, 410);
            this.btnImportarJson.Name = "btnImportarJson";
            this.btnImportarJson.Size = new System.Drawing.Size(100, 23);
            this.btnImportarJson.Text = "Importar JSON";

            this.btnExportarJson.Location = new System.Drawing.Point(342, 410);
            this.btnExportarJson.Name = "btnExportarJson";
            this.btnExportarJson.Size = new System.Drawing.Size(100, 23);
            this.btnExportarJson.Text = "Exportar JSON";

            // Configuração do formulário principal
            this.ClientSize = new System.Drawing.Size(584, 441);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblTelefone);
            this.Controls.Add(this.txtTelefone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.lblBusca);
            this.Controls.Add(this.txtBusca);
            this.Controls.Add(this.dgvContatos);
            this.Controls.Add(this.btnImportarCsv);
            this.Controls.Add(this.btnExportarCsv);
            this.Controls.Add(this.btnImportarJson);
            this.Controls.Add(this.btnExportarJson);
            this.Name = "Form1";
            this.Text = "Agenda de Contatos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvContatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Declaração das variáveis dos componentes para serem acessíveis no Form1.cs
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnExportarCsv;
        private System.Windows.Forms.Button btnImportarCsv;
        private System.Windows.Forms.Button btnExportarJson;
        private System.Windows.Forms.Button btnImportarJson;
        private System.Windows.Forms.DataGridView dgvContatos;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblBusca;
    }
}