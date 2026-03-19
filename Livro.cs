class Livro
{
    //PROPRIEDADES
    private static int contadorId = 1;
    public string? Nome { get; set; }
    public int Id { get; set; }
    public string? Genero { get; set; }
    public string? Imagem { get; set; }
    public string? Descricao { get; set; }
    public int ClassificaçãoIndicativa{ get; set; }
    public string? Comentarios { get; set; }
    //METODOS

    private List<Livro> livros = new List<Livro>();
    public void CadastrarLivro(Livro livroParaCadastrar)
    {
        livroParaCadastrar.Id = contadorId++;
        livros.Add(livroParaCadastrar);

        Console.WriteLine($"Livro cadastrado com sucesso! id: {livroParaCadastrar.Id} | Nome:{livroParaCadastrar.Nome} | Genero:{livroParaCadastrar.Genero} | Descrição:{livroParaCadastrar.Descricao} | Classificação indicativa:{livroParaCadastrar.ClassificaçãoIndicativa} | Imagem: {livroParaCadastrar.Imagem}");

    }
    //REMOVER
    public void RemoverLivro(int id)
    {
        Livro? liv = livros.Find(l => l.Id == id);
        if (liv != null)
        {
            livros.Remove(liv);
            Console.WriteLine($"O Livro foi removido com sucesso!.\n");
        }
        else
        {
            Console.WriteLine($"Produto não encontrado. \n");
        }
    }
    //ADICIONAR
    public void ListarLivro()
    {
        Console.WriteLine($"=== Lista de Livros ===");
        if (livros.Count == 0)
        {
            Console.WriteLine($"Nenhum produto cadastrado \n");
            return;
        }
        foreach (var item in livros)
        {
            Console.WriteLine($"id:{item.Id} | Nome:{item.Nome} | Genero:{item.Genero} | Descrição:{item.Descricao} | Classificação indicativa:{item.ClassificaçãoIndicativa} | imagem:{item.Imagem}");
        }
    }
    //VERIFICAR LISTA 
    public bool ListaVazia()
    {
        return livros.Count == 0;
    }

// public void FiltrarLivro(string genero, List<Livro>
//     {
        
//     }

 }