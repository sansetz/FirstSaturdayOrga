using FirstSaturdayOrga.Contracts;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Dashboards {
    public partial class MapWithMarkers {
        [Parameter, EditorRequired] public string ImageUrl { get; set; } = default!;
        [Parameter] public string Alt { get; set; } = "Map";
        [Parameter, EditorRequired] public IReadOnlyList<RenderMapMarker> Markers { get; set; } = [];
    }
}
