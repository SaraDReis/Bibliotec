class ReservaLivros
{
    public bool estaComLivro { get; set; }
    public string? idReserva { get; set; }
    
    public DateTime emprestimo { get; set; } //quando vc pegou o livro de fato
    public DateTime devolucao { get; set; } //quando vai precisar devolver
    public DateTime pedido { get; set; } //quando vc solicitou o emprestimo


// public bool  ()
// {

// }
}