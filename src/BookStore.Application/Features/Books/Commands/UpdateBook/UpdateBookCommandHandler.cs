using BookStore.Application.Features.Books.Commands.DeleteBook;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
    {
        private readonly IRepositoryManager _manager;

        public UpdateBookCommandHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            // check entity
            var entity = await _manager.Book.GetOneBookByIdAsync(request.Id, false);
            
            
            if (entity is null)
                throw new Exception($"Book with id:{request.Id} could not found.");

            entity.Title = request.Title;
            entity.Price = request.Price;

             _manager.Book.Update(entity);
            await _manager.SaveAsync();
           
        }
    }
}
