using System.Collections.Generic;

namespace Agenda.Core
{
    /// <summary>
    /// Interface que define as operações para o gerenciamento de contatos.
    /// Segue o Princípio da Segregação de Interface (ISP), definindo um contrato claro e coeso.
    /// Também promove a Inversão de Dependência (DIP), permitindo que outras classes
    /// dependam desta abstração em vez de uma implementação concreta.
    /// </summary>
    public interface IContatoService
    {
        void AdicionarContato(Contato contato);
        List<Contato> BuscarContatos(string termo);
        List<Contato> ObterTodosContatos();
        void ExportarParaCsv(string caminhoArquivo);
        void ImportarDeCsv(string caminhoArquivo);
        void ExportarParaJson(string caminhoArquivo);
        void ImportarDeJson(string caminhoArquivo);
    }
}