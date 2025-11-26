using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.Features.Books.Commands
{
    public abstract record BooksCommandForManipulation
    {
        public String? Title { get; init; }
        public decimal Price { get; init; }
        public bool TrackChange { get; init; } = false;

        
    }
}
