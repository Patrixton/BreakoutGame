using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace BreakoutGame
{
    class PowerUp
    {
        public Ellipse Shape { get; set; } = new();
        public double X { get; set; }
        public double Y { get; set; }
    }
}
