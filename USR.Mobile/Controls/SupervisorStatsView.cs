using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Controls
{
    public partial class SupervisorStatsView : GraphicsView, IDrawable
    {
        public string EnumeratorName { get; set; }
        public int TotalHouseholds { get; set; }
        public double AvgHouseholdSize { get; set; }
        public int EnumeratorId { get; set; }


        public SupervisorStatsView()
        {
            Drawable = this;
            HeightRequest = 160;
            WidthRequest = 300;
            Margin = new Thickness(0, 10);
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(dirtyRect);

            // Header
            canvas.FontColor = Colors.Black;
            canvas.FontSize = 16;
            canvas.DrawString($"Enumerator Name: {EnumeratorName}", 10, 10, dirtyRect.Width - 20, 30,
                HorizontalAlignment.Left, VerticalAlignment.Top);

            float topMargin = 50;
            float centerY = topMargin + 50;
            float radius = 40;
            float spacing = 30;

            // Total width for 2 circles + spacing
            float totalWidth = (radius * 2 * 2) + spacing;
            float startX = (dirtyRect.Width - totalWidth) / 2;

            // Total Households Circle
            float circle1X = startX + radius;
            canvas.FillColor = GetColorForTotal(TotalHouseholds);
            canvas.FillCircle(circle1X, centerY, radius);

            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;
            canvas.DrawString($"{TotalHouseholds}", circle1X - radius, centerY - 20, radius * 2, 40,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 11;
            canvas.DrawString("Households", circle1X - 30, centerY + radius + 5, 60, 20,
                HorizontalAlignment.Center, VerticalAlignment.Top);

            // Avg Household Size Circle
            float circle2X = circle1X + (radius * 2) + spacing;
            canvas.FillColor = GetColorForAvg(AvgHouseholdSize);
            canvas.FillCircle(circle2X, centerY, radius);

            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;
            canvas.DrawString($"{AvgHouseholdSize:F1}", circle2X - radius, centerY - 20, radius * 2, 40,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 11;
            canvas.DrawString("Avg Size", circle2X - 30, centerY + radius + 5, 60, 20,
                HorizontalAlignment.Center, VerticalAlignment.Top);
        }

        private Color GetColorForTotal(int total) => total switch
        {
            <= 5 => Colors.Red,
            <= 15 => Colors.Orange,
            _ => Colors.Green
        };

        private Color GetColorForAvg(double avg) => avg switch
        {
            < 3 => Colors.Red,
            <= 5 => Colors.Orange,
            _ => Colors.Green
        };
    }
}