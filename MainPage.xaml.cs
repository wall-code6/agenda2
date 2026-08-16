using System.Globalization;
using agenda2.Models;

namespace agenda2
{
    public partial class MainPage : ContentPage
    {
        private Produto? produtoEmEdicao;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CarregarProdutos();
        }

        private async Task CarregarProdutos()
        {
            try
            {
                listaProdutos.ItemsSource =
                    await App.Database.ListarTodos();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Erro",
                    $"Erro ao carregar produtos: {ex.Message}",
                    "OK"
                );
            }
        }

        private async void SalvarProduto(
            object sender,
            EventArgs e)
        {
            try
            {
                string descricao =
                    entryDescricao.Text?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(descricao))
                {
                    await DisplayAlert(
                        "Atenção",
                        "Digite a descrição do produto.",
                        "OK"
                    );

                    entryDescricao.Focus();

                    return;
                }

                bool quantidadeValida = int.TryParse(
                    entryQuantidade.Text,
                    out int quantidade
                );

                if (!quantidadeValida || quantidade <= 0)
                {
                    await DisplayAlert(
                        "Atenção",
                        "Digite uma quantidade válida.",
                        "OK"
                    );

                    entryQuantidade.Focus();

                    return;
                }

                string textoPreco =
                    entryPreco.Text?.Trim() ?? string.Empty;

                textoPreco = textoPreco.Replace(",", ".");

                bool precoValido = decimal.TryParse(
                    textoPreco,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal preco
                );

                if (!precoValido || preco <= 0)
                {
                    await DisplayAlert(
                        "Atenção",
                        "Digite um preço válido.",
                        "OK"
                    );

                    entryPreco.Focus();

                    return;
                }

                if (produtoEmEdicao == null)
                {
                    Produto novoProduto = new Produto
                    {
                        Descricao = descricao,
                        Quantidade = quantidade,
                        Preco = preco
                    };

                    await App.Database.Inserir(novoProduto);

                    await DisplayAlert(
                        "Sucesso",
                        "Produto cadastrado com sucesso.",
                        "OK"
                    );
                }
                else
                {
                    produtoEmEdicao.Descricao = descricao;
                    produtoEmEdicao.Quantidade = quantidade;
                    produtoEmEdicao.Preco = preco;

                    await App.Database.Atualizar(produtoEmEdicao);

                    await DisplayAlert(
                        "Sucesso",
                        "Produto atualizado com sucesso.",
                        "OK"
                    );
                }

                LimparCampos();

                searchProduto.Text = string.Empty;

                await CarregarProdutos();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Erro",
                    $"Erro ao salvar produto: {ex.Message}",
                    "OK"
                );
            }
        }

        private async void PesquisarProduto(
            object sender,
            TextChangedEventArgs e)
        {
            try
            {
                string texto =
                    e.NewTextValue?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(texto))
                {
                    listaProdutos.ItemsSource =
                        await App.Database.ListarTodos();
                }
                else
                {
                    listaProdutos.ItemsSource =
                        await App.Database.Pesquisar(texto);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Erro",
                    $"Erro ao pesquisar: {ex.Message}",
                    "OK"
                );
            }
        }

        private void EditarProduto(
            object sender,
            EventArgs e)
        {
            if (sender is not SwipeItem swipeItem)
            {
                return;
            }

            if (swipeItem.CommandParameter is not Produto produto)
            {
                return;
            }

            produtoEmEdicao = produto;

            entryDescricao.Text = produto.Descricao;
            entryQuantidade.Text = produto.Quantidade.ToString();

            entryPreco.Text = produto.Preco.ToString(
                "F2",
                CultureInfo.GetCultureInfo("pt-BR")
            );

            btnSalvar.Text = "Salvar alteração";

            entryDescricao.Focus();
        }

        private async void ExcluirProduto(
            object sender,
            EventArgs e)
        {
            if (sender is not SwipeItem swipeItem)
            {
                return;
            }

            if (swipeItem.CommandParameter is not Produto produto)
            {
                return;
            }

            bool desejaExcluir = await DisplayAlert(
                "Excluir produto",
                $"Deseja excluir o produto {produto.Descricao}?",
                "Sim",
                "Não"
            );

            if (!desejaExcluir)
            {
                return;
            }

            try
            {
                await App.Database.Excluir(produto.Id);

                if (produtoEmEdicao?.Id == produto.Id)
                {
                    LimparCampos();
                }

                await CarregarProdutos();

                await DisplayAlert(
                    "Sucesso",
                    "Produto excluído com sucesso.",
                    "OK"
                );
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Erro",
                    $"Erro ao excluir produto: {ex.Message}",
                    "OK"
                );
            }
        }

        private void LimparFormulario(
            object sender,
            EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            produtoEmEdicao = null;

            entryDescricao.Text = string.Empty;
            entryQuantidade.Text = string.Empty;
            entryPreco.Text = string.Empty;

            btnSalvar.Text = "Cadastrar";

            entryDescricao.Focus();
        }
    }
}