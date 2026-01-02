using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Controls
{
    public class SupervisorSummaryView : GraphicsView, IDrawable
    {
        public int TotalHouseholds { get; set; }

        public int EnumeratorCount { get; set; }
        public double AverageHouseholdSize { get; set; }

        public SupervisorSummaryView()
        {
            Drawable = this;
            HeightRequest = 200;
            WidthRequest = 350;
            Margin = new Thickness(0, 20);
        }
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(dirtyRect);

            // 🧾 Title
            canvas.FontColor = Colors.Black;
            canvas.FontSize = 20;
            canvas.DrawString("Overall Registrations Summary", 0, 10, dirtyRect.Width, 40,
                HorizontalAlignment.Center, VerticalAlignment.Top);

            float topMargin = 60;
            float centerY = topMargin + 60;
            float radius = 60;

            // 🔢 Calculate positions for 2 evenly spaced circles
            float spacing = 40; // space between the two circles
            float totalWidth = (radius * 2 * 2) + spacing;
            float startX = (dirtyRect.Width - totalWidth) / 2;

            // 🔵 Total Households Circle
            float circle1X = startX + radius;
            canvas.FillColor = GetAggregateColorForTotal(TotalHouseholds, EnumeratorCount);
            canvas.FillCircle(circle1X, centerY, radius);
     
            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;

            canvas.DrawString($"{TotalHouseholds}", circle1X - radius, centerY - 20, radius * 2, 40,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 12;
            canvas.DrawString("Households", circle1X - radius, centerY + radius + 5, radius * 2, 20,
                HorizontalAlignment.Center, VerticalAlignment.Top);

            // 🟡 Average Household Size Circle
            float circle2X = circle1X + (radius * 2) + spacing;
            canvas.FillColor = GetAggregateColorForAvg(AverageHouseholdSize);
            canvas.FillCircle(circle2X, centerY, radius);

            canvas.FontColor = Colors.White;
            canvas.FontSize = 20;
            canvas.DrawString($"{AverageHouseholdSize:F1}", circle2X - radius, centerY - 20, radius * 2, 40,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 12;
            canvas.DrawString("Avg Size", circle2X - radius, centerY + radius + 5, radius * 2, 20,
                HorizontalAlignment.Center, VerticalAlignment.Top);
        }

        // Apply this for aggregate total - scaled by # of enumerators
        private Color GetAggregateColorForTotal(int total, int enumeratorCount)
        {
            if (enumeratorCount == 0) return Colors.Gray;

            double percentage = (double)total / (enumeratorCount * 15); // assuming 15 is the green threshold
            return percentage switch
            {
                <= 0.33 => Colors.Red,
                <= 0.66 => Colors.Orange,
                _ => Colors.Green
            };
        }

        // Use this for Avg Household Size - scaled by known performance ranges
        private Color GetAggregateColorForAvg(double avg)
        {
            double percentage = (avg - 1.0) / (6.0 - 1.0); // scale between [1,6] as range
            return percentage switch
            {
                <= 0.33 => Colors.Red,
                <= 0.66 => Colors.Orange,
                _ => Colors.Green
            };
        }

    }
}