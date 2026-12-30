using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace FirstSaturdayOrga.Layout {
    public partial class NavMenu {
        private ElementReference _menuToggle;
        private bool _isOpen;

        private void ToggleMenu() {
            _isOpen = !_isOpen;
        }

        private void CloseMenu() {
            _isOpen = false;
        }

        private async Task HandleKeyDownAsync(
            KeyboardEventArgs args
        ) {
            if (_isOpen && args.Key == "Escape") {
                CloseMenu();
                await _menuToggle.FocusAsync();
            }
        }
    }
}
