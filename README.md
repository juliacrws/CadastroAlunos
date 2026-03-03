# Sistema de Cadastro de Alunos (.NET & Windows Forms)

Este repositório contém um projeto didático e estruturado de um Sistema de Cadastro de Alunos, construído com .NET 10, C# e Windows Forms. O objetivo deste projeto é demonstrar a aplicação de uma arquitetura em camadas (Domain, Infrastructure, Application e UI), isolamento de responsabilidades e integração com Entity Framework Core (Code-First).

## Conteúdo
- [Estrutura do repositório](#estrutura-do-repositório)
- [Como inicializar e rodar localmente](#como-inicializar-e-rodar-localmente)
- [Como criar migrations e atualizar o banco](#como-criar-migrations-e-atualizar-o-banco)
- [Fluxo da aplicação e responsabilidades](#fluxo-da-aplicação-e-responsabilidades)

## Estrutura do repositório
O projeto está organizado em camadas, cada uma em seu próprio projeto dentro da solução:

* **CadastroAlunos.Domain:** Contém as entidades puras de domínio (ex.: `Aluno`). Não possui dependências externas ou de banco de dados.
* **CadastroAlunos.Infrastructure:** Contém o `AlunoDbContext` e as configurações do Entity Framework Core. É a camada responsável pela persistência de dados e mapeamento ORM. O histórico de migrations fica aqui.
* **CadastroAlunos.Application:** Contém serviços como `AlunoService`, responsáveis por orquestrar as operações de negócio e regras da aplicação, utilizando o DbContext.
* **CadastroAlunos.UI:** Projeto Windows Forms com design moderno via código (separação de `.cs` lógico e `.Designer.cs` visual). Consome os serviços da camada Application para interagir com o usuário.

## Como inicializar e rodar localmente

### Pré-requisitos
* SDK .NET 10 (ou compatível) instalado.
* Visual Studio 2022 ou VS Code.
* LocalDB (instalado junto com a carga de trabalho de desktop do Visual Studio).

### Passos para execução
1. Clone este repositório.
2. Abra o terminal na raiz do projeto e restaure as dependências:
   ```bash
   dotnet restore