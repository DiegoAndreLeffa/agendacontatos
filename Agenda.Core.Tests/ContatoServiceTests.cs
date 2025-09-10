using Agenda.Core;
using System.IO;
using System.Linq;
using Xunit;

namespace Agenda.Core.Tests
{
    public class ContatoServiceTests
    {
        [Fact]
        public void AdicionarContato_DeveAdicionarContatoNaLista()
        {
            // Arrange (Organizar)
            var service = new ContatoService();
            var novoContato = new Contato("John Doe", "123456789", "john@doe.com");

            // Act (Agir)
            service.AdicionarContato(novoContato);

            // Assert (Verificar)
            Assert.Single(service.ObterTodosContatos());
            Assert.Equal("John Doe", service.ObterTodosContatos().First().Nome);
        }

        [Fact]
        public void BuscarContatos_DeveRetornarContatoPorParteDoNome()
        {
            // Arrange
            var service = new ContatoService();
            service.AdicionarContato(new Contato("Jane Doe", "987654321", "jane@doe.com"));
            service.AdicionarContato(new Contato("John Smith", "111222333", "john@smith.com"));

            // Act
            var resultado = service.BuscarContatos("Jane");

            // Assert
            Assert.Single(resultado);
            Assert.Equal("Jane Doe", resultado.First().Nome);
        }

        [Fact]
        public void ExportarParaCsv_DeveCriarArquivoComConteudoCorreto()
        {
            // Arrange
            var service = new ContatoService();
            service.AdicionarContato(new Contato("Teste CSV", "111", "csv@test.com"));
            var caminhoArquivo = Path.GetTempFileName();

            // Act
            service.ExportarParaCsv(caminhoArquivo);

            // Assert
            var linhas = File.ReadAllLines(caminhoArquivo);
            Assert.Equal("Nome,Telefone,Email", linhas[0]);
            Assert.Equal("Teste CSV,111,csv@test.com", linhas[1]);

            // Cleanup
            File.Delete(caminhoArquivo);
        }
    }
}