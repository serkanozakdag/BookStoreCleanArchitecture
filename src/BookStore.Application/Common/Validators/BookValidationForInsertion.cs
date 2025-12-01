using BookStore.Application.DataTransferObjects;

namespace BookStore.Application.Common.Validators
{
    public class BookValidationForInsertion : BaseBookValidator<BookDtoForInsertion>
    {
        public BookValidationForInsertion()
        {

        }
    }
}
