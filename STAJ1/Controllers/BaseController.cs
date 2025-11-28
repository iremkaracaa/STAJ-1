using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var kullaniciId = HttpContext.Session.GetString("KullaniciId");
        if (string.IsNullOrEmpty(kullaniciId))
        {
            context.Result = new RedirectToActionResult("Giris", "Giris", null);
            return;
        }

        base.OnActionExecuting(context);
    }

    protected bool KullaniciYetkiliMi(string sayfa)
    {
        var yetkilerCsv = HttpContext.Session.GetString("Yetkiler") ?? "";
        if (string.IsNullOrEmpty(yetkilerCsv))
            return false;

        var yetkiler = yetkilerCsv.Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                                   .Select(y => y.Trim());

        return yetkiler.Contains(sayfa);
    }
}
