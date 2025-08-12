using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.SliderDtos;
using System.Text;

namespace SignalRWebUI.ViewComponents.DefaultComponents
{
    public class _DefaultSliderPartialComponent : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultSliderPartialComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        ////public async Task<IActionResult> Index()
        ////{
        ////    var client = _httpClientFactory.CreateClient();
        ////    var responseMessage = await client.GetAsync("https://localhost:7052/api/About");
        ////    if (responseMessage.IsSuccessStatusCode)
        ////    {
        ////        var jsonData = await responseMessage.Content.ReadAsStringAsync();
        ////        var values = JsonConvert.DeserializeObject<List<ResultAboutDto>>(jsonData);
        ////        return View(values);
        ////    }
        ////    return View(new List<ResultAboutDto>());
        ////}
        ////[HttpGet]
        ////public IActionResult CreateAbout()
        ////{

        ////    return View();
        ////}
        ////[HttpPost]
        ////public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
        ////{
        ////    var client = _httpClientFactory.CreateClient();
        ////    var jsonData = JsonConvert.SerializeObject(createAboutDto);
        ////    StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
        ////    var responseMessage = await client.PostAsync("https://localhost:7052/api/About", stringContent);
        ////    if (responseMessage.IsSuccessStatusCode)
        ////    {

        ////        return RedirectToAction("Index");
        ////    }

        ////    return View();
        ////}
        ////public async Task<IActionResult> DeleteAbout(int id)
        ////{
        ////    var client = _httpClientFactory.CreateClient();
        ////    var responseMessage = await client.DeleteAsync($"https://localhost:7052/api/About/{id}");
        ////    if (responseMessage.IsSuccessStatusCode)
        ////    {

        ////        return RedirectToAction("Index");
        ////    }
        ////    return View();
        ////}
        ////[HttpGet]
        ////public async Task<IActionResult> UpdateAbout(int id)
        ////{
        ////    var client = _httpClientFactory.CreateClient();
        ////    var responseMessage = await client.GetAsync($"https://localhost:7052/api/About/{id}");
        ////    if (responseMessage.IsSuccessStatusCode)
        ////    {
        ////        var jsonData = await responseMessage.Content.ReadAsStringAsync();
        ////        var values = JsonConvert.DeserializeObject<UpdateAboutDto>(jsonData);
        ////        return View(values);
        ////    }
        ////    return View();
        ////}
        ////[HttpPost]
        ////public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
        ////{
        ////    var client = _httpClientFactory.CreateClient();
        ////    var jsonData = JsonConvert.SerializeObject(updateAboutDto);
        ////    StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
        ////    var responseMessage = await client.PutAsync("https://localhost:7052/api/About/", stringContent);

        ////    if (responseMessage.IsSuccessStatusCode)
        ////    {

        ////        return RedirectToAction("Index");
        ////    }
        ////    return View();
        ////}
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7052/api/Sliders");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultSliderDto>>(jsonData);
                return View(values);
            }

            // Hata durumunda boş liste veya null döndürme:
            return View(new List<ResultSliderDto>());
        }

    }

}