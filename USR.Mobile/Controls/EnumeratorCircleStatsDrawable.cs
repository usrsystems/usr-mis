using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Controls
{
    public class EnumeratorCircleStatsDrawable : IDrawable
    {
        public int TotalHouseholds { get; set; }
        public double AvgHouseholdSize { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(dirtyRect);

            float radius = 50;
            float spacing = 40;
            float startX = (dirtyRect.Width - (2 * radius * 2 + spacing)) / 2;
            float y = 100;

            DrawCircle(canvas, startX + radius, y, radius, TotalHouseholds.ToString(), "Households");
            DrawCircle(canvas, startX + radius * 3 + spacing, y, radius, $"{AvgHouseholdSize:F1}", "Avg Size");
        }

        void DrawCircle(ICanvas canvas, float x, float y, float r, string value, string label)
        {
            canvas.FillColor = Colors.SteelBlue;
            canvas.FillCircle(x, y, r);
            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;
            canvas.DrawString(value, x - r, y - 20, r * 2, 40, HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 12;
            canvas.DrawString(label, x - r, y + r + 5, r * 2, 20, HorizontalAlignment.Center, VerticalAlignment.Top);
        }
    }
}
