using Gerenciador_Pessoal.Models;

namespace Gerenciador_Pessoal.Pages;

public partial class Historico : ContentPage
{
    private DateTime? startFilter = null;
    private DateTime? endFilter = null;

    public Historico()
	{
		InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarHistorico();
    }
    private async Task CarregarHistorico()
    {
        var transacoes = await App.Database.GetTransacoesAsync();

        IEnumerable<Transacao> historico = transacoes;

        if (startFilter == null && endFilter == null)
        {
            historico = transacoes;
        }
        else 
        { 
            if (startFilter != null)
            {
                historico = historico.Where(t => t.Data >= startFilter.Value);
            }
            
            if (endFilter != null)
            {
                historico = historico.Where(t => t.Data <= endFilter.Value);
            }
        }

        lstHistorico.ItemsSource = historico
            .OrderByDescending(t => t.Data)
            .ThenByDescending(t => t.Id)
            .ToList();
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        var swipeItem = (SwipeItem)sender;
        var transacao = (Transacao)swipeItem.BindingContext;

        var parametros = new Dictionary<string, object>
    {
        { "Transacao", transacao }
    };

        await Shell.Current.GoToAsync(nameof(NovaTransacao), parametros);
    }

    private async void OnExcluirClicked(object sender, EventArgs e)
    {
        var swipeItem = (SwipeItem)sender;
        var transacao = (Transacao)swipeItem.BindingContext;

        var confirm = await DisplayAlert("Excluir",
            $"Deseja realmente excluir '{transacao.Descricao}'?",
            "Sim", "Não");

        if (confirm)
        {
            await App.Database.DeleteTransacaoAsync(transacao);
            await CarregarHistorico();
        }
    }

    private async void OnChangeDate(object sender, DateChangedEventArgs e)
    {
        startFilter = dtpDateStart.Date;
        endFilter = dtpDateEnd.Date;

        await CarregarHistorico();
    }
}