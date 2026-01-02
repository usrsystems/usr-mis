using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.Helpers
{
    public class FamilyTreeDrawable : IDrawable
    {
        public List<FamilyTreeNode> Nodes { get; private set; } = new();

        public void SetData(List<FamilyTreeNode> nodes)
        {
            Nodes = nodes ?? new List<FamilyTreeNode>();
        }

        public float Scale { get; set; } = 1f;
        public float TranslateX { get; set; } = 0f;
        public float TranslateY { get; set; } = 0f;

        public bool IsDragging { get; set; }
        public FamilyTreeNode DraggedNode { get; set; }
        public PointF GhostNodePos { get; set; }


        private HashSet<FamilyTreeNode> _drawn = new();





        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            _drawn.Clear();
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 4;


            foreach (var node in Nodes)
            {
                DrawNodeAndConnections(canvas, node);
            }
        }

        private void DrawNodeAndConnections(ICanvas canvas, FamilyTreeNode node, bool isRoot = false)
        {
            if (_drawn.Contains(node))
                return;

            _drawn.Add(node);

            float radius = 40f;
            bool isFemale = node.Gender?.Equals("Female", StringComparison.OrdinalIgnoreCase) ?? false;

            // Skip actual drawing if node is being dragged (only ghost shows)
            if (IsDragging && DraggedNode == node)
                return;

            // 🟢 Node color logic
            if (node.IsComplete) // Make node green if Complete = true
            {
                canvas.FillColor = Colors.LightGreen;
                canvas.StrokeColor = Colors.Green;
            }
            else
            {
                canvas.FillColor = isFemale ? Colors.LightPink : Colors.LightBlue;
                canvas.StrokeColor = isFemale ? Colors.Red : Colors.DarkBlue;
            }

            // Draw main circle
            canvas.FillCircle((float)node.X, (float)node.Y, radius);
            canvas.DrawCircle((float)node.X, (float)node.Y, radius);

            // Emoji
            float emojiSize = radius * 1.0f;
            canvas.FontSize = emojiSize;
            canvas.FontColor = Colors.Black;
            canvas.DrawString(
                GetEmojiForGender(node.Gender, node.IsHouseholdHead),
                (float)node.X - radius,
                (float)node.Y - radius * 0.8f,
                radius * 2,
                radius * 1.6f,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);


            // Name under node
            if (!string.IsNullOrWhiteSpace(node.Name))
            {
                string nameWithRelation = node.Name;
                if (!string.IsNullOrWhiteSpace(node.RelationshipName))
                    nameWithRelation += $" ({node.RelationshipName})";
                else if (node.IsHouseholdHead)
                    nameWithRelation += " (Head)";

                DrawAdaptiveText(canvas, nameWithRelation,
                    (float)node.X,
                    (float)node.Y + radius + 6,
                    radius * 4);
            }

            // ❤️ Spouses beside the node
            float spouseSpacing = 160;
            int spouseIndex = 0;
            foreach (var spouse in node.Spouses)
            {
                if (spouse == null || spouse == node || _drawn.Contains(spouse))
                    continue;

                if (spouse.IsHouseholdHead && !isRoot) // prevent overriding root head
                    continue;

                bool placeLeft = spouseIndex % 2 == 0;
                int offsetMultiplier = (spouseIndex / 2) + 1;

                float spouseX = placeLeft
                    ? (float)node.X - offsetMultiplier * spouseSpacing
                    : (float)node.X + offsetMultiplier * spouseSpacing;
                float spouseY = (float)node.Y;

                spouse.X = spouseX;
                spouse.Y = spouseY;

                // Connection line
                canvas.StrokeColor = Colors.DarkRed;
                canvas.DrawLine(
                    placeLeft ? spouseX + radius : spouseX - radius,
                    spouseY,
                    placeLeft ? (float)node.X - radius : (float)node.X + radius,
                    (float)node.Y);

                DrawPersonNode(canvas, spouse, radius, emojiSize);
                DrawNodeAndConnections(canvas, spouse, false);
                spouseIndex++;

                // Now check for spouse’s parents (mother & father)
                //var spouseParents = GetSpouseParents(node);
                //foreach (var parent in spouseParents)
                //{
                //    if (parent == null || _drawn.Contains(parent))
                //        continue;

                //    // Position parents above spouse (stack or spread horizontally)
                //    parent.X = spouse.X + (parent.Gender?.Equals("Male", StringComparison.OrdinalIgnoreCase) == true ? 80 : -80);
                //    parent.Y = spouse.Y - 160;

                //    // Dotted purple line from spouse to parent
                //    canvas.StrokeColor = Colors.Purple;
                //    canvas.StrokeDashPattern = new float[] { 4, 4 };
                //    canvas.DrawLine(
                //        (float)spouse.X,
                //        (float)spouse.Y - radius,
                //        (float)parent.X,
                //        (float)parent.Y + radius);
                //    canvas.StrokeDashPattern = null;

                //    DrawPersonNode(canvas, parent, radius, emojiSize);
                //    _drawn.Add(parent);
                //}

            }


            var children = node.Children.ToList();

            if (children != null && children.Count > 0)
            {
                float topY = (float)node.Y + radius;
                float barY = topY + 60;

                // 👉 First handle spouses & possible sibling shifts
                foreach (var child in children)
                {
                    DrawChildSpouses(canvas, node, child, radius, emojiSize);
                }

                // Recalculate bar after spouse shifts
                float leftX = (float)children.Min(c => c.X);
                float rightX = (float)children.Max(c => c.X);

                if (children.Count > 1)
                {
                    canvas.StrokeColor = Colors.Black;
                    canvas.DrawLine((float)node.X, topY, (float)node.X, barY);
                    canvas.DrawLine(leftX, barY, rightX, barY);
                }

                foreach (var child in children)
                {
                    canvas.StrokeColor = Colors.Black;
                    canvas.DrawLine(
                        (float)child.X,
                        children.Count > 1 ? barY : topY,
                        (float)child.X,
                        (float)child.Y - radius);

                    DrawNodeAndConnections(canvas, child, false);
                }
            }
        }
        public List<FamilyTreeNode> GetSpouseParents(FamilyTreeNode node)
        {
            var parents = new List<FamilyTreeNode>();

            if (node?.Spouses == null) return parents;

            foreach (var spouse in node.Spouses)
            {
                if (spouse?.Parents != null && spouse.Parents.Count > 0)
                {
                    parents.AddRange(spouse.Parents);
                }
            }

            return parents;
        }



        public FamilyTreeNode? GetMotherInLaw(FamilyTreeNode motherinlaw)
        {
            if (motherinlaw == null || motherinlaw.Spouses == null || motherinlaw.Spouses.Count == 0)
                return null;

            foreach (var spouse in motherinlaw.Spouses)
            {
                var motherInLaw = spouse.Parent;
                if (motherInLaw != null &&
                    motherInLaw.Gender?.Equals("Female", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return motherInLaw;
                }
            }

            return null;
        }


        private void DrawChildSpouses(ICanvas canvas, FamilyTreeNode parent, FamilyTreeNode child, float radius, float emojiSize)
        {
            if (child?.Spouses == null || child.Spouses.Count == 0)
                return;

            int spouseIndex = 0;
            float baseSpacing = radius * 3;
            float minSpacing = radius * 2.5f;

            foreach (var spouse in child.Spouses)
            {
                if (spouse == null || spouse == child || _drawn.Contains(spouse))
                    continue;

                bool placeLeft = spouseIndex % 2 == 0;
                int offsetMultiplier = (spouseIndex / 2) + 1;

                float spouseX = placeLeft
                    ? (float)child.X - offsetMultiplier * baseSpacing
                    : (float)child.X + offsetMultiplier * baseSpacing;
                float spouseY = (float)child.Y;

                // 🚫 Collision check with siblings
                foreach (var sibling in parent.Children)
                {
                    if (sibling == child) continue;

                    float dx = Math.Abs(spouseX - (float)sibling.X);
                    float dy = Math.Abs(spouseY - (float)sibling.Y);

                    if (dx < minSpacing && dy < radius * 2)
                    {
                        float shift = minSpacing;
                        if (spouseX < sibling.X)
                            ShiftSiblings(parent, sibling, shift, minSpacing);   // push right chain
                        else
                            ShiftSiblings(parent, sibling, -shift, minSpacing);  // push left chain
                    }
                }

                spouse.X = spouseX;
                spouse.Y = spouseY;

                // Draw connecting line
                canvas.StrokeColor = Colors.Brown;
                canvas.DrawLine(
                    placeLeft ? (float)child.X - radius : (float)child.X + radius,
                    (float)child.Y,
                    placeLeft ? spouseX + radius : spouseX - radius,
                    spouseY);

                DrawPersonNode(canvas, spouse, radius, emojiSize);
                _drawn.Add(spouse);

                spouseIndex++;
            }
        }

        /// <summary>
        /// Recursively shifts a node and all its connected relatives horizontally.
        /// </summary>
        private void ShiftSubtree(FamilyTreeNode node, float deltaX)
        {
            if (node == null) return;

            node.X += deltaX;

            // Shift spouses
            if (node.Spouses != null)
            {
                foreach (var spouse in node.Spouses.Where(s => s != null))
                    ShiftSubtree(spouse, deltaX);
            }

            // Shift children
            if (node.Children != null)
            {
                foreach (var child in node.Children.Where(c => c != null))
                    ShiftSubtree(child, deltaX);
            }
        }

        /// <summary>
        /// Shifts a sibling and cascades the push to other siblings if needed,
        /// spreading nodes evenly to avoid overlap.
        /// </summary>
        private void ShiftSiblings(FamilyTreeNode parent, FamilyTreeNode startSibling, float deltaX, float minSpacing)
        {
            ShiftSubtree(startSibling, deltaX);

            foreach (var sibling in parent.Children)
            {
                if (sibling == startSibling) continue;

                float dx = Math.Abs((float)startSibling.X - (float)sibling.X);
                float dy = Math.Abs((float)startSibling.Y - (float)sibling.Y);

                if (dx < minSpacing && dy < 80) // threshold ~2 node diameters
                {
                    ShiftSiblings(parent, sibling, deltaX, minSpacing);
                }
            }
        }

        /// <summary>
        /// Draws a single person node (circle + emoji + name).
        /// </summary>
        private void DrawPersonNode(ICanvas canvas, FamilyTreeNode person, float radius, float emojiSize)
        {
            bool isFemale = person.Gender?.Equals("Female", StringComparison.OrdinalIgnoreCase) ?? false;
            // Node circle colors
            if (person.IsComplete)
            {
                canvas.FillColor = Colors.LightGreen;
                canvas.StrokeColor = Colors.DarkGreen;
            }
            else
            {
                canvas.FillColor = isFemale ? Colors.LightPink : Colors.LightBlue;
                canvas.StrokeColor = isFemale ? Colors.Red : Colors.DarkBlue;
            }

            // Draw circle
            canvas.FillCircle((float)person.X, (float)person.Y, radius);
            canvas.DrawCircle((float)person.X, (float)person.Y, radius);

            //canvas.StrokeColor = isFemale ? Colors.Red : Colors.DarkBlue;
            //canvas.DrawCircle((float)person.X, (float)person.Y, radius);

            // Emoji
            canvas.FontColor = Colors.Black;
            canvas.FontSize = emojiSize;
            canvas.DrawString(GetEmojiForGender(person.Gender, person.IsHouseholdHead),
                (float)person.X - radius, (float)person.Y - 14,
                radius * 2, 28, HorizontalAlignment.Center, VerticalAlignment.Center);

            // Name
            if (!string.IsNullOrWhiteSpace(person.Name))
            {
                string nameWithRelation = person.Name;
                if (!string.IsNullOrWhiteSpace(person.RelationshipName))
                    nameWithRelation += $" ({person.RelationshipName})";
                else if (person.IsHouseholdHead)
                    nameWithRelation += " (Head)";

                DrawAdaptiveText(canvas, nameWithRelation,
                    (float)person.X,
                    (float)person.Y + radius + 6,
                    radius * 4);
            }
        }

        /// <summary>
        /// Draws text in one line under a node, shrinking font if necessary.
        /// </summary>
        private void DrawAdaptiveText(ICanvas canvas, string text, float centerX, float topY, float maxWidth)
        {
            float fontSize = 8; // Always 8
            canvas.FontSize = fontSize;
            canvas.FontColor = Colors.Black;

            var size = canvas.GetStringSize(text, null, fontSize);

            canvas.DrawString(
                text,
                centerX - size.Width / 2,
                topY,
                size.Width,
                size.Height,
                HorizontalAlignment.Center,
                VerticalAlignment.Top);
        }

        //private void DrawAdaptiveText(ICanvas canvas, string text, float centerX, float topY, float maxWidth)
        //{
        //    float fontSize = 8;
        //    var size = canvas.GetStringSize(text, null, fontSize);

        //    while (size.Width > maxWidth && fontSize > 6)
        //    {
        //        fontSize -= 0.5f;
        //        size = canvas.GetStringSize(text, null, fontSize);
        //    }

        //    canvas.FontSize = fontSize;
        //    canvas.FontColor = Colors.Black;
        //    canvas.DrawString(
        //        text,
        //        centerX - size.Width / 2,
        //        topY,
        //        size.Width,
        //        size.Height,
        //        HorizontalAlignment.Center,
        //        VerticalAlignment.Top);
        //}


        private string GetEmojiForGender(string gender, bool isHouseholdHead = false)
        {
            if (isHouseholdHead)
                return "🤴"; // King emoji for household head

            if (!string.IsNullOrEmpty(gender) && gender == "Female")
            {
                return "👩";
            }
            if (!string.IsNullOrEmpty(gender) && gender == "Male")
            {
                return "👨";
            }
            else
            {
                return "🧍";
            }
        }


        public FamilyTreeNode HitTest(PointF point)
        {
            const float radius = 40;
            foreach (var node in Nodes)
            {
                var dx = point.X - (float)node.X;
                var dy = point.Y - (float)node.Y;
                if (dx * dx + dy * dy <= radius * radius)
                {
                    return node;
                }
            }
            return null;
        }
    }
}

