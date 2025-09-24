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
    class Reta : Ponto  //herança com a classe ponto
    {
        private Ponto pontoFinal;

        public Ponto PontoFinal { get { return pontoFinal; } }

        public Reta(int x1, int y1, int x2, int y2, Color novaCor) : base(x1, y1, novaCor) //construtor da classe e ancestral
        {
            pontoFinal = new Ponto(x2, y2, novaCor);
        }

        public override void Desenhar(Color corDesenho, Graphics g) 
        {
            Pen pen = new Pen(corDesenho, base.Espessura);
            g.DrawLine(pen, base.X, base.Y, pontoFinal.X, pontoFinal.Y);
        }

        public override string ToString() //padrao para escrever no arquivo
        {
            return transformaString("l", 5) + transformaString(X, 5) +
                   transformaString(Y, 5) + transformaString(Cor.R, 5) +
                   transformaString(Cor.G, 5) + transformaString(Cor.B, 5) +
                   transformaString(PontoFinal.X, 5) + transformaString(PontoFinal.Y, 5);
        }
    }
}
