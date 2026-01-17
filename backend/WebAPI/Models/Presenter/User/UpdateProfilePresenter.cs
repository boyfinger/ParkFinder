namespace Presentation.Models.Presenter.User
{
    public class UpdateProfilePresenter
    {

        public string? FullName { get; set; }

        public string? Email { get; set; } = null!;

        public string? PasswordHash { get; set; } = null!;

        public string? Phone { get; set; }

    }
}
