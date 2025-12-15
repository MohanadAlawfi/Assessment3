using Microsoft.AspNetCore.Mvc;

public class CookieController : Controller
{
    public IActionResult SetCookie()
    {
        Response.Cookies.Append("UserName", "Mohand", new CookieOptions
        {
            Expires = DateTime.Now.AddMinutes(30)
        });

        return Content("Cookie has been set!");
    }

    public IActionResult GetCookie()
    {
        var userName = Request.Cookies["UserName"];

        if (string.IsNullOrEmpty(userName))
        {
            return Content("Cookie not found!");
        }

        return Content($"Cookie Value: {userName}");
    }

    public IActionResult DeleteCookie()
    {
        Response.Cookies.Delete("UserName");
        return Content("Cookie has been deleted!");
    }
}
