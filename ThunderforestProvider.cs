using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.Projections;

namespace GMapThunderforestWinForms
{
    public class ThunderforestProvider : GMapProvider
    {
        public static readonly ThunderforestProvider Instance;

        private readonly string apiKey = "YOUR_THUNDERFOREST_API_KEY"; // Replace this!

        private readonly int maxZoom = 22;
        private readonly int minZoom = 0;

        static ThunderforestProvider()
        {
            Instance = new ThunderforestProvider();
        }

        public override Guid Id { get; } = new Guid("a1b2c3d4-e5f6-7890-1234-56789abcdef0");

        public override string Name => "Thunderforest";

        public override PureProjection Projection => MercatorProjection.Instance;

        public override GMapProvider[] Overlays => new GMapProvider[] { this };

        // Instead of overriding, provide properties without override keyword
        public int MaxZoom => maxZoom;
        public int MinZoom => minZoom;

        public override PureImage GetTileImage(GPoint pos, int zoom)
        {
            // Restrict zoom level to supported range
            if (zoom < minZoom || zoom > maxZoom)
            {
                return null;
            }

            try
            {
                string style = "outdoors"; // Change this if you want other Thunderforest styles
                string url = $"https://tile.thunderforest.com/{style}/{zoom}/{pos.X}/{pos.Y}.png?apikey={apiKey}";
                return GetTileImageUsingHttp(url);
            }
            catch
            {
                return null;
            }
        }
    }
}
