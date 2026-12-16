using AgroTrace.Domain.Aggregates.FertilizerProducts;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos
{
    public record RestrictiveInputDetailDto(
        Guid ApplicationFertilizerId,
        string FertilizerProductName,
        TypeFertilizer TypeFertilizer,
        DateTimeOffset DateStartApplyAt,
        int DaysGracePeriod,
        DateTimeOffset DateTimeFinishGracePeriod,
        int RemainingDays);
}
