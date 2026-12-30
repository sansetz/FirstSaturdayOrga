using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Shared {
    public partial class ZoomableImage {
        [Parameter, EditorRequired] public string Src { get; set; } = "";
        [Parameter] public string Alt { get; set; } = "";
        [Parameter] public string? Caption { get; set; }

        // Allow callers to reuse howto-img and its modifiers.
        [Parameter] public string CssClass { get; set; } = "howto-img";

        private bool _isOpen;

        private void Open() => _isOpen = true;
        private void Close() => _isOpen = false;
    }
}
