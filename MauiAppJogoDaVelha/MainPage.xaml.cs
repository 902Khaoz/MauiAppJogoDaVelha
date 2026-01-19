namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {

        string vez = "X";
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            button.IsEnabled = true;
            if (vez == "X")
            {

                button.Text = "X";
                vez = "O";

            }

            else
            {

                button.Text = "O";
                vez = "X";

            }

            if (Button10.Text == "X" && Button11.Text == "X" && Button12.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button20.Text == "X" && Button21.Text == "X" && Button22.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button30.Text == "X" && Button31.Text == "X" && Button32.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button10.Text == "X" && Button20.Text == "X" && Button30.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button11.Text == "X" && Button21.Text == "X" && Button31.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button12.Text == "X" && Button22.Text == "X" && Button32.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button10.Text == "X" && Button21.Text == "X" && Button32.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            else if (Button30.Text == "X" && Button21.Text == "X" && Button12.Text == "X")

            {
                DisplayAlertAsync("Parabéns", "O X ganhou", "Ok");
                Zerar();
            }

            if (Button10.Text == "O" && Button11.Text == "O" && Button12.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button20.Text == "O" && Button21.Text == "O" && Button22.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button30.Text == "O" && Button31.Text == "O" && Button32.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button10.Text == "O" && Button20.Text == "O" && Button30.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button11.Text == "O" && Button21.Text == "O" && Button31.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button12.Text == "O" && Button22.Text == "O" && Button32.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button10.Text == "O" && Button21.Text == "O" && Button32.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else if (Button30.Text == "O" && Button21.Text == "O" && Button12.Text == "O")

            {
                DisplayAlertAsync("Parabéns", "O O ganhou", "Ok");
                Zerar();
            }

            else
            {
                DisplayAlertAsync("Empate", "Deu velha", "Ok"); 
            }
        }

        void Zerar()
        {
            Button10.Text = "";
            Button11.Text = "";
            Button12.Text = "";
            Button20.Text = "";
            Button21.Text = "";
            Button22.Text = "";
            Button30.Text = "";
            Button31.Text = "";
            Button32.Text = "";

            Button10.IsEnabled = true;
            Button11.IsEnabled = true;
            Button12.IsEnabled = true;
            Button20.IsEnabled = true;
            Button21.IsEnabled = true;
            Button22.IsEnabled = true;
            Button30.IsEnabled = true;
            Button31.IsEnabled = true;
            Button32.IsEnabled = true;

            vez = "X";
        }
        
    }
}
