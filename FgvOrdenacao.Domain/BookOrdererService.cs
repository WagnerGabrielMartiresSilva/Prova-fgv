using System;
using System.Collections.Generic;
using System.Linq;

namespace FgvOrdenacao.Domain; // Estilo moderno: use o ; e NÃO use chaves { } no final

public class BookOrdererService : IBooksOrderer
{
    // REQUISITO: O serviço deve aceitar uma configuração (opcional para o teste)
    private readonly string _direcaoOrdenacao;

    public BookOrdererService(string direcao = "Desc")
    {
        _direcaoOrdenacao = direcao;
    }

    public List<Book> Order(List<Book> books)
    {
        // REQUISITO 1: Pré-condição (Lançar exceção se nulo)
        if (books == null)
        {
            throw new OrdenacaoException("O conjunto de livros não pode ser nulo.");
        }

        // REQUISITO 2: Caso o conjunto esteja vazio, retorna ele mesmo
        if (!books.Any()) return books;

        // REQUISITO 3: Lógica de Ordenação conforme a tabela da FGV
        // Se a direção for "Desc", aplica a regra complexa (4, 1, 3, 2)
        if (_direcaoOrdenacao == "Desc")
        {
            return books
                .OrderByDescending(b => b.EditionYear) // Edição (Desc)
                .ThenByDescending(b => b.AuthorName)   // Autor (Desc)
                .ThenBy(b => b.Title)                  // Título (Asc)
                .ToList();
        }

        // Caso contrário, segue a regra padrão (Título Ascendente)
        return books.OrderBy(b => b.Title).ToList();
    }
}