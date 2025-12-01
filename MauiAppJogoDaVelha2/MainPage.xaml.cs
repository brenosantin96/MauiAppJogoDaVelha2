
namespace MauiAppJogoDaVelha2
{
    public partial class MainPage : ContentPage
    {

        string vez = "X";


        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender; //typecast - transformando sender em Button
            btn.IsEnabled = false;

            if (vez == "X") { 
            btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            /* Verificando se x ganhou na primeira linha */
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                await DisplayAlert("Fim de Jogo", "Parabéns, o X ganhou!", "OK");
                Zerar();

            }

        }

        void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
        }

    }
}
