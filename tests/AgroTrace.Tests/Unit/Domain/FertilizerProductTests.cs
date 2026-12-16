using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Exceptions;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class FertilizerProductTests
{
    [Fact]
    public void Create_ValidData_TrimsNameAndSetsType()
    {

        var product = FertilizerProduct.Create("  Nutribalance Foliar  ", TypeFertilizer.Foliar);

        product.Id.ShouldNotBe(Guid.Empty);
        product.Name.ShouldBe("Nutribalance Foliar");
        product.Type.ShouldBe(TypeFertilizer.Foliar);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsBusinessRuleException(string name)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            FertilizerProduct.Create(name, TypeFertilizer.Edaphic));

        exception.Code.ShouldBe("FERTILIZER_PRODUCT_NAME_REQUIRED");
    }
}
