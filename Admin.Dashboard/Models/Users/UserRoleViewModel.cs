using Admin.Dashboard.Models.Roles;
using System.ComponentModel.DataAnnotations;

namespace Admin.Dashboard.Models.Users
{
    public class UserRoleViewModel
    {
        [Display(Name = "User Id")]
        public string UserId { get; set; } = default!;
        public string Username { get; set; } = default!;
        public List<UpdateRoleViewModel> Roles { get; set; } = [];
    }
}
