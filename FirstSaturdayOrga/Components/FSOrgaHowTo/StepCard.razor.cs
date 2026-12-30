using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.FSOrgaHowTo {
    public partial class StepCard {
        [Parameter] public string TitleShort { get; set; } = "";
        [Parameter] public string TitleLong { get; set; } = "";
        [Parameter] public string Icons { get; set; } = "";
        [Parameter] public bool IsRequiredStep { get; set; } = true;

        [Parameter] public RenderFragment? PopupContent { get; set; }

        private List<string> _icons = new List<string>();

        private bool _isOpen;
        private bool _showArrowIcon = false;

        private string IconClass => IsRequiredStep ? "step-icon--required" : "step-icon--optional";

        private void Open() => _isOpen = true;
        private void Close() => _isOpen = false;

        protected override void OnParametersSet() {
            _icons = Icons.Split(',').Select(icon => icon.Trim()).ToList();
            _showArrowIcon = _icons.Count > 1;
        }
    }
}
