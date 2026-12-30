using FirstSaturdayOrga.Contracts;
using Microsoft.AspNetCore.Components;

namespace FirstSaturdayOrga.Components.Dashboards {
    public partial class EventNumbersDashboardTable {
        [Parameter, EditorRequired] public IReadOnlyList<FSEventNumbersListItem> FSEvents { get; set; } = [];
        [Parameter] public HeaderColor HeaderColor { get; set; } = HeaderColor.LightGray;

        private int? _agentsEnl;
        private int? _agentsRes;
        private int? _agentsTotal;
        private string _agentsWinner = "";
        private (string Winner, string Display) _agentsWins;

        private long? _apEnl;
        private long? _apRes;
        private long? _apTotal;
        private string _apWinner = "";
        private (string Winner, string Display) _apWins;

        protected override void OnParametersSet() {
            _agentsEnl = FSEvents.Sum(e => e.AgentsEnl);
            _agentsRes = FSEvents.Sum(e => e.AgentsRes);
            _agentsTotal = FSEvents.Sum(e => e.AgentsTotal);
            _agentsWinner = GetWinner(_agentsEnl, _agentsRes);
            _agentsWins = GetWins(FSEvents.Select(e => e.MostAgents));

            _apEnl = FSEvents.Sum(e => e.ApEnl);
            _apRes = FSEvents.Sum(e => e.ApRes);
            _apTotal = FSEvents.Sum(e => e.ApTotal);
            _apWinner = GetWinner(_apEnl, _apRes);
            _apWins = GetWins(FSEvents.Select(e => e.MostAp));
        }

        private static string GetWinClass(
            string? winner,
            string? faction = null
        ) {
            if (faction != null && faction != winner) {
                return "";
            }

            return winner switch {
                "ENL" => "cell--enl-win",
                "RES" => "cell--res-win",
                _ => ""
            };
        }

        private static string GetWinner(
            long? enl,
            long? res
        ) {
            return enl > res ? "ENL" : res > enl ? "RES" : "Gelijk";
        }

        private static (string Winner, string Display) GetWins(
            IEnumerable<string?> winners
        ) {
            var enl = 0;
            var res = 0;
            foreach (var faction in winners) {
                if (faction == "ENL") {
                    enl++;
                } else if (faction == "RES") {
                    res++;
                }
            }

            var winner = GetWinner(enl, res);
            var display = winner switch {
                "ENL" => $"ENL {enl}x - RES {res}x",
                "RES" => $"RES {res}x - ENL {enl}x",
                _ => "Gelijk"
            };

            return (winner, display);
        }
    }
}
