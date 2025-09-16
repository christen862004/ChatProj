using Microsoft.AspNetCore.Mvc;

namespace ChatProj.Controllers
{

    public class ChatController : Controller
    {
        //Chat/index
        //chat
        public IActionResult Index()
        {
            return View();
        }
    }
}
