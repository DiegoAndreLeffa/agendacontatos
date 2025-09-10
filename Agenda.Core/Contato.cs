// Define o namespace para organizar o código do projeto principal.
namespace Agenda.Core
{
    /// <summary>
    /// Representa um contato na agenda.
    /// Esta classe segue o Princípio da Responsabilidade Única (SRP) do SOLID,
    /// pois sua única responsabilidade é armazenar os dados de um contato.
    /// </summary>
    public class Contato
    {
        // Propriedade para armazenar o nome do contato.
        public string Nome { get; set; }

        // Propriedade para armazenar o telefone do contato.
        public string Telefone { get; set; }

        // Propriedade para armazenar o e-mail do contato.
        public string Email { get; set; }

        // Construtor para inicializar um objeto Contato com os dados essenciais.
        public Contato(string nome, string telefone, string email)
        {
            Nome = nome;
            Telefone = telefone;
            Email = email;
        }
    }
}