using FirstSaturdayOrga.Contracts;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Dashboards {
    public partial class EventLocationsDashboardTable {
        [Parameter] public string Title { get; set; } = "All FS";
        [Parameter] public IReadOnlyList<FSEventListItem> FSEvents { get; set; } = [];
        [Parameter] public HeaderColor HeaderColor { get; set; } = HeaderColor.Red;
        [Parameter] public bool ShowHeaders { get; set; } = false;
    }
}
