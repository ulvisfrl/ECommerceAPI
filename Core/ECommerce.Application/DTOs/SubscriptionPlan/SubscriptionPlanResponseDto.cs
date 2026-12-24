public class SubscriptionPlanResponseDto
{
    public Guid Id { get; set; }

    public int DurationMonths { get; set; }

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
}