using Xunit;
using FgvOrdenacao.Domain;
using System.Collections.Generic;

namespace FgvOrdenacao.Tests;

public class UnitTest1
{
    [Fact]
    public void Deve_Ordenar_Livros_Conforme_Tabela_FGV()
    {
        // ARRANGE - Dados em memória (conforme dica 1)
        var service = new BookOrdererService("Desc");
        var livros = new List<Book>
        {
            new Book { Id = 1, Title = "Java How to Program", AuthorName = "Deitel & Deitel", EditionYear = 2007 },
            new Book { Id = 2, Title = "Patterns of Enterprise Application Architecture", AuthorName = "Martin Fowler", EditionYear = 2002 },
            new Book { Id = 3, Title = "Head First Design Patterns", AuthorName = "Elisabeth Freeman", EditionYear = 2004 },
            new Book { Id = 4, Title = "Internet & World Wide Web How to Program", AuthorName = "Deitel & Deitel", EditionYear = 2007 }
        };

        // ACT - Chamada do serviço (conforme dica 3)
        var resultado = service.Order(livros);

        // ASSERT - Validação do teste unitário (conforme dica 4)
        Assert.Equal(4, resultado[0].Id);
        Assert.Equal(1, resultado[1].Id);
        Assert.Equal(3, resultado[2].Id);
        Assert.Equal(2, resultado[3].Id);
    }

    [Fact]
    public void Deve_Lancar_Excecao_Quando_Lista_For_Nula()
    {
        var service = new BookOrdererService();
        Assert.Throws<OrdenacaoException>(() => service.Order(null!));
    }
}