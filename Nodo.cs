public class Nodo
{
    public int valor;           // dato que guarda el nodo
    public Nodo izquierdo;      // hijo izquierdo
    public Nodo derecho;        // hijo derecho

    public Nodo(int valor)
    {
        this.valor = valor;
        this.izquierdo = null;
        this.derecho = null;
    }
}