namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        List<Button> listBtn = new List<Button>();// Lista para armazenar os botões do jogo

        // Listas para armazenar as combinações de botões para verificar as vitórias
        List<Button> linha01 = new List<Button>();
        List<Button> linha02 = new List<Button>();
        List<Button> linha03 = new List<Button>();
        List<Button> coluna01 = new List<Button>();
        List<Button> coluna02 = new List<Button>();
        List<Button> coluna03 = new List<Button>(); 
        List<Button> diagonal01 = new List<Button>();
        List<Button> diagonal02 = new List<Button>();

        List<List<Button>> linhas = new List<List<Button>>();
        List<List<Button>> colunas = new List<List<Button>>();
        List<List<Button>> diagonais = new List<List<Button>>();

        List<List<Button>> combinacoesVitoria = new List<List<Button>>(); // Lista para armazenar todas as combinações de vitória

        // Variável para controlar a vez do jogador (X ou O)
        string vez = "";
        int random;
        int count = 0;
        int PontosX = 0, PontosO = 0;
        public MainPage()
        {
            InitializeComponent();// Chama o método para adicionar os botões à lista
            
            IniciandoJogo();// Chama o método para iniciar o jogo definindo aleatoriamente qual jogador começa

            AdicionaBotoes();// Chama os métodos para definir as combinações de vitória
            
            InicializarCombinacoesVitoria();// Chama o método para iniciar o jogo definindo aleatoriamente qual jogador começa

        }



        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            btn.IsEnabled = false; // Desabilita o botão para evitar que seja clicado novamente
            
            count++;
            
            btn.Text = vez; // Define o texto do botão como o símbolo do jogador atual

            if (vez == "X")// Se for a vez do jogador X, define o texto do botão como "X" e alterna para a vez do próximo jogador
            {
                vez = "O"; // Alterna para a vez do próximo jogador
            }
            else // Se for a vez do jogador O, define o texto do botão como "O" e alterna para a vez do próximo jogador
            {      
                vez = "X";// Alterna para a vez do próximo jogador
            }
            if (count >= 5) // Verifica se já foram feitas pelo menos 5 jogadas, pois é o mínimo necessário para que haja um vencedor
            {
                Resultado();               
            }
        }

        void Resultado()
        {
            if (VerificadorDeVitoria("X"))
            {
                DisplayAlertAsync("VerificadorDeVitoria", "O jogador X venceu!", "OK");
                ResetarResultado();
                PontosX++; // Incrementa os pontos do jogador X
                lblPontosX.Text = $"X: {PontosX}";// Atualiza o texto do label para mostrar os pontos do jogador X
            }
            else if (VerificadorDeVitoria("O"))
            {
                DisplayAlertAsync("VerificadorDeVitoria", "O jogador O venceu!", "OK");
                ResetarResultado();
                PontosO++;// Incrementa os pontos do jogador O
                lblPontosO.Text = $"O: {PontosO}";// Atualiza o texto do label para mostrar os pontos do jogador O
            }
            else
            {
                foreach (Button btn in listBtn)
                {
                    if (btn.Text == "")
                    {
                        return; // Se ainda houver um botão vazio, o jogo continua
                    }
                }
                DisplayAlertAsync("VerificadorDeVitoria", "O jogo deu velha", "OK");
                ResetarResultado();
            }
            DisplayAlertAsync("Pontuações",$"PontosX:{PontosX}\nPontosO:{PontosO}", "OK");
            IniciandoJogo();
        }

        bool VerificadorDeVitoria(string simbolo)
        {

            
            foreach (List<Button> combinacao in combinacoesVitoria)
            {
                if (combinacao.All(b => b.Text == simbolo))
                {
                    return true;
                }
            }

            return false;
        }

        void ResetarResultado()
        {
            foreach (Button btn in listBtn)
            {
                btn.Text = ""; // Limpa o texto do botão
                btn.IsEnabled = true; // Habilita o botão para o próximo jogo
            }
            count = 0; // Reinicia o contador de jogadas para o próximo jogo
        }

        void IniciandoJogo()
        {
            random = Random.Shared.Next(0, 2) + 1; // Gerar um número aleatório entre 1 e 2 para determinar qual jogador começa

            if (random % 2 == 0)
            {
                vez = "X"; // Reinicia a vez para o jogador X
            }
            else
            {
                vez = "O"; // Reinicia a vez para o jogador O
            }
            DisplayAlertAsync("Iniciando Jogo", $"Quem irá iniciar é {vez}", "OK");
        }

        void AdicionaBotoes()// Método para adicionar os botões do jogo à lista
        {
            listBtn.Add(btn10);
            listBtn.Add(btn11);
            listBtn.Add(btn12);
            listBtn.Add(btn20);
            listBtn.Add(btn21);
            listBtn.Add(btn22);
            listBtn.Add(btn30);
            listBtn.Add(btn31);
            listBtn.Add(btn32);
        }

        void InicializarCombinacoesVitoria()
        {
            // Define as combinações de vitória para linhas, colunas e diagonais
            Linha01();
            Linha02();
            Linha03();
            Coluna01();
            Coluna02();
            Coluna03();
            Diagonal01();
            Diagonal02();

            // Adiciona todas as combinações de vitória à lista combinacoesVitoria
            combinacoesVitoria.AddRange(linhas);
            combinacoesVitoria.AddRange(colunas);
            combinacoesVitoria.AddRange(diagonais);
        }

        #region Definição das combinações de vitória para linhas, colunas e diagonais
        void Linha01()
        {
            linha01.Add(btn10);
            linha01.Add(btn11);
            linha01.Add(btn12);

            linhas.Add(linha01);// Adiciona a linha 1 à lista de linhas para verificação de vitória
        }

        void Linha02()
        {
            linha02.Add(btn20);
            linha02.Add(btn21);
            linha02.Add(btn22);

            linhas.Add(linha02);// Adiciona a linha 2 à lista de linhas para verificação de vitória

        }

        void Linha03()
        {
            linha03.Add(btn30);
            linha03.Add(btn31);
            linha03.Add(btn32);

            linhas.Add(linha03);// Adiciona a linha 3 à lista de linhas para verificação de vitória
        }

        void Coluna01()
        {
            coluna01.Add(btn10);
            coluna01.Add(btn20);
            coluna01.Add(btn30);

            colunas.Add(coluna01);// Adiciona a coluna 1 à lista de colunas para verificação de vitória

        }

        void Coluna02()
        {
            coluna02.Add(btn11);
            coluna02.Add(btn21);
            coluna02.Add(btn31);
            
            colunas.Add(coluna02);// Adiciona a coluna 2 à lista de colunas para verificação de vitória
        }

        void Coluna03()
        {
            coluna03.Add(btn12);
            coluna03.Add(btn22);
            coluna03.Add(btn32);

            colunas.Add(coluna03);// Adiciona a coluna 3 à lista de colunas para verificação de vitória
        }

        // Método que define a primeira diagonal do tabuleiro do jogo da velha. Uma linha diagonal do canto superior esquerdo ao canto inferior direito do tabuleiro.
        void Diagonal01()
        {
            diagonal01.Add(btn10);
            diagonal01.Add(btn21);
            diagonal01.Add(btn32);

            diagonais.Add(diagonal01);// Adiciona a diagonal 1 à lista de diagonais para verificação de vitória

        }
        // Método que define a segunda diagonal do tabuleiro do jogo da velha. Uma linha diagonal do canto superior direito ao canto inferior esquerdo do tabuleiro.
        void Diagonal02()
        {
            diagonal02.Add(btn12);
            diagonal02.Add(btn21);
            diagonal02.Add(btn30);

            diagonais.Add(diagonal02);// Adiciona a diagonal 2 à lista de diagonais para verificação de vitória
        }
        #endregion
    } // Fechamento da classe MainPage
} // Fechamento do namespace MauiAppJogoDaVelha
