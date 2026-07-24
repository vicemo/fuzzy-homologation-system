using System.Linq;
using System.Web.Mvc;
using HOMOLOGATION_TOOL.Data;

namespace HOMOLOGATION_TOOL.Controllers
{
    public class BaseController : Controller
    {

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var roleRepo = new RoleRepository();

            var fullUser = User.Identity.Name;

            string username = "";

            if (!string.IsNullOrEmpty(fullUser))
            {
                username = fullUser.Contains("\\")
                    ? fullUser.Split('\\')[1]
                    : fullUser;

                username = username.Trim().ToUpper();
            }

            var roles = roleRepo.GetUserRoles(username);
            var userInfo = roleRepo.GetUserInfo(username).FirstOrDefault();

            ViewBag.Roles = roles;
            ViewBag.FullName = userInfo?.FullName ?? username;
            ViewBag.Email = userInfo?.Email ?? "";

            base.OnActionExecuting(filterContext);
        }

    }
}