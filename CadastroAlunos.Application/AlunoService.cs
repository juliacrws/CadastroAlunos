using CadastroAlunos.Domain;
using CadastroAlunos.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadastroAlunos.Application
{
    // Serviço responsável por realizar as operações sobre os alunos
    public class AlunoService
    {
        private readonly AlunoDbContext _context;

        // O DbContext é recebido via construtor (Injeção de Dependência)
        public AlunoService(AlunoDbContext context)
        {
            _context = context;
        }

        // Retorna todos os alunos do banco de dados
        public List<Aluno> ListarTodos()
        {
            return _context.Alunos.ToList();
        }

        // Encontra um aluno específico por sua chave primária (Id)
        public Aluno? ObterPorId(int id)
        {
            return _context.Alunos.Find(id);
        }

        // Valida e adiciona um novo aluno ao contexto, depois salva no banco
        public void Adicionar(Aluno aluno)
        {
            if (string.IsNullOrWhiteSpace(aluno.Nome))
            {
                // Regra de validação simples e didática
                throw new Exception("O nome do aluno é obrigatório.");
            }

            _context.Alunos.Add(aluno);
            _context.SaveChanges();
        }

        // Atualiza os dados de um aluno e salva as alterações
        public void Atualizar(Aluno aluno)
        {
            _context.Alunos.Update(aluno);
            _context.SaveChanges();
        }

        // Encontra a entidade pelo Id, remove e salva
        public void Remover(int id)
        {
            var aluno = ObterPorId(id);
            if (aluno != null)
            {
                _context.Alunos.Remove(aluno);
                _context.SaveChanges();
            }
        }
    }
}