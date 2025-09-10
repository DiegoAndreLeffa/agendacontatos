# Agenda de Contatos em C#

Uma aplicação de desktop simples para gerenciamento de contatos, desenvolvida com C# e Windows Forms. Este projeto foi criado como um exemplo prático de aplicação dos princípios SOLID, testes unitários e boas práticas de desenvolvimento.

## ✨ Funcionalidades

* **Cadastro de Contatos:** Adicione novos contatos com nome, telefone e e-mail.
* **Busca Rápida:** Encontre contatos instantaneamente por nome ou telefone.
* **Exportação de Dados:** Salve sua lista de contatos nos formatos CSV e JSON.
* **Importação de Dados:** Carregue contatos a partir de arquivos CSV e JSON.

## 🛠️ Tecnologias Utilizadas

* **.NET e C#:** Plataforma e linguagem de desenvolvimento.
* **Windows Forms:** Para a interface gráfica do usuário (UI).
* **xUnit:** Biblioteca para a escrita de testes unitários.
* **Git e GitHub:** Para controle de versão.

## 🚀 Como Executar o Projeto

1. **Clone o repositório:**

    ```bash
    git clone https://github.com/seu-usuario/AgendaContatosCSharp.git
    ```

2. **Abra no VS Code ou Visual Studio:**
    Abra a pasta do projeto no seu editor de preferência.
3. **Restaure as dependências:**

    ```bash
    dotnet restore
    ```

4. **Execute a aplicação:**

    ```bash
    dotnet run --project Agenda.UI/Agenda.UI.csproj
    ```

## 🧪 Como Rodar os Testes

Para garantir a qualidade e o funcionamento da lógica de negócio, execute os testes unitários com o seguinte comando:

```bash
 dotnet test
```

🏗️ Estrutura do Projeto

* Agenda.Core: Projeto do tipo biblioteca de classes que contém toda a lógica de negócio (modelos, serviços). É o "cérebro" da aplicação.

* Agenda.UI: Projeto Windows Forms, responsável pela apresentação e interação com o usuário.

* Agenda.Core.Tests: Projeto de testes unitários que valida o comportamento da Agenda.Core.

## Este projeto foi estruturado seguindo boas práticas de desenvolvimento

* SOLID: Os princípios de design de código foram aplicados para criar um software limpo, extensível e de fácil manutenção.
* Commits Semânticos: O histórico de commits é organizado e fácil de entender.
* Branching Model: Utilização de branches develop e feature para um fluxo de trabalho seguro e organizado.
