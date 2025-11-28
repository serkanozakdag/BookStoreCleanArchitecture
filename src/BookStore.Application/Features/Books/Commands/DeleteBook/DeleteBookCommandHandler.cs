using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Interfaces;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IloggerService _logger;

        public DeleteBookCommandHandler(IRepositoryManager manager, IloggerService logger)
        {
            _manager = manager;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {

            // check entity 
            var entity = await _manager.Book.GetOneBookByIdAsync(request.id,false);
           
            if (entity is null) 
            {
                string errorMessage = $"Book with id:{request.id} could not found.";
                _logger.LogInfo(errorMessage);
                throw new Exception(errorMessage);
            }
               
            _manager.Book.DeleteOneBook(entity);
            await _manager.SaveAsync(); ;
            return Unit.Value;

        }
    }
}
