using System.Drawing;
using System.Windows.Forms;

namespace CadastroAlunos.UI
{
    partial class CadastroAlunosForm
    {
        private System.ComponentModel.IContainer components = null;

        // Declaração dos componentes
        private TextBox txtNome;
        private TextBox txtMatricula;
        private TextBox txtEmail;
        private TextBox txtCurso;
        private Button btnSalvar;
        private Button btnRemover;
        private DataGridView dgvAlunos;
        private Label lblNome;
        private Label lblMatricula;
        private Label lblEmail;
        private Label lblCurso;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNome = new TextBox();
            this.txtMatricula = new TextBox();
            this.txtEmail = new TextBox();
            this.txtCurso = new TextBox();
            this.btnSalvar = new Button();
            this.btnRemover = new Button();
            this.dgvAlunos = new DataGridView();
            this.lblNome = new Label();
            this.lblMatricula = new Label();
            this.lblEmail = new Label();
            this.lblCurso = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).BeginInit();
            this.SuspendLayout();

            // Configurações do Form
            this.Text = "Cadastro de Alunos - Sistema Moderno";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // Labels
            this.lblNome.Text = "Nome Completo:"; this.lblNome.Location = new Point(20, 20); this.lblNome.AutoSize = true; this.lblNome.ForeColor = Color.FromArgb(47, 54, 64);
            this.lblMatricula.Text = "Matrícula:"; this.lblMatricula.Location = new Point(400, 20); this.lblMatricula.AutoSize = true; this.lblMatricula.ForeColor = Color.FromArgb(47, 54, 64);
            this.lblEmail.Text = "E-mail:"; this.lblEmail.Location = new Point(20, 80); this.lblEmail.AutoSize = true; this.lblEmail.ForeColor = Color.FromArgb(47, 54, 64);
            this.lblCurso.Text = "Curso:"; this.lblCurso.Location = new Point(400, 80); this.lblCurso.AutoSize = true; this.lblCurso.ForeColor = Color.FromArgb(47, 54, 64);

            // TextBoxes
            this.txtNome.Location = new Point(20, 40); this.txtNome.Size = new Size(350, 30); this.txtNome.PlaceholderText = "Digite o nome completo";
            this.txtMatricula.Location = new Point(400, 40); this.txtMatricula.Size = new Size(150, 30); this.txtMatricula.PlaceholderText = "Ex: RM12345";
            this.txtEmail.Location = new Point(20, 100); this.txtEmail.Size = new Size(350, 30); this.txtEmail.PlaceholderText = "Ex: aluno@instituicao.com.br";
            this.txtCurso.Location = new Point(400, 100); this.txtCurso.Size = new Size(350, 30); this.txtCurso.PlaceholderText = "Ex: Data Science";

            // Botão Salvar
            this.btnSalvar.Text = "Salvar Dados";
            this.btnSalvar.Location = new Point(20, 150);
            this.btnSalvar.Size = new Size(120, 40);
            this.btnSalvar.FlatStyle = FlatStyle.Flat;
            this.btnSalvar.BackColor = Color.FromArgb(0, 122, 204);
            this.btnSalvar.ForeColor = Color.White;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.Cursor = Cursors.Hand;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);

            // Botão Remover
            this.btnRemover.Text = "Excluir Seleção";
            this.btnRemover.Location = new Point(150, 150);
            this.btnRemover.Size = new Size(120, 40);
            this.btnRemover.FlatStyle = FlatStyle.Flat;
            this.btnRemover.BackColor = Color.FromArgb(232, 65, 24);
            this.btnRemover.ForeColor = Color.White;
            this.btnRemover.FlatAppearance.BorderSize = 0;
            this.btnRemover.Cursor = Cursors.Hand;
            this.btnRemover.Click += new System.EventHandler(this.BtnRemover_Click);

            // DataGridView
            this.dgvAlunos.Location = new Point(20, 210);
            this.dgvAlunos.Size = new Size(740, 320);
            this.dgvAlunos.BackgroundColor = Color.White;
            this.dgvAlunos.BorderStyle = BorderStyle.None;
            this.dgvAlunos.EnableHeadersVisualStyles = false;
            this.dgvAlunos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvAlunos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(47, 54, 64);
            this.dgvAlunos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvAlunos.ColumnHeadersHeight = 35;
            this.dgvAlunos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAlunos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            this.dgvAlunos.DefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvAlunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunos.ReadOnly = true;
            this.dgvAlunos.RowHeadersVisible = false;
            this.dgvAlunos.AllowUserToAddRows = false;
            this.dgvAlunos.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvAlunos_CellDoubleClick);

            // Adicionando controles ao Form
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblMatricula);
            this.Controls.Add(this.txtMatricula);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblCurso);
            this.Controls.Add(this.txtCurso);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.dgvAlunos);

            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}