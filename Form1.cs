using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMapThunderforestWinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace onstreetmap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GMapControl gmap = new GMapControl
            {
                Dock = DockStyle.Fill,
                MapProvider = ThunderforestProvider.Instance,
                Position = new PointLatLng(48.8589507, 2.2775175), // Paris
                MinZoom = 1,
                MaxZoom = 20,
                Zoom = 10
            };
            GMaps.Instance.Mode = AccessMode.ServerOnly;
            Controls.Add(gmap);

        }
    }
}
