using Microsoft.Maui.Controls;
using System;
namespace MauiAppHotel.Views
{
    public partial class ListaServicosAdicionaisPage : ContentPage
    {
        public ListaServicosAdicionaisPage()
        {
            InitializeComponent();
        }

        private async void BtnConfirmar_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Serviços", "Serviços confirmados com sucesso!", "OK");
            await Navigation.PopAsync();
        }
    }
}

