using FluentValidation;
using Nalashaa.WarehouseManagement.InternalTransfer.Api.Models;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Validators;

public class CreateTransferRequestValidator : AbstractValidator<CreateTransferRequest>
{
    public CreateTransferRequestValidator()
    {
        RuleFor(x => x.SourceFacilityId)
            .NotEmpty().WithMessage("Source facility is required.");

        RuleFor(x => x.DestinationFacilityId)
            .NotEmpty().WithMessage("Destination facility is required.")
            .NotEqual(x => x.SourceFacilityId)
                .WithMessage("Source and destination facilities must be different.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one product item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .NotEmpty().WithMessage("Product ID is required.");

            item.RuleFor(i => i.RequestedQty)
                .GreaterThan(0).WithMessage("Requested quantity must be greater than zero.");
        });

        RuleFor(x => x.Items)
            .Must(items => items == null || items.Select(i => i.ProductId).Distinct().Count() == items.Count)
            .WithMessage("Duplicate products are not allowed in a single transfer order.");
    }
}
