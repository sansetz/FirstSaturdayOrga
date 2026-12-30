using FirstSaturdayOrga.Contracts;
using FirstSaturdayOrga.Services.App;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Pages {
    public partial class FsInNlPostCovidNumbers {
        [Inject] private DashboardService DashboardService { get; set; } = default!;

        private IReadOnlyList<FSEventNumbersListItem> _eventNumbers = [];

        protected override async Task OnInitializedAsync() {
            _eventNumbers = await DashboardService.GetAllPostCovidEventNumbersAsync();
        }
    }
}
