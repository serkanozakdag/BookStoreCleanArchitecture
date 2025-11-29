using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.Common.Exceptions
{
    public class BookNotFoundException : NotFoundException
    {
        public BookNotFoundException(int id) : base($"Book with ID: {id} was not found.")
        {
        }
    }
}
