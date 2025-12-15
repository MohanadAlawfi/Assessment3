using Microsoft.AspNetCore.Mvc;

public class SessionController : Controller
{
    public IActionResult SetSession()
    {
        HttpContext.Session.SetString("UserEmail", "mohanad@example.com");
        HttpContext.Session.SetInt32("UserId", 1);

        return Content("Session data has been set!");
    }

    public IActionResult GetSession()
    {
        var userEmail = HttpContext.Session.GetString("UserEmail");
        var userId = HttpContext.Session.GetInt32("UserId");

        if (string.IsNullOrEmpty(userEmail) || userId == null)
        {
            return Content("Session data not found!");
        }

        return Content($"User Email: {userEmail}, User ID: {userId}");
    }

    public IActionResult ClearSession()
    {
        HttpContext.Session.Clear();
        return Content("All session data has been cleared!");
    }
}
