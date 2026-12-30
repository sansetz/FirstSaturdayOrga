using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Shared {
    public partial class SectionNavigation {
        [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
        [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; } = default!;
    }
}
