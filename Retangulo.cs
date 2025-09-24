// Arthur Gama Jorge 23578
// Ion Mateus Nunes Oprea 23135

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grafico
{
    class Retangulo : Ponto
    {
        private Ponto pontoFinal;

        public Retangulo(int x1, int y1, int x2, int y2, Color novaCor) : base(x1, y1, novaCor)
        {
            pontoFinal = new Ponto(x2, y2, novaCor);
        }

        public override void Desenhar(Color corDesenho, Graphics g)
        {
            Pen pen = new Pen(corDesenho, base.Espessura);
            int largura = Math.Abs(pontoFinal.X - base.X); //calculo de posicionamento
            int altura = Math.Abs(pontoFinal.Y - base.Y);

            int x = Math.Min(base.X, pontoFinal.X);
            int y = Math.Min(base.Y, pontoFinal.Y);

            g.DrawRectangle(pen, x, y, largura, altura);
        }

        public override string ToString()
        {
            return transformaString("r", 5) + transformaString(X, 5) +
                   transformaString(Y, 5) + transformaString(Cor.R, 5) +
                   transformaString(Cor.G, 5) + transformaString(Cor.B, 5) +
                   transformaString(pontoFinal.X, 5) + transformaString(pontoFinal.Y, 5);
        }

    }
}
