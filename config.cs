using System.Collections.Generic;
using System.ComponentModel;

namespace CoinGambling
{
    public class Config
    {
        [Description("Whether the plugin is enabled.")]
        public bool IsEnabled { get; set; } = true;

        [Description("Show debug logs in the server console.")]
        public bool Debug { get; set; } = false;

        [Description("Chance (0-100) to remove the coin after flipping it.")]
        public int BreakCoinChance { get; set; } = 35;

        [Description("Weight for rolling a Positive outcome.")]
        public int PositiveWeight { get; set; } = 65;

        [Description("Weight for rolling a Negative outcome.")]
        public int NegativeWeight { get; set; } = 25;

        [Description("Weight for rolling the Teleport to SCP outcome.")]
        public int ScpTeleportWeight { get; set; } = 10;

        [Description("Broadcast duration in seconds for coin results.")]
        public ushort BroadcastDuration { get; set; } = 4;

        [Description("List of enabled positive outcome IDs (1 to 20).")]
        public List<int> EnabledPositiveIds { get; set; } = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20
        };

        [Description("List of enabled negative outcome IDs (1 to 5).")]
        public List<int> EnabledNegativeIds { get; set; } = new List<int>
        {
            1, 2, 3, 4, 5
        };
    }
}
