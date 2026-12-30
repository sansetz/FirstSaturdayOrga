using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.FSPhotos {
    public partial class FSPhoto {
        [Parameter] public string PhotoName { get; set; } = "";

        private string FSName {
            get {
                if (string.IsNullOrWhiteSpace(PhotoName))
                    return "";

                var firstDash = PhotoName.IndexOf('-');
                if (firstDash < 0 || firstDash >= PhotoName.Length - 1)
                    return "";

                var secondDash = PhotoName.LastIndexOf('-');
                if (secondDash <= firstDash || secondDash >= PhotoName.Length - 1)
                    return "";

                var year = PhotoName.Substring(0, firstDash);

                var monthText = PhotoName.Substring(firstDash + 1, secondDash - firstDash - 1);

                if (!int.TryParse(monthText, out var monthNr))
                    return "";

                var culture = new CultureInfo("nl-NL");
                var monthName = culture.DateTimeFormat.GetMonthName(monthNr);
                monthName = culture.TextInfo.ToTitleCase(monthName);

                var cityWithExt = PhotoName[(secondDash + 1)..];
                var dot = cityWithExt.LastIndexOf('.');
                var city = dot > 0 ? cityWithExt[..dot] : cityWithExt;

                return $"{monthName} {year} {city}";
            }
        }
    }
}
