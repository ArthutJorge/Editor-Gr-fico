// Arthur Gama Jorge 23578
// Ion Mateus Nunes Oprea 23135

using System.Windows.Forms;
using System;

public class ListaSimples<Dado>
    where Dado : IComparable<Dado>
{
    private NoLista<Dado> primeiro; 
    private NoLista<Dado> ultimo;
    private NoLista<Dado> anterior, atual;
    private int quantosNos;

    private bool primeiroAcessoDoPercurso;

    public ListaSimples()
    {
        primeiro = ultimo = anterior = atual = null;
        quantosNos = 0;
        primeiroAcessoDoPercurso = false;
    }

    public void IniciarPercursoSequencial()
    {
        primeiroAcessoDoPercurso = true;
        atual = primeiro;
        anterior = null;
    }

    public bool PodePercorrer()
    {
        if (!primeiroAcessoDoPercurso)
        {
            anterior = atual;
            atual = atual.Prox;
        }
        else
        {
            primeiroAcessoDoPercurso = false;
        }

        return atual != null;
    }

    public void PercorrerLista()
    {
        atual = primeiro;
        while (atual != null)
        {
            Console.WriteLine(atual.Info);
            atual = atual.Prox;
        }
    }

    public bool EstaVazia
    {
        get { return primeiro == null; }
    }

    public NoLista<Dado> Primeiro
    {
        get
        {
            return primeiro;
        }
    }

    public NoLista<Dado> Ultimo
    {
        get
        {
            return ultimo;
        }
    }

    public int QuantosNos
    {
        get { return quantosNos; }
    }

    public NoLista<Dado> Atual
    {
        get
        {
            return atual;
        }
    }

    public void InserirAntesDoInicio(Dado novoDado)
    {
        var novoNo = new NoLista<Dado>(novoDado, primeiro);

        if (ultimo == null)
            ultimo = novoNo;

        primeiro = novoNo;
        quantosNos++;
    }

    public void InserirAposFim(Dado novoDado)
    {
        var novoNo = new NoLista<Dado>(novoDado, null);

        if (EstaVazia)
        {
            primeiro = novoNo;
        }
        else
        {
            ultimo.Prox = novoNo;
        }

        ultimo = novoNo;
        quantosNos++;
    }

    public void Listar(ListBox umListBox)
    {
        umListBox.Items.Clear();
        atual = primeiro;
        while (atual != null)
        {
            umListBox.Items.Add(atual.Info.ToString());
            atual = atual.Prox;
        }
    }

    public bool ExisteDado(Dado outroProcurado)
    {
        anterior = null;
        atual = primeiro;

        if (EstaVazia) //se esta vazia, nao existem dados, inclusive o procurado
            return false;

        bool achou = false;

        while (atual != null)  // verifica cada ponto se é igual ao passado como parametro
        {
            if (outroProcurado.CompareTo(atual.Info) == 0)
            {
                achou = true;
                break;
            }

            anterior = atual;
            atual = atual.Prox;
        }

        return achou;
    }


    public bool InserirEmOrdem(Dado dados)
    {
        if (!ExisteDado(dados))
        {
            if (EstaVazia)
                InserirAntesDoInicio(dados); // novo nó é o primeiro da lista
            else if (anterior == null && atual != null)
                InserirAntesDoInicio(dados); // liga novo antes do primeiro
            else
                InserirNoMeio(dados); // insere entre os nós anterior e atual

            return true; // significa que incluiu
        }
        return false; // significa que não incluiu
    }

    public bool RemoverDado(Dado aExcluir)
    {
        if (ExisteDado(aExcluir)) // existeDado configurou 
        {                         // atual e anterior
            quantosNos--;

            if (atual == primeiro)  // se vamos excluir o 1o nó
            {
                primeiro = primeiro.Prox;
                if (primeiro == null)  // esvaziou
                    ultimo = null;
            }
            else if (atual == ultimo)    // se vamos excluir o último nó
            {
                ultimo = anterior;
                ultimo.Prox = null;
            }
            else
            {
                anterior.Prox = atual.Prox;
                atual.Prox = null;
            }
            return true;
        }
        return false;
    }

    private void InserirNoMeio(Dado dados)
    {
        var novo = new NoLista<Dado>(dados, null);
        anterior.Prox = novo; // liga anterior ao novo
        novo.Prox = atual; // e novo no atual
        if (anterior == ultimo) // se incluiu ao final da lista,
            ultimo = novo; // atualiza o apontador ultimo
        quantosNos++; // incrementa número de nós da lista
    }

    public void Ordenar()
    {
        ListaSimples<Dado> ordenada = new ListaSimples<Dado>();
        while (!this.EstaVazia)
        {
            // Lógica para ordenar
        }
        this.primeiro = ordenada.primeiro;
        this.ultimo = ordenada.ultimo;
        this.quantosNos = ordenada.quantosNos;
    }

    public int Contar()
    {
        int cont = 0;

        for (atual = primeiro;
            atual != null;
            cont++, atual = atual.Prox) ;

        return cont;
    }
}
