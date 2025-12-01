using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.DataTransferObjects
{
    public abstract record BookDtoForManipulation
    {
        public string? Title { get; init; }
        public decimal Price { get; init; }
    }
}
