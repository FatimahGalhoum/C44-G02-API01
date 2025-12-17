namespace Admin.Dashboard.Models.Roles
{
    public class UpdateRoleViewModel
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public bool IsSelected { get; set; }
    }
}
