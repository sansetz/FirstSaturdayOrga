using FirstSaturdayOrga.Contracts;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Dashboards {
    public partial class LocationDashboard {
        [Parameter] public string Title { get; set; } = "First Saturdays in Nederland";
        [Parameter] public IReadOnlyDictionary<int, List<FSEventListItem>> FSEvents { get; set; } = new Dictionary<int, List<FSEventListItem>>();
        [Parameter] public IReadOnlyList<RenderMapMarker> Markers { get; set; } = [];
    }
}
