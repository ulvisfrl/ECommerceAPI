using ECommerce.Web.Models.Products;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers
{
    public class SubscriptionController : Controller
    {
        readonly HttpClient _httpClient;

        public SubscriptionController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ECommerceAPI");
        }

        public async Task<IActionResult> Index()
        {
            var products = await _httpClient.GetFromJsonAsync
                <PagedResponse<ProductResponseDto>>("api/products?productType=2");

            return View(products);
        }
    }
}
