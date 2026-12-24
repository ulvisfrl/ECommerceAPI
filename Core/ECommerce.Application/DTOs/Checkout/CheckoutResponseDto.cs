

public class CheckoutResponseDto
{
    public string Message { get; set; } = string.Empty;

    public List<CheckoutItemDto> Items { get; set; } = new();

    public decimal TotalPrice { get; set; }
}
