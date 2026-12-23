namespace ECommerce.Application.Interfaces.Services;

public interface IGuestTokenService
{
    Guid GetOrCreateToken();
}