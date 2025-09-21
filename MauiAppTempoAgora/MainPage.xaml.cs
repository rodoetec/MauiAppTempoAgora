using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System.Threading.Tasks;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {

            try 
            {

                if (!string.IsNullOrEmpty(txt_cidade.Text)) 
                {

                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Descrição:  {t.description} \n  " +
                                         $"Latitude:  {t.lat} \n  " +
                                         $"Longitude:  {t.lon} \n  " +
                                         $"Nascer do sol: {t.sunrise} \n  " +
                                         $"Pôr do sol: {t.sunset} \n " +
                                         $"Velocidade do vento:  {t.speed} \n   " +
                                         $"Visibilidade:  {t.visibility} \n  " +
                                         $"Temperatura Mínima: {t.temp_min} \n " +
                                         $"Temperatura Máxima: {t.temp_max} \n ";

                        lbl_res.Text = dados_previsao;

                    }

                    else
                    {
                        lbl_res.Text = "Não encontramos a cidade que você digitou. Será que ela existe?";

                    }
                
                }
                else
                {
                    lbl_res.Text = "Preencha a cidade";
                }
            
            }
            catch (HttpRequestException ex)
            {

                await DisplayAlert("Ops","Parece que você está sem internet. Verifique sua rede", ex.Message, "Ok");
            
            }

        }
    }

}
