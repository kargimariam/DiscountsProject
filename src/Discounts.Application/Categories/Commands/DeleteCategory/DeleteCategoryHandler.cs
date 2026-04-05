using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Application.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IOfferRepository _offerRepo;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCategoryHandler(ICategoryRepository categoryRepo, IOfferRepository offerRepo, IUnitOfWork unitOfWork)
        {
            _categoryRepo = categoryRepo;
            _offerRepo = offerRepo;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            var category = await _categoryRepo.GetByIdAsync(request.Id, ct);
            if (category == null) throw new NotFoundException("Category", request.Id);

            category.IsDeleted = true;
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
