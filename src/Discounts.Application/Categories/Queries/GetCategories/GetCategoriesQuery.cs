using Discounts.Application.Categories.Dtos;
using MediatR;


namespace Discounts.Application.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery : IRequest<List<CategoryDto>>;

}
