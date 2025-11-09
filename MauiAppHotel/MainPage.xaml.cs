using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace MauiAppHotel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            PopularPickerServicos();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            CounterBtn.Text = count == 1
                ? $"Clicado {count} vez"
                : $"Clicado {count} vezes";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void PopularPickerServicos()
        {
            var listaServicos = new List<string>
            {
                "Toalhas Extras",
                "Travesseiros Extras",
                "Manutenção Simples",
                "Gelo no Quarto (Urgente)"
            };

            pickerServicos.ItemsSource = listaServicos;
        }

        private async void OnSolicitarServicoRapido(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            string servicoSelecionado = pickerServicos.SelectedItem as string;

            if (string.IsNullOrEmpty(servicoSelecionado))
            {
                await DisplayAlert("Erro de Solicitação", "Selecione o serviço que deseja solicitar.", "OK");
                return;
            }

            botao.IsEnabled = false;
            botao.Text = "Enviando...";

            await Task.Delay(800);

            await DisplayAlert("Solicitação Enviada",
                $"O pedido de '{servicoSelecionado}' foi encaminhado. Em breve será atendido.",
                "OK");

            pickerServicos.SelectedItem = null;
            botao.Text = "Solicitar Serviço";
            botao.IsEnabled = true;
        }

        private async void OnServicosAdicionaisClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Views.ListaServicosAdicionaisPage());
        }
    }
}
