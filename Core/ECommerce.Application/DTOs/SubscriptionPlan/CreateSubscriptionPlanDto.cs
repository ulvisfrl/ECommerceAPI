public class CreateSubscriptionPlanDto
{
    public int DurationMonths { get; set; }

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
}