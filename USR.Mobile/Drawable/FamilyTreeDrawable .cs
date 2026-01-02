using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.Drawable
{
    public class FamilyTreeLineDrawable : IDrawable
    {
        private readonly List<FamilyMember> _members;

        public FamilyTreeLineDrawable(List<FamilyMember> members)
        {
            _members = members;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.StrokeColor = Colors.Gray;
            canvas.StrokeSize = 2;

            foreach (var parent in _members)
            {
                foreach (var child in parent.Children)
                {
                    float startX = (float)(parent.X + 50);
                    float startY = (float)(parent.Y + 50);
                    float endX = (float)(child.X + 50);
                    float endY = (float)(child.Y);

                    canvas.DrawLine(startX, startY, endX, endY);
                }
            }
        }
    }
}