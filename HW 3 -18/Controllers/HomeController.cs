using System.Diagnostics;
using HW_3__18.Models;
using Microsoft.AspNetCore.Mvc;

namespace HW_3__18.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpresss;Initial Catalog=BlogPosts;Integrated Security=True;TrustServerCertificate=true;";
        public IActionResult Index()
        {
            var mgr = new BlogPostManager(_connectionString);
            var vm = new BlogPostViewModel
            {
                BlogPosts = mgr.GetTopThreePosts(3)
            };
            return View(vm);
        }

    }
}
