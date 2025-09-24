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
    class Polilinha : Ponto
    {
        private List<Ponto> pontos;

        public Polilinha(List<Ponto> pontos, Color cor) : base(pontos[0].X, pontos[0].Y, cor) //cosntrutor da classe e ancestral
        {
            this.pontos = pontos;
        }

        public override void Desenhar(Color corDesenho, Graphics g)
        {
            if (pontos.Count < 2) 
                return; // Não desenha se não houver pontos suficientes
            Pen pen = new Pen(corDesenho, base.Espessura);

            for (int i = 0; i < pontos.Count - 1; i++)  //para cada ponto, desenhar uma linha entre eles
                g.DrawLine(pen, pontos[i].X, pontos[i].Y, pontos[i + 1].X, pontos[i + 1].Y);
        }

        public override string ToString()
        {
            string resultado = "m    " +
                               $"{pontos[0].X,-5}" + $"{pontos[0].Y,-5}" + // Adiciona X e Y do ponto inicial
                               $"{Cor.R,-5}" + $"{Cor.G,-5}" + $"{Cor.B,-5}"; // Adiciona os valores RGB da cor

            // Adiciona os demais pontos 
            foreach (Ponto p in pontos)
                resultado += $"{p.X,-5}" + $"{p.Y,-5}";

            return resultado;
        }
    }
}
