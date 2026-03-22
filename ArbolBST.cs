using System;

public class ArbolBST
{
    public Nodo raiz;

    // INSERTAR
    public void Insertar(int valor)
    {
        raiz = InsertarRec(raiz, valor);
    }

    private Nodo InsertarRec(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        if (valor < nodo.valor)
            nodo.izquierdo = InsertarRec(nodo.izquierdo, valor);
        else if (valor > nodo.valor)
            nodo.derecho = InsertarRec(nodo.derecho, valor);

        return nodo;
    }

    // BUSCAR
    public bool Buscar(int valor)
    {
        return BuscarRec(raiz, valor);
    }

    private bool BuscarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return false;
        if (nodo.valor == valor) return true;

        if (valor < nodo.valor)
            return BuscarRec(nodo.izquierdo, valor);
        else
            return BuscarRec(nodo.derecho, valor);
    }

    // ELIMINAR
    public Nodo Eliminar(Nodo nodo, int valor)
    {
        if (nodo == null) return nodo;

        if (valor < nodo.valor)
            nodo.izquierdo = Eliminar(nodo.izquierdo, valor);
        else if (valor > nodo.valor)
            nodo.derecho = Eliminar(nodo.derecho, valor);
        else
        {
            // sin hijos
            if (nodo.izquierdo == null && nodo.derecho == null)
                return null;

            // un hijo
            if (nodo.izquierdo == null)
                return nodo.derecho;
            if (nodo.derecho == null)
                return nodo.izquierdo;

            // dos hijos
            Nodo sucesor = Minimo(nodo.derecho);
            nodo.valor = sucesor.valor;
            nodo.derecho = Eliminar(nodo.derecho, sucesor.valor);
        }
        return nodo;
    }

    // MINIMO
    public Nodo Minimo(Nodo nodo)
    {
        while (nodo.izquierdo != null)
            nodo = nodo.izquierdo;
        return nodo;
    }

    // MAXIMO
    public Nodo Maximo(Nodo nodo)
    {
        while (nodo.derecho != null)
            nodo = nodo.derecho;
        return nodo;
    }

    // RECORRIDOS
    public void Inorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Inorden(nodo.izquierdo);
            Console.Write(nodo.valor + " ");
            Inorden(nodo.derecho);
        }
    }

    public void Preorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.valor + " ");
            Preorden(nodo.izquierdo);
            Preorden(nodo.derecho);
        }
    }

    public void Postorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Postorden(nodo.izquierdo);
            Postorden(nodo.derecho);
            Console.Write(nodo.valor + " ");
        }
    }

    // ALTURA
    public int Altura(Nodo nodo)
    {
        if (nodo == null) return -1;

        int izq = Altura(nodo.izquierdo);
        int der = Altura(nodo.derecho);

        return Math.Max(izq, der) + 1;
    }

    // LIMPIAR
    public void Limpiar()
    {
        raiz = null;
    }
}