// Arthur Gama Jorge 23578
// Ion Mateus Nunes Oprea 23135

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grafico
{
    public partial class DesenhoGrafico : Form
    {
        // Variáveis para controlar estados de espera para desenhar diferentes formas
        bool esperaPonto = false;
        bool esperaInicioReta = false;
        bool esperaFimReta = false;
        bool esperaInicioCirculo = false;
        bool esperaFimCirculo = false;
        bool esperaInicioRetangulo = false;
        bool esperaFimRetangulo = false;
        bool esperaInicioElipse = false;
        bool esperaFimElipse = false;
        private static Ponto p1 = new Ponto(0, 0, Color.Black); // Ponto inicial para desenho de formas
        
        List<Ponto> pontosPolilinha = new List<Ponto>();
        bool desenhandoPolilinha = false;
        bool salvou = false; // Indica se a polilinha foi salva

        private ListaSimples<Ponto> figuras = new ListaSimples<Ponto>();
        private ListaSimples<Ponto> figurasSelecionadas = new ListaSimples<Ponto>(); //lista com todas as figuras selecionadas

        Color corAtual = Color.Black;
        public DesenhoGrafico()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e) // limpa desenho atual
        {
            limparEsperas();
            figuras = new ListaSimples<Ponto>(); //limpa as figuras anteriores
            figurasSelecionadas = new ListaSimples<Ponto>(); // limpa as figuras selecionadas
            pbAreaDesenho.Invalidate();
        }

        private void limparEsperas() 
        {
            stMensagem.Items[1].Text = "";
            esperaPonto = false;
            esperaInicioReta = false;
            esperaFimReta = false;
            esperaInicioCirculo = false;
            esperaFimCirculo = false;
            esperaInicioRetangulo = false;
            esperaFimRetangulo = false;
            esperaInicioElipse = false;
            esperaFimElipse = false;
            SalvarPolilinha(); // salva a polilinha se estava desenhando antes
        }

        private void SalvarPolilinha()
        {
            if (desenhandoPolilinha)
            {
                salvou = true;
                if (pontosPolilinha.Count > 1) // se existe mais de um ponto
                {
                    // Cria nova polilinha e a adiciona à lista de figuras
                    Polilinha novaPolilinha = new Polilinha(pontosPolilinha, corAtual);
                    figuras.InserirAposFim(novaPolilinha);
                    pbAreaDesenho.Invalidate(); // Redesenha todas as figuras
                    stMensagem.Items[1].Text = "Polilinha finalizada.";
                }
                desenhandoPolilinha = false;
                pontosPolilinha = new List<Ponto>(); // Limpa a lista de pontos
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (dlgAbrir.ShowDialog() == DialogResult.OK) // Se o usuário seleciona um arquivo
                try
                {
                    limparEsperas(); // reseta estados de desenho
                    StreamReader arqFiguras = new StreamReader(dlgAbrir.FileName);
                    String linha = arqFiguras.ReadLine(); // Lê a primeira linha

                    // Lê o cabeçalho do arquivo, que contém as coordenadas da área de desenho
                    Double xInfEsq = Convert.ToDouble(linha.Substring(0, 5).Trim());
                    Double yInfEsq = Convert.ToDouble(linha.Substring(5, 5).Trim());
                    Double xSupDir = Convert.ToDouble(linha.Substring(10, 5).Trim());
                    Double ySupDir = Convert.ToDouble(linha.Substring(15, 5).Trim());

                    figuras = new ListaSimples<Ponto>(); //limpa os desenhos anteriores
                    figurasSelecionadas = new ListaSimples<Ponto>(); // limpa as seleções anteriores

                    while ((linha = arqFiguras.ReadLine()) != null)
                    {
                        String tipo = linha.Substring(0, 5).Trim(); // Tipo da figura

                        int xBase = Convert.ToInt32(linha.Substring(5, 5).Trim());
                        int yBase = Convert.ToInt32(linha.Substring(10, 5).Trim());
                        int corR = Convert.ToInt32(linha.Substring(15, 5).Trim());
                        int corG = Convert.ToInt32(linha.Substring(20, 5).Trim());
                        int corB = Convert.ToInt32(linha.Substring(25, 5).Trim());
                        Color cor = new Color();
                        cor = Color.FromArgb(255, corR, corG, corB);
                        switch (tipo[0]) // Verifica o tipo da figura
                        {
                            case 'p': // figura é um ponto
                                figuras.InserirAposFim(new Ponto(xBase, yBase, cor));
                                break;
                            case 'l': // figura é uma reta
                                int xFinal = Convert.ToInt32(linha.Substring(30, 5).Trim());
                                int yFinal = Convert.ToInt32(linha.Substring(35, 5).Trim());
                                figuras.InserirAposFim(new Reta(xBase, yBase, xFinal, yFinal, cor));
                                break;
                            case 'c': // figura é um círculo
                                int raio = Convert.ToInt32(linha.Substring(30, 5).Trim());
                                figuras.InserirAposFim(new Circulo(xBase, yBase, raio, cor));
                                //guras.InserirAposFim(new NoLista<Ponto>(new Reta(xBase, yBase, xFinal, yFinal, cor), null));
                                break;
                            case 'o': // figura é uma elipse
                                int larguraElipse = Convert.ToInt32(linha.Substring(30, 5).Trim());
                                int alturaElipse = Convert.ToInt32(linha.Substring(35, 5).Trim());
                                figuras.InserirAposFim(new Elipse(xBase, yBase, larguraElipse, alturaElipse, cor));
                                break;
                            case 'r': // figura é um retângulo
                                int xFinalRetangulo = Convert.ToInt32(linha.Substring(30, 5).Trim());
                                int yFinalRetangulo = Convert.ToInt32(linha.Substring(35, 5).Trim());
                                figuras.InserirAposFim(new Retangulo(xBase, yBase, xFinalRetangulo, yFinalRetangulo, cor));
                                break;
                            case 'm': // figura é uma polilinha
                                List<Ponto> pontosPolilinha = new List<Ponto>();

                                // Ler a quantidade de pontos já considerando o formato do arquivo
                                int quantidadePontos = (linha.Length - 30) / 10; // Cada ponto tem 10 caracteres (5 para X e 5 para Y)

                                for (int i = 0; i < quantidadePontos; i++)
                                {
                                    int xPonto = Convert.ToInt32(linha.Substring(30 + i * 10, 5).Trim()); // Ponto X
                                    int yPonto = Convert.ToInt32(linha.Substring(30 + i * 10 + 5, 5).Trim()); // Ponto Y
                                    pontosPolilinha.Add(new Ponto(xPonto, yPonto, cor));
                                }

                                figuras.InserirAposFim(new Polilinha(pontosPolilinha, cor));
                                break;
                        }
                    }

                    arqFiguras.Close();
                    this.Text = dlgAbrir.FileName; // Atualiza o título da janela com o nome do arquivo
                    pbAreaDesenho.Invalidate(); // redesenha

                }
                catch (IOException)
                {
                    Console.WriteLine("Erro de leitura no arquivo");
                }
        }

        private void pbAreaDesenho_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; // acessa contexto gráfico
            figuras.IniciarPercursoSequencial();
            while (figuras.PodePercorrer()) //percorre e deseha todas as figuras nao selecionadas
            {
                Ponto figuraAtual = figuras.Atual.Info;
                figuraAtual.Desenhar(figuraAtual.Cor, g);
            }

            figurasSelecionadas.IniciarPercursoSequencial();
            while (figurasSelecionadas.PodePercorrer()) //percorre e desenha todas as figuras selecionadas
            {
                Ponto figuraAtual = figurasSelecionadas.Atual.Info; //copia a figura
                Ponto figuraModificada = figuraAtual;
                figuraModificada.Espessura = 3; //modifica a espessura
                figuraModificada.Desenhar(Color.Red, g);  //desenha ela excluisvamente em vermelho
            }
        }

        private void pbAreaDesenho_MouseMove(object sender, MouseEventArgs e)
        {
            stMensagem.Items[3].Text = e.X + "," + e.Y; //atualiza as coordenadas do mouse
        }

        private void btnEscolherCor_Click(object sender, EventArgs e)
        {
            limparEsperas();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                corAtual = colorDialog.Color; //obtem a cor escolhida

                figurasSelecionadas.IniciarPercursoSequencial();
                while (figurasSelecionadas.PodePercorrer()) // redesenha figuras com cor escolhida
                {
                    Ponto figuraAtual = figurasSelecionadas.Atual.Info;
                    figuraAtual.Cor = colorDialog.Color; // atualiza a cor da figura
                    figuraAtual.Espessura = 2;
                }
                figurasSelecionadas = new ListaSimples<Ponto> { }; // deselecionar figuras 
                pbAreaDesenho.Invalidate(); // redesenha

                stMensagem.Items[1].Text = $"Cor selecionada: {corAtual.Name}";
            }
        }


        private void btnPonto_Click(object sender, EventArgs e)
        {
            limparEsperas();
            stMensagem.Items[1].Text = "clique no local do ponto desejado:";
            esperaPonto = true;
        }

        private void btnReta_Click(object sender, EventArgs e)
        {
            limparEsperas();
            stMensagem.Items[1].Text = "Clique no local do ponto inicial da reta:";
            esperaInicioReta = true;
        }

        private void btnCirculo_Click(object sender, EventArgs e)
        {
            limparEsperas();
            stMensagem.Items[1].Text = "Clique no centro do círculo:";
            esperaInicioCirculo = true;
        }

        private void btnRetangulo_Click(object sender, EventArgs e)
        {
            limparEsperas();
            stMensagem.Items[1].Text = "Clique no ponto inicial do retângulo:";
            esperaInicioRetangulo = true;
        }

        private void btnElipse_Click(object sender, EventArgs e)
        {
            limparEsperas();
            stMensagem.Items[1].Text = "Clique no ponto inicial da elipse:";
            esperaInicioElipse = true;
        }

        private void btnPolilinha_Click(object sender, EventArgs e)
        {
            // ao clicar uma vez começa a desenhar, ao clicar novamente finaliza desenho
            limparEsperas();
            if (!salvou)
            {
                stMensagem.Items[1].Text = "Clique para adicionar pontos à polilinha.";
                desenhandoPolilinha = true;
            }
            salvou = false;
        }

        private void pbAreaDesenho_MouseClick(object sender, MouseEventArgs e)
        {
            if (esperaPonto)
            {
                Ponto pontoInicial = new Ponto(e.X, e.Y, corAtual);
                figuras.InserirAposFim(pontoInicial);
                pontoInicial.Desenhar(pontoInicial.Cor, pbAreaDesenho.CreateGraphics());
                esperaPonto = false;
                stMensagem.Items[1].Text = "";
            }
            else if (esperaInicioReta)
            {
                p1.Cor = corAtual;
                p1.X = e.X;
                p1.Y = e.Y;
                esperaInicioReta = false;
                esperaFimReta = true;
                stMensagem.Items[1].Text = "Clique no ponto final da reta";
            }
            else if (esperaFimReta)
            {
                Reta novaLinha = new Reta(p1.X, p1.Y, e.X, e.Y, corAtual);
                figuras.InserirAposFim(novaLinha);
                novaLinha.Desenhar(novaLinha.Cor, pbAreaDesenho.CreateGraphics());
                esperaFimReta = false;
                stMensagem.Items[1].Text = "";
            }
            else if (esperaInicioCirculo)
            {
                p1.X = e.X;
                p1.Y = e.Y;
                esperaInicioCirculo = false;
                esperaFimCirculo = true;
                stMensagem.Items[1].Text = "Clique no ponto final para definir o círculo";
            }
            else if (esperaFimCirculo) // crie círculo com base em um retangulo virtual
            {
                int diametro = Math.Min(Math.Abs(e.X - p1.X), Math.Abs(e.Y - p1.Y));
                int centroX = p1.X < e.X ? p1.X : p1.X - diametro;
                int centroY = p1.Y < e.Y ? p1.Y : p1.Y - diametro;

                Circulo novoCirculo = new Circulo(centroX + diametro / 2, centroY + diametro / 2, diametro / 2, corAtual);
                figuras.InserirAposFim(novoCirculo);
                novoCirculo.Desenhar(novoCirculo.Cor, pbAreaDesenho.CreateGraphics());
                esperaFimCirculo = false;
                stMensagem.Items[1].Text = "";
            }
            else if (esperaInicioRetangulo)
            {
                p1.X = e.X;
                p1.Y = e.Y;
                esperaInicioRetangulo = false;
                esperaFimRetangulo = true;
                stMensagem.Items[1].Text = "Clique no ponto final para definir o retângulo";
            }
            else if (esperaFimRetangulo)
            {
                Retangulo novoRetangulo = new Retangulo(p1.X, p1.Y, e.X, e.Y, corAtual);
                figuras.InserirAposFim(novoRetangulo);
                novoRetangulo.Desenhar(novoRetangulo.Cor, pbAreaDesenho.CreateGraphics());
                esperaFimRetangulo = false;
                stMensagem.Items[1].Text = "";
            }
            else if (esperaInicioElipse)
            {
                // Definir o ponto inicial da elipse
                p1.X = e.X;
                p1.Y = e.Y;
                esperaInicioElipse = false;
                esperaFimElipse = true;
                stMensagem.Items[1].Text = "Clique no ponto final para definir a elipse";
            }
            else if (esperaFimElipse) // crie Elipse com base em um retangulo virtual
            { 
                // Calcula a largura e altura da elipse
                int larguraElipse = Math.Abs(e.X - p1.X);
                int alturaElipse = Math.Abs(e.Y - p1.Y);

                // Define o ponto superior esquerdo da elipse
                int xInicial = Math.Min(p1.X, e.X);
                int yInicial = Math.Min(p1.Y, e.Y);

                // Cria a nova elipse com os valores calculados
                Elipse novaElipse = new Elipse(xInicial + larguraElipse / 2, yInicial + alturaElipse / 2, larguraElipse, alturaElipse, corAtual);
                figuras.InserirAposFim(novaElipse);
                novaElipse.Desenhar(novaElipse.Cor, pbAreaDesenho.CreateGraphics());

                esperaFimElipse = false;
                stMensagem.Items[1].Text = "";
            }
            if (desenhandoPolilinha)
            {
                Ponto novoPonto = new Ponto(e.X, e.Y, corAtual);
                pontosPolilinha.Add(novoPonto);

                if (pontosPolilinha.Count > 1)
                {
                    // Desenha o segmento de reta entre o último ponto e o anterior
                    Graphics g = pbAreaDesenho.CreateGraphics();
                    Pen pen = new Pen(corAtual, 2);
                    Ponto pontoAnterior = pontosPolilinha[pontosPolilinha.Count - 2];
                    g.DrawLine(pen, pontoAnterior.X, pontoAnterior.Y, novoPonto.X, novoPonto.Y);
                }
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            limparEsperas();
            if (dlgSalvar.ShowDialog() == DialogResult.OK)
            {
                // Cria o StreamWriter para escrever no arquivo
                StreamWriter arqFiguras = new StreamWriter(dlgSalvar.FileName);

                // Escrevendo o cabeçalho com o tamanho do pbAreaDesenho
                string header = $"{pbAreaDesenho.Left,-5}{pbAreaDesenho.Top,-5}{pbAreaDesenho.Width,-5}{pbAreaDesenho.Height,-5}";
                arqFiguras.WriteLine(header);

                // Percorrendo todas as figuras e escrevendo no arquivo
                figuras.IniciarPercursoSequencial();
                while (figuras.PodePercorrer())
                    arqFiguras.WriteLine(figuras.Atual.Info.ToString());

                arqFiguras.Close(); // fecha arquivo
            }
        }

        private void btnAddFiguraSelecionada_Click(object sender, EventArgs e)
        {
            limparEsperas();
            figuras.IniciarPercursoSequencial();
            int contador = 0;
            bool achou = false;

            while (figuras.PodePercorrer())
            {
                if (contador == int.Parse(tbIndiceFigSelecionada.Text)) // se o indice inserido for número
                {
                    // Verifica se a figura já está selecionada
                    if (!figurasSelecionadas.ExisteDado(figuras.Atual.Info))
                    {
                        figurasSelecionadas.InserirAposFim(figuras.Atual.Info);
                        achou = true;
                    }
                    else
                    {
                        MessageBox.Show("Figura já selecionada.");
                        return; // Sai do método se a figura já estiver selecionada
                    }
                }
                contador++;
            }

            if (!achou)
                MessageBox.Show("Índice de figura inválido para seleção");

            pbAreaDesenho.Invalidate();

        }

        private void btnRemoveFiguraSelecionada_Click(object sender, EventArgs e)
        {
            figurasSelecionadas = new ListaSimples<Ponto>();
            pbAreaDesenho.Invalidate();
        }


        private void btnDeletar_Click(object sender, EventArgs e)
        {
            figurasSelecionadas.IniciarPercursoSequencial();

            while (figurasSelecionadas.PodePercorrer())
            {
                // Obtém a figura atual selecionada
                Ponto figuraAtual = figurasSelecionadas.Atual.Info;

                // Remove a figura da lista de figuras
                figuras.RemoverDado(figuraAtual);
            }

            // Limpa a lista de figuras selecionadas após a remoção
            figurasSelecionadas = new ListaSimples<Ponto>();
            pbAreaDesenho.Invalidate();
        }

    }
}

