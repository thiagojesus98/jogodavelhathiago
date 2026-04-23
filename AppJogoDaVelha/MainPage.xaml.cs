namespace AppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        Button[] botoes;

        public MainPage()
        {
            InitializeComponent();
            botoes = new Button[] { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;
            btn.Text = vez;

            if (VerificarVitoria("X"))
            {
                DisplayAlert("Fim de Jogo", "X ganhou!", "OK");
                DesabilitarBotoes();
                return;
            }
            if (VerificarVitoria("O"))
            {
                DisplayAlert("Fim de Jogo", "O ganhou!", "OK");
                DesabilitarBotoes();
                return;
            }
            if (DeuVelha())
            {
                DisplayAlert("Fim de Jogo", "Deu velha!", "OK");
                return;
            }

            if (vez == "X")
            {
                vez = "O";
                JogadaIA();
            }
            else
            {
                vez = "X";
            }
        }

        bool VerificarVitoria(string jogador)
        {
            // Linhas
            if (btn10.Text == jogador && btn11.Text == jogador && btn12.Text == jogador) return true;
            if (btn20.Text == jogador && btn21.Text == jogador && btn22.Text == jogador) return true;
            if (btn30.Text == jogador && btn31.Text == jogador && btn32.Text == jogador) return true;
            // Colunas
            if (btn10.Text == jogador && btn20.Text == jogador && btn30.Text == jogador) return true;
            if (btn11.Text == jogador && btn21.Text == jogador && btn31.Text == jogador) return true;
            if (btn12.Text == jogador && btn22.Text == jogador && btn32.Text == jogador) return true;
            // Diagonais
            if (btn10.Text == jogador && btn21.Text == jogador && btn32.Text == jogador) return true;
            if (btn12.Text == jogador && btn21.Text == jogador && btn30.Text == jogador) return true;
            return false;
        }

        bool DeuVelha()
        {
            foreach (var btn in botoes)
            {
                if (string.IsNullOrEmpty(btn.Text))
                    return false;
            }
            return true;
        }

        void DesabilitarBotoes()
        {
            foreach (var btn in botoes)
                btn.IsEnabled = false;
        }

        void JogadaIA()
        {
            // IA simples: escolhe o primeiro botão vazio
            foreach (var btn in botoes)
            {
                if (string.IsNullOrEmpty(btn.Text))
                {
                    btn.Text = "O";
                    btn.IsEnabled = false;
                    if (VerificarVitoria("O"))
                    {
                        DisplayAlert("Fim de Jogo", "O ganhou!", "OK");
                        DesabilitarBotoes();
                        return;
                    }
                    if (DeuVelha())
                    {
                        DisplayAlert("Fim de Jogo", "Deu velha!", "OK");
                        return;
                    }
                    vez = "X";
                    break;
                }
            }
        }

        void Zerar()
        {
            foreach (var btn in botoes)
            {
                btn.Text = "";
                btn.IsEnabled = true;
            }
            vez = "X";
        }
    }
}
