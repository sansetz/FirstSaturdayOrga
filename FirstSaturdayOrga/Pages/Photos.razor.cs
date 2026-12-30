using FirstSaturdayOrga.Services.App;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Pages {
    public partial class Photos {
        [Inject] private PhotoService PhotoService { get; set; } = default!;

        private List<string> AllPhotos = [];

        protected override async Task OnInitializedAsync() {
            AllPhotos = await PhotoService.GetAllPhotosAsync();
        }
    }
}
