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
    class Circulo : Ponto
    {
        // herda o ponto central (x, y) da classe Ponto
        int raio;
        public int Raio
        {
            get { return raio; }
            set 
            {
                if (value <= 0)
                    throw new Exception("Raio não pode ser 0 ou menor");
                raio = value;
            }
        }
        public Circulo(int xCentro, int yCentro, int novoRaio, Color novaCor) :
        base(xCentro, yCentro, novaCor) // construtor de Ponto(x,y)
        {
            Raio = novoRaio; // chama setter 
        }
        public override void Desenhar(Color corDesenho, Graphics g)
        {
            Pen pen = new Pen(corDesenho, base.Espessura);
            g.DrawEllipse(pen, base.X - raio, base.Y - raio, // centro - raio
            2 * raio, 2 * raio); // centro + raio
        }

        public override string ToString()
        {
            return transformaString("c", 5) + transformaString(X, 5) +
                   transformaString(Y, 5) + transformaString(Cor.R, 5) +
                   transformaString(Cor.G, 5) + transformaString(Cor.B, 5) +
                   transformaString(Raio, 5);
        }

    }

}
