// Arthur Gama Jorge 23578
// Ion Mateus Nunes Oprea 23135

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Grafico
{
    class Ponto : IComparable<Ponto>
    {
        private int x, y;
        private Color cor;
        private int espessura = 2;

        public Ponto(int cX, int cY, Color qualCor)
        {
            x = cX;
            y = cY;
            cor = qualCor;
        }

        public int X
        {
            get { return x; }
            set 
            {
                if (value < 0)
                    throw new Exception("Coordenadas negativas não são válidas");
                x = value; 
            }
        }
        public int Y
        {
            get { return y; }
            set 
            {
                if (value < 0)
                    throw new Exception("Coordenadas negativas não são válidas");
                y = value;
            }
        }
        public int Espessura
        {
            get { return espessura; }
            set 
            {
                if (value <= 0)
                    throw new Exception("Espressura deve ser maior que 0");
                espessura = value; 
            }
        }

        public Color Cor
        {
            get { return cor; }
            set { cor = value; }
        }

        public virtual void Desenhar(Color cor, Graphics g)
        {
            Pen pen = new Pen(cor,espessura);
            g.DrawEllipse(pen, x - 1, y - 1, 2, 2);
        }

        public int CompareTo(Ponto other)
        {
            int diferencaX = X - other.X;
            if (diferencaX == 0)
                return Y - other.Y;
            return diferencaX;
        }

        public String transformaString(int valor, int quantasPosicoes)
        {
            String cadeia = valor + "";
            while (cadeia.Length < quantasPosicoes)
                cadeia = "0" + cadeia;
            return cadeia.Substring(0, quantasPosicoes); // corta, se necessário, para
                                                         // tamanho máximo
        }
        public String transformaString(String valor, int quantasPosicoes)
        {
            String cadeia = valor + "";
            while (cadeia.Length < quantasPosicoes)
                cadeia = cadeia + " ";
            return cadeia.Substring(0, quantasPosicoes); // corta, se necessário, para
                                                         // tamanho máximo
        }
        public override String ToString()
        {
           return transformaString("p", 5) + transformaString(X, 5) +
               transformaString(Y, 5) + transformaString(Cor.R, 5) +
               transformaString(Cor.G, 5) + transformaString(Cor.B, 5);
        }

    }
}
