using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.FSOrgaHowTo {
    public partial class FSOrga {
        [Parameter] public RenderFragment? RequiredContent { get; set; }
        [Parameter] public RenderFragment? OptionalContent { get; set; }
    }
}
