using FirstSaturdayOrga.Contracts;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Dashboards {
    public partial class TableCard {
        [Parameter, EditorRequired] public string Title { get; set; } = "";
        [Parameter] public HeaderColor HeaderColor { get; set; } = HeaderColor.Red;
        [Parameter] public string? TableClass { get; set; }
        [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; } = default!;
    }
}
