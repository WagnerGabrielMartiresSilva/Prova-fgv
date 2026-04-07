

namespace FgvOrdenacao.Domain
{
    public interface IBooksOrderer
    {
        List<Book> Order(List<Book> books);
    }
}