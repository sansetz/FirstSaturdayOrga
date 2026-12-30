using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.FSOrgaHowTo {
    public partial class HowToPopup {
        [Parameter] public string? Note { get; set; }
        [Parameter] public RenderFragment? ChildContent { get; set; }
    }
}
