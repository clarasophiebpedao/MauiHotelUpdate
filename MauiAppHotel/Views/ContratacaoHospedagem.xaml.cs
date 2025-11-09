using System;
using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        public ContratacaoHospedagem()
        {
            InitializeComponent();
        }

        // Quando o check-in é alterado
        private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
        {
            CalcularQuantidadeDias();
        }

        // Quando o check-out é alterado
        private void dtpck_checkout_DateSelected(object sender, DateChangedEventArgs e)
        {
            CalcularQuantidadeDias();
        }

        // Calcula a diferença entre as datas e mostra no txtQtdDias
        private void CalcularQuantidadeDias()
        {
            if (dtpck_checkout.Date > dtpck_checkin.Date)
            {
                TimeSpan diferenca = dtpck_checkout.Date - dtpck_checkin.Date;
                txtQtdDias.Text = diferenca.Days.ToString();
            }
            else
            {
                txtQtdDias.Text = "0";
            }
        }

        // Botão Calcular Valor
        private void BtnCalcularValor_Clicked(object sender, EventArgs e)
        {
            if (pckTipoSuite.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtQtdDias.Text))
            {
                DisplayAlert("Erro", "Selecione o tipo de suíte e as datas corretamente.", "OK");
                return;
            }

            if (int.TryParse(txtQtdDias.Text, out int qtdDias))
            {
                string tipoSuite = pckTipoSuite.SelectedItem.ToString();
                double valorDiaria = tipoSuite switch
                {
                    "Suíte Simples" => 150,
                    "Suíte Premium" => 250,
                    "Suíte Luxo" => 400,
                    _ => 0
                };

                double valorTotal = qtdDias * valorDiaria;
                DisplayAlert("Resultado", $"Valor total da hospedagem: R$ {valorTotal:F2}", "OK");
            }
            else
            {
                DisplayAlert("Erro", "Número de dias inválido.", "OK");
            }
        }
        // Botão Serviços Adicionais (CORRIGIDO)
        private async void BtnServicosAdicionais_Clicked(object sender, EventArgs e)
        {
            // A linha abaixo é a que estava faltando
            await Navigation.PushAsync(new Views.ListaServicosAdicionaisPage());
        }
    }
}