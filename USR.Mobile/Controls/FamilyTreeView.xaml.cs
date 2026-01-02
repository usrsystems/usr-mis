using Acr.UserDialogs;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Mopups.Services;
using Org.W3c.Dom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using Xamarin.Google.Crypto.Tink;
using static Android.Provider.DocumentsContract;

namespace USR.Mobile.Controls
{

    public partial class FamilyTreeView : ContentView
    {

        public static readonly BindableProperty CanvasWidthProperty =
      BindableProperty.Create(nameof(CanvasWidth), typeof(double), typeof(FamilyTreeView), 2000.0);

        public static readonly BindableProperty CanvasHeightProperty =
            BindableProperty.Create(nameof(CanvasHeight), typeof(double), typeof(FamilyTreeView), 2000.0);

        public double CanvasWidth
        {
            get => (double)GetValue(CanvasWidthProperty);
            set => SetValue(CanvasWidthProperty, value);
        }

        public double CanvasHeight
        {
            get => (double)GetValue(CanvasHeightProperty);
            set => SetValue(CanvasHeightProperty, value);
        }




        public static readonly BindableProperty FamilyDataProperty =
            BindableProperty.Create(
                nameof(FamilyData),
                typeof(List<FamilyTreeNode>),
                typeof(FamilyTreeView),
                new List<FamilyTreeNode>(),
                propertyChanged: OnFamilyDataChanged
            );



        public static readonly BindableProperty ScrollViewProperty =
      BindableProperty.Create(
        nameof(ScrollView),
        typeof(ScrollView),
        typeof(FamilyTreeView),
        default(ScrollView)
      );

        public ScrollView ScrollView
        {
            get => (ScrollView)GetValue(ScrollViewProperty);
            set => SetValue(ScrollViewProperty, value);
        }
        public ScrollView TreeScrollView { get; set; }

        public static readonly BindableProperty AllMembersProperty =
        BindableProperty.Create(
        nameof(AllMembers),
        typeof(ObservableCollection<FamilyTreeNode>),
        typeof(FamilyTreeView),
        default(ObservableCollection<FamilyTreeNode>)
        );


        private float _scale = 1f;
        private float _translateX = 0f;
        private float _translateY = 0f;
        private PointF _lastPanPosition = PointF.Zero;
        private FamilyTreeNode _draggedNode;
        private bool _isOpeningPopup = false;
        private bool _isHoldingNode;
        private CancellationTokenSource _holdCts;

        public ObservableCollection<FamilyTreeNode> AllMembers
        {
            get => (ObservableCollection<FamilyTreeNode>)GetValue(AllMembersProperty);
            set => SetValue(AllMembersProperty, value);
        }

        public List<FamilyTreeNode> FamilyData
        {
            get => (List<FamilyTreeNode>)GetValue(FamilyDataProperty);
            set => SetValue(FamilyDataProperty, value);
        }

        public FamilyTreeDrawable Drawable { get; private set; }

        private PointF? _dragStart;

        public event EventHandler<(FamilyTreeNode Target, FamilyTreeNode Dragged)> MemberDropped;


        private readonly FamilyTreeDrawable treeDrawable = new();

        public FamilyTreeView()
        {
            InitializeComponent();

            Drawable = new FamilyTreeDrawable();

            TreeCanvas.Drawable = Drawable;

            TreeCanvas.StartInteraction += OnTouchStart;

            TreeCanvas.DragInteraction += OnTouchMove;

            TreeCanvas.EndInteraction += OnTouchEnd;

            var dropGesture = new DropGestureRecognizer { AllowDrop = true };

            dropGesture.Drop += OnDrop;

            GestureRecognizers.Add(dropGesture);

            treeDrawable.SetData(FamilyData);

            //FamilyTreeEvents.OnRefreshRequested += (householdId) =>
            //{
            //    var updatedTree = FamilyTreeHelper.RebuildFamilyTree(householdId);
            //    Drawable.SetData(updatedTree);

            //    MainThread.BeginInvokeOnMainThread(() =>
            //    {
            //        Redraw();
            //    });
            //};

            FamilyTreeEvents.OnRefreshRequested += (householdId) =>
            {
                var updatedTree = FamilyTreeHelper.RebuildFamilyTree(householdId);
                Drawable.SetData(updatedTree);
                TreeCanvas.Invalidate();
                Redraw();
            };
        }

        public void UpdateCanvasSize(double width, double height)
        {
            CanvasWidth = width;
            CanvasHeight = height;
        }

        public void ResizeCanvasToFitNodes()
        {
            if (FamilyData == null || FamilyData.Count == 0)
                return;

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var root in FamilyData)
            {
                GetBoundsRecursive(root, ref minX, ref minY, ref maxX, ref maxY);
            }

            // Add margin so nodes don't touch edges
            double newWidth = Math.Max(1500, maxX - minX + 300);
            double newHeight = Math.Max(1500, maxY - minY + 300);

            CanvasWidth = newWidth;
            CanvasHeight = newHeight;
        }

        private void GetBoundsRecursive(FamilyTreeNode node, ref float minX, ref float minY, ref float maxX, ref float maxY)
        {
            if (node == null) return;

            float left = (float)node.X - (float)node.Width / 2;
            float top = (float)node.Y - (float)node.Height / 2;
            float right = (float)node.X + (float)node.Width / 2;
            float bottom = (float)node.Y + (float)node.Height / 2;

            minX = Math.Min(minX, left);
            minY = Math.Min(minY, top);
            maxX = Math.Max(maxX, right);
            maxY = Math.Max(maxY, bottom);

            if (node != null && node.Children.Count > 0)
            {
                foreach (var child in node.Children)
                    GetBoundsRecursive(child, ref minX, ref minY, ref maxX, ref maxY);
            }

            if (node != null && node.Spouses.Count > 0)
            {
                foreach (var spouse in node.Spouses)
                    GetBoundsRecursive(spouse, ref minX, ref minY, ref maxX, ref maxY);
            }
        }
        public async void CenterTreeInScrollView(ScrollView scrollView)
        {
            if (FamilyData == null || FamilyData.Count == 0 || scrollView == null)
                return;

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var root in FamilyData)
                GetBoundsRecursive(root, ref minX, ref minY, ref maxX, ref maxY);

            double treeWidth = maxX - minX;
            double treeHeight = maxY - minY;

            // Center point of the family tree
            double treeCenterX = minX + treeWidth / 2;
            double treeCenterY = minY + treeHeight / 2;

            // Center point of the visible ScrollView viewport
            double viewportCenterX = scrollView.Width / 2;
            double viewportCenterY = scrollView.Height / 2;

            // Calculate scroll offsets
            double scrollX = Math.Max(0, treeCenterX - viewportCenterX);
            double scrollY = Math.Max(0, treeCenterY - viewportCenterY);

            await scrollView.ScrollToAsync(scrollX, scrollY, true);
        }



        private void OnPointerReleased(object sender, PointerEventArgs e)
        {
            if (_isHoldingNode && _draggedNode != null)
            {
                // Commit the new position
                HandleDropAsync(new PointF((float)_draggedNode.X, (float)_draggedNode.Y), _draggedNode);
            }

            _isHoldingNode = false;
            _draggedNode = null;
            SetScrollEnabled(true);
        }




        private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        {
            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    _lastPanPosition = new PointF((float)e.TotalX, (float)e.TotalY);
                    break;

                case GestureStatus.Running:
                    var deltaX = (float)e.TotalX - _lastPanPosition.X;
                    var deltaY = (float)e.TotalY - _lastPanPosition.Y;

                    _translateX += deltaX;
                    _translateY += deltaY;

                    _lastPanPosition = new PointF((float)e.TotalX, (float)e.TotalY);
                    TreeCanvas.Invalidate();
                    break;

                case GestureStatus.Completed:
                case GestureStatus.Canceled:
                    _lastPanPosition = PointF.Zero;
                    break;
            }
        }

        public void CenterTree()
        {
            if (FamilyData == null || FamilyData.Count == 0)
                return;

            // Get overall bounds of all nodes
            var bounds = GetTreeBounds(FamilyData);

            // Compute offsets to center inside the canvas
            double offsetX = (CanvasWidth - bounds.Width) / 2 - bounds.X;
            double offsetY = (CanvasHeight - bounds.Height) / 2 - bounds.Y;

            // Shift all nodes safely
            var visited = new HashSet<FamilyTreeNode>();
            foreach (var root in FamilyData)
                ShiftNodeRecursive(root, offsetX, offsetY, visited);
        }

        private void ShiftNodeRecursive(FamilyTreeNode node, double offsetX, double offsetY, HashSet<FamilyTreeNode> visited)
        {
            if (node == null || visited.Contains(node))
                return;

            visited.Add(node);

            node.X += offsetX;
            node.Y += offsetY;

            foreach (var child in node.Children)
                ShiftNodeRecursive(child, offsetX, offsetY, visited);

            foreach (var spouse in node.Spouses)
                ShiftNodeRecursive(spouse, offsetX, offsetY, visited);
        }

        private void SetScrollEnabled(bool enabled)
        {
            if (TreeScrollView != null)
            {
                TreeScrollView.IsEnabled = enabled;
                TreeScrollView.InputTransparent = !enabled;
            }
        }


        private PointF ScreenToCanvas(PointF screenPoint)
        {
            return new PointF(
                (float)((screenPoint.X - _translateX) / _scale),
                (float)((screenPoint.Y - _translateY) / _scale)
            );
        }


        private static void OnFamilyDataChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is FamilyTreeView view && newValue is List<FamilyTreeNode> nodes)
            {
                view.Drawable.SetData(nodes);
                view.ArrangeTree(nodes.FirstOrDefault(), 100, 50);
                view.TreeCanvas.Invalidate();
            }
        }

        private void OnTouchStart(object sender, TouchEventArgs e)
        {
            _dragStart = e.Touches.First();
            _draggedNode = Drawable.HitTest(_dragStart.Value);
        }

        private void OnTouchMove(object sender, TouchEventArgs e)
        {
            if (_draggedNode != null && _dragStart.HasValue)
            {
                var current = e.Touches.First();
                var dx = current.X - _dragStart.Value.X;
                var dy = current.Y - _dragStart.Value.Y;

                _draggedNode.X += dx;
                _draggedNode.Y += dy;

                _dragStart = current;
                TreeCanvas.Invalidate();
            }
        }

        private void OnTouchEnd(object sender, TouchEventArgs e)
        {
            _dragStart = null;
            _draggedNode = null;
        }
        public void Redraw()
        {
            treeDrawable.SetData(FamilyData); // update the drawable's node list
            TreeCanvas.Invalidate(); // force redraw
        }

        //public void Redraw()
        //{
        //    treeDrawable.SetData(FamilyData);
        //    var bounds = GetTreeBounds(FamilyData);
        //    UpdateCanvasSize(
        //        Math.Max(bounds.Width + 300, 1500),
        //        Math.Max(bounds.Height + 300, 1500));
        //    TreeCanvas.Invalidate();
        //}


        public FamilyTreeNode HitTest(PointF point)
        {
            const float radius = 100;

            foreach (var node in Drawable.Nodes)
            {
                var hit = HitTestNodeRecursive(node, point, radius);
                if (hit != null)
                    return hit;
            }

            Debug.WriteLine("❌ No node hit.");
            return null;
        }
        private IEnumerable<FamilyTreeNode> GetAllNodes(FamilyTreeNode root)
        {
            yield return root;
            foreach (var child in root.Children)
            {
                foreach (var node in GetAllNodes(child))
                    yield return node;
            }
            if (root.Spouse != null)
                yield return root.Spouse;
        }


        private void RemoveFromAnyTree(FamilyTreeNode node)
        {
            foreach (var root in FamilyData)
            {
                RemoveFromParent(root, node);
            }
        }

        private FamilyTreeNode HitTestNodeRecursive(FamilyTreeNode node, PointF point, float radius, HashSet<FamilyTreeNode> visited = null)
        {
            visited ??= new HashSet<FamilyTreeNode>();
            if (node == null || visited.Contains(node))
                return null;

            visited.Add(node);

            bool IsWithinRadius(FamilyTreeNode testNode)
            {
                var dx = point.X - (float)testNode.X;
                var dy = point.Y - (float)testNode.Y;
                var dist2 = dx * dx + dy * dy;
                return dist2 <= radius * radius;
            }

            // ✅ Check self
            if (IsWithinRadius(node))
                return node;

            // 💍 Check all spouses
            foreach (var spouse in node.Spouses)
            {
                if (spouse == null || visited.Contains(spouse))
                    continue;

                if (IsWithinRadius(spouse))
                    return spouse;

                var hitSpouse = HitTestNodeRecursive(spouse, point, radius, visited);
                if (hitSpouse != null)
                    return hitSpouse;
            }

            // 👶 Recurse children
            foreach (var child in node.Children)
            {
                var hit = HitTestNodeRecursive(child, point, radius, visited);
                if (hit != null)
                    return hit;
            }

            // 👨‍👩‍👧 Siblings + spouses
            if (node.Parent != null)
            {
                foreach (var sibling in node.Parent.Children)
                {
                    if (sibling == node || visited.Contains(sibling))
                        continue;

                    if (IsWithinRadius(sibling))
                        return sibling;

                    var hitSibling = HitTestNodeRecursive(sibling, point, radius, visited);
                    if (hitSibling != null)
                        return hitSibling;

                    foreach (var sp in sibling.Spouses)
                    {
                        if (sp == null || visited.Contains(sp))
                            continue;

                        if (IsWithinRadius(sp))
                            return sp;

                        var hitSp = HitTestNodeRecursive(sp, point, radius, visited);
                        if (hitSp != null)
                            return hitSp;
                    }
                }
            }

            // 👴 Check spouse’s parent
            if (node.Spouse?.Parent != null && !visited.Contains(node.Spouse.Parent))
            {
                var parentInLaw = node.Spouse.Parent;

                if (IsWithinRadius(parentInLaw))
                    return parentInLaw;

                var hit = HitTestNodeRecursive(parentInLaw, point, radius, visited);
                if (hit != null)
                    return hit;
            }

            return null;
        }
        private async Task HandleDropAsync(PointF adjustedPoint, FamilyTreeNode draggedMember)
        {
            // Try to hit a node
            var targetNode = HitTest(adjustedPoint);

            var popup = new HouseholdMemberRosterPage
            {
                BindingContext = new HouseholdMemberRosterViewModel()
            };


            var result = await Application.Current.MainPage.ShowPopupAsync(popup);

            if (result is not HouseholdMemberRosterViewModel member)
                return;

            //do validations
            //check for relationships
            if (member.SelectedRelationship == null)
            {
                await Application.Current.MainPage.DisplayAlert("Missing Relationship", AppResources.RosterMemberRelationship + "\n", "OK");
                return;
            }

            var headrelationship = App.Database.SystemCodeDetailGetByCode("Self");
            var householdheadinformation = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", draggedMember.HouseholdId.ToString()).Where(x => x.RelationshipId == headrelationship.Id).FirstOrDefault();

            if (householdheadinformation != null && member.SelectedRelationship.Code == "Self")
            {
                await Application.Current.MainPage.DisplayAlert("Invalid Relationship", "There can only be one Household Head per Household", "OK");
                return;
            }

            // Determine if the relationship is a spouse relationship
            var spouseRelationship = App.Database.SystemCodeDetailGetByCode("Wife or husband");
            var grandfatherRelationship = App.Database.SystemCodeDetailGetByCode("Grandfather or grandmother");
            var fatherRelationship = App.Database.SystemCodeDetailGetByCode("Father or mother");
            var boolNOOption = App.Database.SystemCodeDetailGetByCode("BA", "No");

            // Check if current member's relationship matches any of these
            bool isSpouse = spouseRelationship != null && member.SelectedRelationship.Code == spouseRelationship.Code;
            bool isGrandfather = grandfatherRelationship != null && member.SelectedRelationship.Code == grandfatherRelationship.Code;
            bool isfather = fatherRelationship != null && member.SelectedRelationship.Code == fatherRelationship.Code;
            //bool isSpouseTarget = targetNode.RelationshipId == spouseRelationship.Id;


            var treeEntry = new HouseholdFamilyTree
            {

                Id = 0,
                HouseholdId = draggedMember.HouseholdId,
                RelationshipId = member.SelectedRelationship.Id,
                ParentUniqueId = (isSpouse || isGrandfather || isfather) ? null : targetNode?.Id, // Parent only if NOT spouse, father, or grandfather
                MemberUniqueId = draggedMember.Id,
                SpouseUniqueId = isSpouse ? targetNode?.Id : null, // Assign spouse if applicable
                IsHouseholdHead = member.SelectedRelationship.Code == "Self" ? true : draggedMember.IsHouseholdHead,
                GenderId = draggedMember.GenderId,
                IsComplete = draggedMember.IsComplete,
                Width = draggedMember.Width,
                Height = draggedMember.Height,
                X = adjustedPoint.X,
                Y = adjustedPoint.Y
            };
            await App.Database.CreateAsync(treeEntry);


            //if father or grandfather/update target node with parent unique id
            if (isfather || isGrandfather)
            {
                if (targetNode != null)
                {
                    var targetEntry = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "MemberUniqueId", targetNode.Id).FirstOrDefault();
                    if (targetEntry != null)
                    {
                        targetEntry.ParentUniqueId = draggedMember.Id;
                        await App.Database.UpdateAsync(targetEntry);
                    }
                }
            }

            var memberdetails = new RegistrationMember();
            var allMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", draggedMember.HouseholdId.ToString()).ToList();
            if (draggedMember != null)
            {
                draggedMember.FirstName = member.SelectedMasterFirstNamePopup?.Name;
                draggedMember.MiddleName = member.SelectedMasterMiddleNamePopup?.Name;
                draggedMember.LastName = member.SelectedMasterLastNamePopup?.Name;
                draggedMember.FourthName = member.SelectedMasterFourthNamePopup?.Name;
                draggedMember.RelationshipId = member.SelectedRelationship.Id;
                draggedMember.RelationshipName = member.SelectedRelationship.Code;

                // Create new RegistrationMember
                if (member.SelectedRelationship != null && member.SelectedRelationship.Code != "Guardian")
                {
                    var newMember = new RegistrationMember
                    {
                        MemberUniqueId = draggedMember.Id,
                        HouseholdId = draggedMember.HouseholdId,
                        FirstName = draggedMember.FirstName,
                        MiddleName = draggedMember.MiddleName,
                        LastName = draggedMember.LastName,
                        OtherNames = draggedMember.FourthName,
                        SexId = draggedMember.GenderId,
                        ParentNodeUniqueId = targetNode?.Id, // null if no target node
                        RelationshipId = member.SelectedRelationship.Id,
                        Id = 0
                    };
                    await App.Database.CreateAsync(newMember);
                }
                else if (member.SelectedRelationship != null && member.SelectedRelationship.Code == "Guardian")
                {
                    var household = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", draggedMember.HouseholdId.ToString());
                    household.FirstName = draggedMember.FirstName;
                    household.MiddleName = draggedMember.MiddleName;
                    household.LastName = draggedMember.LastName;
                    household.OtherNames = draggedMember.FourthName;
                    household.ApplicantRelationshipId = member.SelectedRelationship.Id;
                    household.IsApplicantHHMemberId = boolNOOption.Id;
                    household.IsApplicantHeadId = boolNOOption.Id;
                    await App.Database.UpdateAsync(household);
                }
            }


            if (targetNode != null)
            {
                draggedMember.X = adjustedPoint.X;
                draggedMember.Y = adjustedPoint.Y;

                draggedMember.Parent = targetNode;
                if (!targetNode.Children.Contains(draggedMember))
                    targetNode.Children.Add(draggedMember);

            }
            else
            {
                // Create a new free node
                if (!IsInAnyTree(draggedMember))
                {
                    draggedMember.Parent = null;
                    draggedMember.Children.Clear();
                    draggedMember.Spouse = null;

                    draggedMember.X = adjustedPoint.X;
                    draggedMember.Y = adjustedPoint.Y;

                    if (FamilyData.Count == 0)
                        draggedMember.IsHouseholdHead = true;

                    FamilyData.Add(draggedMember);
                }

                Redraw();

                return;
            }

            //keep your relationship logic here as in your OnDrop
            await HandleRelationshipAsync(draggedMember, targetNode, adjustedPoint);

            //foreach (var root in FamilyData)
            //  HouseholdFamilyTreePage.ArrangeTree(root, 500, 50);

            double maxX = 0;
            double maxY = 0;
            double currentX = 200;
            double y = 200;

            var visited = new HashSet<string>();
            const double horizontalSpacing = 160;
            foreach (var root in FamilyData)
            {
                double rootWidth = GetSubtreeWidth(root, horizontalSpacing);
                double centerX = currentX + rootWidth / 2;
                HouseholdFamilyTreePage.ArrangeTree(root, centerX, y);
                //double width =ArrangeTree(root, rootWidth / 2 + 200, 200);

                // Update max coordinates
                GetMaxCoordinates(root, ref maxX, ref maxY, visited);

                // Move X for the next root so they don’t overlap
                currentX += rootWidth + 300;
            }

            CanvasWidth = maxX + 400;
            CanvasHeight = maxY + 400;

            Redraw();

            if (AllMembers != null && AllMembers.Contains(draggedMember))
                AllMembers.Remove(draggedMember);

            MemberDropped?.Invoke(this, (targetNode, draggedMember));
        }
        private static double GetSubtreeWidth(FamilyTreeNode node, double spacing)
        {
            if (node.Children == null || node.Children.Count == 0)
                return node.Width;

            double totalWidth = 0;
            foreach (var child in node.Children)
            {
                totalWidth += GetSubtreeWidth(child, spacing);
            }

            totalWidth += spacing * (node.Children.Count - 1);

            return Math.Max(node.Width, totalWidth);
        }
        private void GetMaxCoordinates(FamilyTreeNode node, ref double maxX, ref double maxY, HashSet<string> visited)
        {
            if (node == null || visited.Contains(node.Id))
                return;

            visited.Add(node.Id);

            if (node.X > maxX) maxX = node.X;
            if (node.Y > maxY) maxY = node.Y;

            foreach (var child in node.Children)
                GetMaxCoordinates(child, ref maxX, ref maxY, visited);

            foreach (var spouse in node.Spouses)
                GetMaxCoordinates(spouse, ref maxX, ref maxY, visited);

        }

        private async Task HandleRelationshipAsync(FamilyTreeNode draggedMember, FamilyTreeNode targetNode, PointF adjustedPoint)
        {
            //Avoid dropping onto self
            if (targetNode == draggedMember)
                return;

            //Prevent circular relationships
            if (IsDescendant(draggedMember, targetNode))
            {
                await Application.Current.MainPage.DisplayAlert("Invalid", "This would create a circular relationship.", "OK");
                return;
            }


            RemoveFromAnyTree(draggedMember);

            switch (draggedMember.RelationshipName)
            {
                case "Son or daughter":
                case "Grandson or granddaughter":
                case "Niece or nephew":
                case "StepSonDaughter":
                case "Son or daughter in law":
                case "Father or mother in law":
                    if (!targetNode.Children.Contains(draggedMember))
                    {
                        targetNode.Children.Add(draggedMember);
                        draggedMember.Parent = targetNode;
                    }
                    break;
                case "Father or mother":
                case "Grandfather or grandmother":
                case "StepMotherFather":
                    if (!draggedMember.Children.Contains(targetNode))
                    {
                        draggedMember.Children.Add(targetNode);
                        targetNode.Parent = draggedMember;
                        if (FamilyData.Contains(targetNode))
                        {
                            FamilyData.Remove(targetNode);
                            FamilyData.Add(draggedMember);
                        }
                    }
                    break;

                case "Wife or husband":
                    if (!targetNode.Spouses.Contains(draggedMember))
                        targetNode.Spouses.Add(draggedMember);
                    if (!draggedMember.Spouses.Contains(targetNode))
                        draggedMember.Spouses.Add(targetNode);

                    draggedMember.X = targetNode.X + 150 * targetNode.Spouses.Count;
                    draggedMember.Y = targetNode.Y;
                    break;

                case "Brother or sister":
                case "StepSisterBrother":
                case "Brother or sister in law":
                    {
                        var parent = targetNode.Parent;

                        if (parent != null)
                        {
                            if (!parent.Children.Contains(draggedMember))
                            {
                                parent.Children.Add(draggedMember);
                                draggedMember.Parent = parent;
                            }
                        }
                        else
                        {
                            if (!targetNode.Spouses.Contains(draggedMember))
                                targetNode.Spouses.Add(draggedMember);
                            if (!draggedMember.Spouses.Contains(targetNode))
                                draggedMember.Spouses.Add(targetNode);

                            draggedMember.X = targetNode.X + 150 * targetNode.Spouses.Count;
                            draggedMember.Y = targetNode.Y;
                        }
                    }
                    break;

                case "Servant":
                case "Guardian":
                case "Other":
                    if (!IsInAnyTree(draggedMember))
                    {
                        draggedMember.Parent = null;
                        draggedMember.Children.Clear();
                        draggedMember.Spouse = null;
                        FamilyData.Add(draggedMember);

                        draggedMember.X = adjustedPoint.X;
                        draggedMember.Y = adjustedPoint.Y;
                    }
                    break;
            }
        }

        private async void OnDrop(object sender, DropEventArgs e)
        {
            if (!e.Data.Properties.TryGetValue("DraggedMember", out var data) || data is not FamilyTreeNode draggedMember)
                return;

            var dropPosition = e.GetPosition(TreeCanvas);
            if (dropPosition is null) return;

            var adjustedPoint = new PointF(
                (float)((dropPosition.Value.X - _translateX) / _scale),
                (float)((dropPosition.Value.Y - _translateY) / _scale)
            );

            await HandleDropAsync(adjustedPoint, draggedMember);
        }

        private RectF GetTreeBounds(IEnumerable<FamilyTreeNode> roots)
        {
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            var visited = new HashSet<FamilyTreeNode>();

            void Traverse(FamilyTreeNode node)
            {
                if (node == null || visited.Contains(node))
                    return;

                visited.Add(node);

                minX = Math.Min(minX, (float)node.X - 50);
                minY = Math.Min(minY, (float)node.Y - 50);
                maxX = Math.Max(maxX, (float)node.X + 50);
                maxY = Math.Max(maxY, (float)node.Y + 50);

                foreach (var child in node.Children)
                    Traverse(child);

                foreach (var spouse in node.Spouses)
                    Traverse(spouse);
            }

            foreach (var root in roots)
                Traverse(root);

            if (minX == float.MaxValue || minY == float.MaxValue)
                return new RectF(0, 0, 0, 0); // no nodes case

            return new RectF(minX, minY, maxX - minX, maxY - minY);
        }


        private bool IsDescendant(FamilyTreeNode parent, FamilyTreeNode target)
        {
            if (parent.Children.Contains(target))
                return true;

            foreach (var child in parent.Children)
                if (IsDescendant(child, target))
                    return true;

            return false;
        }
        private async void OnTapped(object sender, TappedEventArgs e)
        {
            if (_isOpeningPopup) return;
            _isOpeningPopup = true;

            UserDialogs.Instance.ShowLoading("Please wait, loading member registration form...", MaskType.Gradient);


            var tapPosition = e.GetPosition(TreeCanvas);
            if (tapPosition is null) return;

            var adjustedPoint = new PointF(
                (float)((tapPosition.Value.X - _translateX) / _scale),
                (float)((tapPosition.Value.Y - _translateY) / _scale));

            var hitNode = HitTest(adjustedPoint);

            if (hitNode != null)
            {
                var loggedInUser = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", Settings.Current.EnumeratorId.ToString());
                if (loggedInUser.RoleName == "Enumerator")
                {
                    string action = await Application.Current.MainPage.DisplayActionSheet($"Member Name: {hitNode.Name}", "Cancel", null, "Add/Edit Details", "Remove Member");
                    if (action == "Add/Edit Details")
                    {
                        if (!MopupService.Instance.PopupStack.OfType<HouseholdMembersRegistrationPage>().Any())
                        {
                            UserDialogs.Instance.ShowLoading("Please wait, loading member registration form...", MaskType.Gradient);

                            var popup = new HouseholdMembersRegistrationPage(hitNode.HouseholdId, hitNode.Id);
                            // Hook into popup Closed event to reset flag
                            popup.Disappearing += (s, args) =>
                            {
                                _isOpeningPopup = false;
                            };

                            await MopupService.Instance.PushAsync(popup);
                        }

                        _isOpeningPopup = false;
                        UserDialogs.Instance.HideLoading();
                    }
                    else if (action == "Remove Member")
                    {
                        UserDialogs.Instance.ShowLoading("Removing member...");
                        _isOpeningPopup = false;
                        UserDialogs.Instance.HideLoading();
                        await RemoveNodeAndRedrawAsync(hitNode);

                        await Shell.Current.GoToAsync($"../{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={hitNode.HouseholdId}");
                        UserDialogs.Instance.HideLoading();
                    }

                    _isOpeningPopup = false;
                }
                else
                {
                    _isOpeningPopup = false;
                    await Shell.Current.GoToAsync($"{nameof(SupervisorHouseholdMembersRegistrationPage)}?{nameof(SupervisorHouseholdMembersRegistrationPage.RegistrationId)}={hitNode.HouseholdId}&{nameof(SupervisorHouseholdMembersRegistrationPage.MemberId)}={hitNode.Id}");
                }
            }
            else
            {
                _isOpeningPopup = false;
                UserDialogs.Instance.HideLoading();
            }

            _isOpeningPopup = false;
            UserDialogs.Instance.HideLoading();
        }

        private async Task RemoveNodeAndRedrawAsync(FamilyTreeNode nodeToRemove)
        {
            if (nodeToRemove == null)
                return;

            // If the node has a parent, detach it completely
            if (nodeToRemove.Parent != null)
            {
                nodeToRemove.Parent.Children.Remove(nodeToRemove);
            }
            else
            {
                FamilyData.Remove(nodeToRemove);
            }



            await DeleteNodeAndChildrenFromDatabase(nodeToRemove);

            // Cut off entire subtree
            nodeToRemove.Children.Clear();

            nodeToRemove.Parent = null;

            // Re-arrange all remaining roots
            //foreach (var root in FamilyData) // assuming FamilyData is the roots collection
            //{
            //    HouseholdFamilyTreePage.ArrangeTree(root, 500, 50);
            //}

            double maxX = 0;
            double maxY = 0;
            var visited = new HashSet<string>();
            const double horizontalSpacing = 160;
            foreach (var root in FamilyData)
            {
                double rootWidth = GetSubtreeWidth(root, horizontalSpacing);
                double width = HouseholdFamilyTreePage.ArrangeTree(root, rootWidth / 2 + 200, 200);
                GetMaxCoordinates(root, ref maxX, ref maxY, visited);
            }

            CanvasWidth = maxX + 400;
            CanvasHeight = maxY + 400;

            // Now redraw fresh
            Redraw();
        }
        private async Task DeleteNodeAndChildrenFromDatabase(FamilyTreeNode node)
        {
            // Delete children first
            foreach (var child in node.Children.ToList())
            {
                await DeleteNodeAndChildrenFromDatabase(child);
            }

            // Remove from DB
            var availlablenode = await App.Database.GetTableRowAsync<HouseholdFamilyTree>("HouseholdFamilyTree", "MemberUniqueId", node.Id);

            if (availlablenode != null)
                await App.Database.DeleteAsync(availlablenode);

            var member = await App.Database.GetTableRowAsync<RegistrationMember>("RegistrationMember", "MemberUniqueId", node.Id);

            if (member != null)
                await App.Database.DeleteAsync(member);
        }
        private bool IsInAnyTree(FamilyTreeNode node)
        {
            return FamilyData.Any(root => GetAllNodes(root).Contains(node));
        }

        public void RemoveFromParent(FamilyTreeNode parent, FamilyTreeNode childToRemove)
        {
            if (parent == null || childToRemove == null) return;

            if (parent.Children.Remove(childToRemove)) return;

            foreach (var child in parent.Children)
            {
                RemoveFromParent(child, childToRemove);
            }
        }

        public void ArrangeTree(FamilyTreeNode node, double startX, double startY)
        {
            if (node == null) return;

            node.X = startX;
            node.Y = startY;

            const double xSpacing = 120;
            const double ySpacing = 80;

            double childX = startX - ((node.Children.Count - 1) * xSpacing / 2);

            foreach (var child in node.Children)
            {
                ArrangeTree(child, childX, startY + ySpacing);
                childX += xSpacing;
            }
        }
    }
}
