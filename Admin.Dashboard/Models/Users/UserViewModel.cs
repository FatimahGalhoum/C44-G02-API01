using System.ComponentModel.DataAnnotations;

namespace Admin.Dashboard.Models.Users
{
    public class UserViewModel
    {
        public string Id { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; } = default!;
        public IEnumerable<string> Roles { get; set; } = [];
    }
}
