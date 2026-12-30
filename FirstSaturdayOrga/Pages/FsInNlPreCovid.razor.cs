using FirstSaturdayOrga.Contracts;
using FirstSaturdayOrga.Services.App;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Pages {
    public partial class FsInNlPreCovid {
        [Inject] private DashboardService DashboardService { get; set; } = default!;

        private List<FSEventListItem> _event2015 = [];
        private List<FSEventListItem> _event2016 = [];
        private List<FSEventListItem> _event2019 = [];
        private List<FSEventListItem> _event2020 = [];

        private List<RenderMapMarker> _markers = [];

        private Dictionary<int, List<FSEventListItem>> _fsEvents = new Dictionary<int, List<FSEventListItem>>();

        protected override async Task OnInitializedAsync() {
            _event2015 = await DashboardService.GetAllEventsForYearAsync(2015);
            _event2016 = await DashboardService.GetAllEventsForYearAsync(2016);
            _event2019 = await DashboardService.GetAllEventsForYearAsync(2019);
            _event2020 = await DashboardService.GetAllEventsForYearAsync(2020);

            _fsEvents.Add(2015, _event2015);
            _fsEvents.Add(2020, _event2020);
            _fsEvents.Add(2016, _event2016);
            _fsEvents.Add(2019, _event2019);

            _markers = await DashboardService.GetAllEventMapMarkersAsync(true);
        }
    }
}
