using System.ComponentModel.DataAnnotations;

namespace Admin.Dashboard.Models.Roles
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Name Is Required!")]
        [StringLength(250, ErrorMessage = "Name Can't Be More Than 250 Chars!")]
        public string Name { get; set; } = default!;
    }
}
