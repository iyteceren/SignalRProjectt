using Microsoft.AspNetCore.Mvc;
using SignalRWebUI.Dtos.MessageDtos;

namespace SignalRWebUI.Controllers
{
    public class MessageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ClientUserCount()
        {
            return View();
        }
    }
}
