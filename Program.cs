using System.ComponentModel;

Admin adm = new Admin()
{
    NumInscrição = "FN001",
    Nome = "Vanessa",
    Email = "AdminBibliotec@gmail.com",
    Senha = "1234"
};

//LISTA DE ALUNOS
List<Aluno> alunos = new List<Aluno>()
{
    new Aluno { Nome = "Sara", RA = "1009.80.500", Email = "Sara@gmail.com", dataDeNascimento = new DateTime (2007,03,13)},

    new Aluno { Nome = "Saro", RA = "1108.90.600", Email = "Saroo@gmail.com", dataDeNascimento = new DateTime(2006,07,29)},

    new Aluno { Nome = "Sare", RA = "1207.10.700", Email = "Sareee@gmail.com", dataDeNascimento = new DateTime (2002,04,02)},

    new Aluno { Nome = "Sari", RA = "1306.00.800", Email = "Sariii@gmail.com", dataDeNascimento = new DateTime(2000,09,17)},
};

Livro catalogo = new Livro();

bool logado = false;
while (!logado)
{
    Console.WriteLine($"=== Login Administradora/o ===\n");

    Console.Write($"Email: ");
    string emailInput = Console.ReadLine()!;

    Console.Write($"Senha: ");
    string senhaInput = Console.ReadLine()!;
    if (emailInput == adm.Email && senhaInput == adm.Senha)
    {
        logado = true;
        Console.Write($"Login realizado com sucesso\n");
    }
    else
    {
        Console.Write($"Email ou senha incorretos, tente novamente. \n");
    }
}

bool sair = false;
while (!sair)
{
    Console.WriteLine($"=== Menu Principal\n");

    Console.WriteLine($"1- Cadastrar Livros");
    Console.WriteLine($"2- Remover Livros");
    Console.WriteLine($"3- Listar Livros");
    Console.WriteLine($"4- Listar Alunos");
    Console.WriteLine($"0- Sair\n");

    Console.WriteLine($"Escolher uma opção");
    string opcao = Console.ReadLine()!;
    switch (opcao)
    {
        case "1":
            Livro novoLivro = new Livro();
            Console.Write($"Digite o nome do Livro: ");
            novoLivro.Nome = Console.ReadLine()!;

            Console.Write($"Digite a categoria do produto: ");
            novoLivro.Genero = Console.ReadLine()!;

            Console.Write($"Digite a categoria do produto: ");
            novoLivro.Descricao = Console.ReadLine()!;

            Console.Write($"Digite a Classificação do produto: ");
            novoLivro.ClassificaçãoIndicativa = int.Parse(Console.ReadLine()!); //CONVERÇÃO DIRETA

            catalogo.CadastrarLivro(novoLivro);
            break;
        //
        case "2":
            if (catalogo.ListaVazia())
            {
                Console.WriteLine($"Nenhum livro cadastrado.");
                break;
            }

            Console.Write($"Digite o id do produto que vc quer excluir: \n");
            int idRemover;

            if (int.TryParse(Console.ReadLine(), out idRemover))
            {
                catalogo.RemoverLivro(idRemover);
            }
            else
            {
                Console.WriteLine($"Id inválido.");
            }
            break;
        //
        case "3":
            catalogo.ListarLivro();
            break;
        //
        case "4":
            Console.WriteLine($"=== Lista de alunos ===");

            int i = 1;
            foreach (var alun in alunos)
            {
                Console.WriteLine($"{i}. Nome: {alun.Nome} | RA: {alun.RA} | Emal: {alun.Email} | Data de nascimento: {alun.dataDeNascimento}");
                i++;
            }
            Console.WriteLine();
            break;

        case "0":
        sair = true;
        Console.WriteLine($"Saindo do Sistema..");
        break;
        
        default:
         Console.WriteLine($"Opção inválida, tente novamente.");
            break;
    }

}
