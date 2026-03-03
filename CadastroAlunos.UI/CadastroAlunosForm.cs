using CadastroAlunos.Application;
using CadastroAlunos.Domain;
using CadastroAlunos.Infrastructure;
using System;
using System.Windows.Forms;

namespace CadastroAlunos.UI
{
    public partial class CadastroAlunosForm : Form
    {
        private readonly AlunoService _alunoService;
        private readonly AlunoDbContext _dbContext;
        private int _alunoIdSelecionado = 0;

        public CadastroAlunosForm()
        {
            // O InitializeComponent chama todo aquele código que colocamos no Designer.cs
            InitializeComponent();

            _dbContext = new AlunoDbContext();
            _alunoService = new AlunoService(_dbContext);

            CarregarDados();
        }

        private void CarregarDados()
        {
            dgvAlunos.DataSource = null;
            dgvAlunos.DataSource = _alunoService.ListarTodos();
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                var aluno = new Aluno
                {
                    Id = _alunoIdSelecionado,
                    Nome = txtNome.Text,
                    Matricula = txtMatricula.Text,
                    Email = txtEmail.Text,
                    Curso = txtCurso.Text
                };

                if (_alunoIdSelecionado == 0)
                {
                    _alunoService.Adicionar(aluno);
                    MessageBox.Show("Aluno adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _alunoService.Atualizar(aluno);
                    MessageBox.Show("Aluno atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemover_Click(object? sender, EventArgs e)
        {
            if (_alunoIdSelecionado > 0)
            {
                var confirmResult = MessageBox.Show("Tem certeza que deseja excluir este aluno?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    _alunoService.Remover(_alunoIdSelecionado);
                    LimparCampos();
                    CarregarDados();
                }
            }
            else
            {
                MessageBox.Show("Selecione um aluno na grid para remover.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvAlunos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAlunos.Rows[e.RowIndex];
                _alunoIdSelecionado = Convert.ToInt32(row.Cells["Id"].Value);
                txtNome.Text = row.Cells["Nome"].Value?.ToString();
                txtMatricula.Text = row.Cells["Matricula"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtCurso.Text = row.Cells["Curso"].Value?.ToString();
            }
        }

        private void LimparCampos()
        {
            _alunoIdSelecionado = 0;
            txtNome.Clear();
            txtMatricula.Clear();
            txtEmail.Clear();
            txtCurso.Clear();
            txtNome.Focus();
        }
    }
}