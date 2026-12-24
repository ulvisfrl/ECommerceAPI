
using ECommerce.Web.Models.Products;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace ECommerce.Web.Controllers;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ECommerceAPI");
    }

    public async Task<IActionResult> Index()
    {
        var response = await _httpClient.GetFromJsonAsync
            <PagedResponse<ProductResponseDto>>(
                "api/products?productType=1&pageNumber=1&pageSize=50");

        return View(response?.Items ?? new List<ProductResponseDto>());
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
