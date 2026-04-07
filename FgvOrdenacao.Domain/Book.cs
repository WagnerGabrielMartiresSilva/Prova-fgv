using System;

namespace FgvOrdenacao.Domain
{
    public class Book
    {
        public int Id { get; set; } 

        public required string Title { get; set; }

        public required string AuthorName { get; set; }

        public int EditionYear { get; set; }
    }
}