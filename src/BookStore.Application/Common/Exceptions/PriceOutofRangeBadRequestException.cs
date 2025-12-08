namespace BookStore.Application.Common.Exceptions
{
    public class PriceOutofRangeBadRequestException : BadRequestException
    {
        public PriceOutofRangeBadRequestException() : base("Maximum price must be greater than minimum price.")
        {
        }
    }
}
