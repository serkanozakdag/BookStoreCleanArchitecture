using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Unit>
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        private readonly IBookLookupService _lookup;

        public UpdateBookCommandHandler(IRepositoryManager manager, IMapper mapper, IBookLookupService lookup)
        {
            _manager = manager;
            _mapper = mapper;
            _lookup = lookup;
        }

        public async Task<Unit> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _lookup.GetOneBookAndCheckExists(request.Id,request.TrackChange);
                entity = _mapper.Map<Book>(request);
                         _manager.Book.Update(entity);
            
            await _manager.SaveAsync();
            return Unit.Value;
        }
    }
}
