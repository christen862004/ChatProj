using ChatProj.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ChatProj.Controllers
{
    public class ProuctController : Controller
    {
        private readonly IHubContext<ProductHub> hub;

        public ProuctController(IHubContext<ProductHub> hub)
        {
            this.hub = hub;
        }
        public IActionResult New()
        {
            return View();
        }
        public IActionResult Index()
        {
            List<string> products= new List<string>() { "p1", "p2" };
            return View("Index",products);
        }



        public IActionResult SaveNew(string ProductName)
        {
            //dddb
            //Push
            hub.Clients.All.SendAsync("NewProductAdded", ProductName);
            hub.Clients.All.SendAsync("QuantityChange", ProductName,4);

            return View("New");

        }
    }
}
