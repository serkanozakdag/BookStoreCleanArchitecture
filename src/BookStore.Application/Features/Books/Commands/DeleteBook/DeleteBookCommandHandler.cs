using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Application.Interfaces;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;

        public DeleteBookCommandHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {

            // check entity 
            var entity = await _manager.Book.GetOneBookByIdAsync(request.id,false);
           
            if (entity is null)
                throw new Exception($"Book with id:{request.id} could not found.");

            _manager.Book.DeleteOneBook(entity);
            await _manager.SaveAsync(); ;
            return Unit.Value;

        }
    }
}
