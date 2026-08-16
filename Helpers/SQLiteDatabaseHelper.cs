using agenda2.Models;
using SQLite;

namespace agenda2.Helpers
{
    public class SQLiteDatabaseHelper
    {
        private readonly SQLiteAsyncConnection _conexao;

        public SQLiteDatabaseHelper(string caminhoBanco)
        {
            _conexao = new SQLiteAsyncConnection(caminhoBanco);
        }

        private async Task InicializarBanco()
        {
            await _conexao.CreateTableAsync<Produto>();
        }

        public async Task<int> Inserir(Produto produto)
        {
            await InicializarBanco();

            return await _conexao.InsertAsync(produto);
        }

        public async Task<int> Atualizar(Produto produto)
        {
            await InicializarBanco();

            return await _conexao.UpdateAsync(produto);
        }

        public async Task<int> Excluir(int id)
        {
            await InicializarBanco();

            return await _conexao.DeleteAsync<Produto>(id);
        }

        public async Task<List<Produto>> ListarTodos()
        {
            await InicializarBanco();

            return await _conexao
                .Table<Produto>()
                .OrderBy(produto => produto.Descricao)
                .ToListAsync();
        }

        public async Task<List<Produto>> Pesquisar(string texto)
        {
            await InicializarBanco();

            string pesquisa = $"%{texto}%";

            return await _conexao.QueryAsync<Produto>(
                "SELECT * FROM Produto " +
                "WHERE Descricao LIKE ? " +
                "ORDER BY Descricao",
                pesquisa
            );
        }
    }
}
