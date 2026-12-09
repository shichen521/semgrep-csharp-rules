using System.Web.Mvc;

public class UsersController : Controller
{
    // ruleid: csharp-aspnet-request-validation-disabled
    [ValidateInput(false)]
    public ActionResult Create(string comment)
    {
        return Content(comment);
    }

    // ok: csharp-aspnet-request-validation-disabled
    [ValidateInput(true)]
    public ActionResult Safe(string comment)
    {
        return Content(comment);
    }

    public void DisablePerPage()
    {
        var page = new System.Web.UI.Page();
        // ruleid: csharp-aspnet-request-validation-disabled
        page.ValidateRequest = false;
    }

    public void KeepDefault()
    {
        var page = new System.Web.UI.Page();
        // ok: csharp-aspnet-request-validation-disabled
        page.ValidateRequest = true;
    }
}
