using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Agenda.Core
{
    /// <summary>
    /// Implementação concreta do serviço de gerenciamento de contatos.
    /// </summary>
    public class ContatoService : IContatoService
    {
        // Lista em memória para armazenar os contatos. Em um projeto real,
        // isso poderia ser substituído por um banco de dados ou um arquivo.
        private readonly List<Contato> _contatos;

        public ContatoService()
        {
            _contatos = new List<Contato>();
        }

        // (using statements e declaração da classe acima)
		public void AdicionarContato(Contato contato)
		{
			if (contato == null)
				throw new ArgumentNullException(nameof(contato));

			_contatos.Add(contato);
		}

		public List<Contato> BuscarContatos(string termo)
		{
			if (string.IsNullOrWhiteSpace(termo))
				return _contatos;

			return _contatos.Where(c =>
				c.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
				c.Telefone.Contains(termo, StringComparison.OrdinalIgnoreCase)
			).ToList();
		}

		public List<Contato> ObterTodosContatos() => _contatos;

		public void ExportarParaCsv(string caminhoArquivo)
		{
			var sb = new StringBuilder();
			sb.AppendLine("Nome,Telefone,Email");
			_contatos.ForEach(c => sb.AppendLine($"{c.Nome},{c.Telefone},{c.Email}"));
			File.WriteAllText(caminhoArquivo, sb.ToString());
		}

		public void ImportarDeCsv(string caminhoArquivo)
		{
			if (!File.Exists(caminhoArquivo)) return;
			var linhas = File.ReadAllLines(caminhoArquivo).Skip(1);
			foreach (var linha in linhas)
			{
				var colunas = linha.Split(',');
				if (colunas.Length == 3)
					_contatos.Add(new Contato(colunas[0], colunas[1], colunas[2]));
			}
		}

		public void ExportarParaJson(string caminhoArquivo)
		{
			var json = JsonSerializer.Serialize(_contatos, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(caminhoArquivo, json);
		}

		public void ImportarDeJson(string caminhoArquivo)
		{
			if (!File.Exists(caminhoArquivo)) return;
			var json = File.ReadAllText(caminhoArquivo);
			var contatosImportados = JsonSerializer.Deserialize<List<Contato>>(json);
			if (contatosImportados != null)
				_contatos.AddRange(contatosImportados);
		}
    }
}