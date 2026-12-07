namespace DigitalMuseum.Web.Models
{
    public class VisitorExhibitViewModel // model for the visitor to view an exhibit and its items
    {
        public ExhibitViewModel Exhibit { get; set; } = new ExhibitViewModel();
        public IReadOnlyList<ExhibitItemViewModel> Items { get; set; } = Array.Empty<ExhibitItemViewModel>();
    }
}
