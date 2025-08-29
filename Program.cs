using System;
class Program
{
    static void Main(string[] args)
    {
        biblioteca B1 = new biblioteca();
        string titulo, autor, editora;
        int op = 0;
        while (op != 5)
        {
            Console.WriteLine("1 - Adiciona Livro\n2 - Pesquisar Livro\n3 - Mostrar todos os Livros\n4 - Quantidade total de Livros\n5 - Sair");
            Console.WriteLine("Digite qual opção deseja:");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 1:
                    Console.Write("Digite o titulo do livro:");
                    titulo = Console.ReadLine();
                    Console.Write("Digite o autor: ");
                    autor = Console.ReadLine();
                    Console.Write("Digite a editora: ");
                    editora = Console.ReadLine();
                    Livro L1 = new Livro(titulo, autor, editora);
                    B1.AddLivro(L1);
                    break;
                case 2:
                    Console.Write("Digite o nome de um livro");
                    titulo = Console.ReadLine();
                    B1.VerificaLivro(titulo);
                    break;
                case 3:
                    B1.MostraTodos();
                    break;
                case 4:
                    Console.WriteLine(B1.QdtLivros());
                    break;
                default:
                    break;
            }
        }
    }
}
class Livro
{
    private string nome;
    private string autores;
    private string editora;
    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }
    public string Autores
    {
        get { return autores; }
        set { autores = value; }
    }
    public string Editora
    {
        get { return editora; }
        set { editora = value; }
    }
    public Livro(string nome, string autores, string editora)
    {
        this.nome = nome;
        this.autores = autores;
        this.editora = editora;
    }
    public Livro() { }
}
class biblioteca
{
    private Livro[] acervo;
    private int numLivros = 0;
    private const int maxLivro = 50;
    public Livro[] Acervo
    {
        get { return acervo; }
        set { acervo = value; }
    }
    public int NumLivros
    {
        get { return numLivros; }
        set { numLivros = value; }
    }
    public int MaxLivro
    {
        get { return maxLivro; }
    }
    public biblioteca()
    {
        acervo = new Livro[maxLivro];
    }
    public void AddLivro(string nome, string autores, string editora)
    {
        Livro tmp = new Livro(nome, autores, editora);
        AddLivro(tmp);
    }
    public void AddLivro(Livro livro)
    {
        if (numLivros < maxLivro)
        {
            for (int i = 0; i < maxLivro; i++)
            {
                if (acervo[i] == null)
                {
                    acervo[i] = livro;
                    numLivros++;
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Quantidade maxima de livro adicionado!");
        }
    }
    public void VerificaLivro(string nome)
    {
        bool encontrado = false;
        foreach (Livro tmp in acervo)
        {
            if (tmp.Nome == nome)
            {
                encontrado = true;
                Console.WriteLine($"{tmp.Nome} {tmp.Autores} {tmp.Editora}");
                break;
            }
        }
        if (encontrado == true)
        {
        }
        else
        {
            Console.Write("NULL");
        }
    }
    public void MostraTodos()
    {
        foreach (Livro tmp in acervo)
        {
            if (tmp != null)
            {
                Console.Write($"{tmp.Nome}");
                Console.WriteLine();
            }
        }
    }
    public int QdtLivros()
    {
        return numLivros;
    }
}