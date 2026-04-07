using System;
namespace FgvOrdenacao.Domain
{
    // Esta é a classe que o seu Controller está tentando usar no 'catch'
    public class OrdenacaoException : Exception
    {
        public OrdenacaoException(string message) : base(message)
        {
        }
    }
}