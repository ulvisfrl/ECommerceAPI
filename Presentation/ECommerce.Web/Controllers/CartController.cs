
using ECommerce.Web.Models.Carts;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace ECommerce.Web.Controllers;

public class CartController : Controller
{
    private readonly HttpClient _httpClient;

    public CartController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ECommerceAPI");
    }

    public async Task<IActionResult> Index()
    {
        var cart = await _httpClient.GetFromJsonAsync<CartResponseDto>(
            "api/cart");

        return View(cart ?? new CartResponseDto());
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCartItemDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/cart/items", dto);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Məhsul səbətə əlavə edilə bilmədi.";
            return RedirectToAction("Index", "Game");
        }

        TempData["Success"] = "Məhsul səbətə əlavə edildi!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Remove(Guid itemId)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/cart/items/{itemId}");

        if (!response.IsSuccessStatusCode)
            TempData["Error"] = "Məhsul silinə bilmədi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Clear()
    {
        var response = await _httpClient.DeleteAsync("api/cart");

        if (!response.IsSuccessStatusCode)
            TempData["Error"] = "Səbət boşaldıla bilmədi.";

        return RedirectToAction(nameof(Index));
    }
}
