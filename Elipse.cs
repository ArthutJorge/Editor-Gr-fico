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
    class Elipse : Ponto
    {
        private int raioHorizontal;
        private int raioVertical;

        public int RaioHorizontal
        {
            get { return raioHorizontal; }
            set 
            {
                if (value <= 0)
                    throw new Exception("Raio horizontal não pode ser 0 ou menor");
                raioHorizontal = value;
            }
        }

        public int RaioVertical
        {
            get { return raioVertical; }
            set 
            {
                if (value <= 0)
                    throw new Exception("Raio vertical não pode ser 0 ou menor");
                raioVertical = value;
            }
        }

        public Elipse(int x, int y, int novoRaioHorizontal, int novoRaioVertical, Color cor) : base(x, y, cor)
        {
            RaioHorizontal = novoRaioHorizontal; // chama setters
            RaioVertical = novoRaioVertical;
        }

        public override void Desenhar(Color cor, Graphics g)
        {
            Pen pen = new Pen(cor, base.Espessura);
            // Calcula o ponto de origem da elipse, subtraindo metade do raio horizontal e vertical para centralizá-la
            g.DrawEllipse(pen, base.X - raioHorizontal / 2, base.Y - raioVertical / 2, raioHorizontal, raioVertical);
        }

        public override string ToString()
        {
            return transformaString("o", 5) + transformaString(X, 5) +
                   transformaString(Y, 5) + transformaString(Cor.R, 5) +
                   transformaString(Cor.G, 5) + transformaString(Cor.B, 5) +
                   transformaString(RaioHorizontal, 5) + transformaString(RaioVertical, 5);
        }

    }
}
