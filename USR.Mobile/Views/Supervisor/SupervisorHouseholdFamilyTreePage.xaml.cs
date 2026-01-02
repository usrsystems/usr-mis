using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Diagnostics;
using USR.Mobile.Database;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class SupervisorHouseholdFamilyTreePage : ContentPage
{
    public ObservableCollection<FamilyTreeNode> TreeRoots { get; set; }

    private HouseholdFamilyTreePageViewModel vm;
    public SupervisorHouseholdFamilyTreePage()
    {
        InitializeComponent();


        TreeCanvas.MemberDropped += OnMemberDropped;
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = vm = new HouseholdFamilyTreePageViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)));

            TreeCanvas.FamilyData = vm.FamilyTreeRoots.ToList();


            double maxX = 0;
            double maxY = 0;
            double currentX = 200;
            double y = 200;

            var visited = new HashSet<string>();
            const double horizontalSpacing = 160;
            foreach (var root in TreeCanvas.FamilyData)
            {
                double rootWidth = GetSubtreeWidth(root, horizontalSpacing);
                double centerX = currentX + rootWidth / 2;
                ArrangeTree(root, centerX, y);
                //double width =ArrangeTree(root, rootWidth / 2 + 200, 200);

                // Update max coordinates
                GetMaxCoordinates(root, ref maxX, ref maxY, visited);

                // Move X for the next root so they don’t overlap
                currentX += rootWidth + 300;
            }

            TreeCanvas.CanvasWidth = maxX + 400;
            TreeCanvas.CanvasHeight = maxY + 400;

            //double maxX = 0;
            //double maxY = 0;
            //var visited = new HashSet<string>();
            //const double horizontalSpacing = 160;
            //foreach (var root in TreeCanvas.FamilyData)
            //{
            //    double rootWidth = GetSubtreeWidth(root, horizontalSpacing);
            //    double width = ArrangeTree(root, rootWidth / 2 + 200, 200);
            //    GetMaxCoordinates(root, ref maxX, ref maxY, visited);
            //}
            //TreeCanvas.CanvasWidth = maxX + 400;
            //TreeCanvas.CanvasHeight = maxY + 400;
        }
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

    private void OnMemberDropped(object sender, (FamilyTreeNode Target, FamilyTreeNode Dragged) e)
    {
        var target = e.Target;
        var dragged = e.Dragged;
        Debug.WriteLine($"👪 {dragged.Name} dropped on {target.Name}");
    }

    public static double ArrangeTree(FamilyTreeNode node, double x, double y)
    {
        if (node == null) return 0;

        const double horizontalSpacing = 160;
        const double verticalSpacing = 160;

        double subtreeWidth = GetSubtreeWidth(node, horizontalSpacing);
        double startX = x - subtreeWidth / 2;

        node.X = (float)x;
        node.Y = (float)y;

        // Position spouse(s) alternating left/right
        if (node.Spouses?.Count > 0)
        {
            double spouseSpacing = 160;
            for (int i = 0; i < node.Spouses.Count; i++)
            {
                var spouse = node.Spouses[i];
                bool placeLeft = i % 2 == 0;
                int offsetMultiplier = (i / 2) + 1;

                double offset = offsetMultiplier * spouseSpacing;
                spouse.X = (float)(placeLeft ? x - offset : x + offset);
                spouse.Y = (float)y;
            }
        }

        // Layout children (and their spouses)
        double childX = startX;
        foreach (var child in node.Children)
        {
            double childSubtreeWidth = GetSubtreeWidth(child, horizontalSpacing);
            double childCenterX = childX + childSubtreeWidth / 2;

            // Arrange the child and their subtree
            ArrangeTree(child, childCenterX, y + verticalSpacing);

            // Arrange spouse(s) of child
            if (child.Spouses?.Count > 0)
            {
                double spouseOffset = 160;
                foreach (var spouse in child.Spouses)
                {
                    spouse.X = (float)(childCenterX + spouseOffset);
                    spouse.Y = (float)(y + verticalSpacing);
                    spouseOffset += 160;
                }
            }

            childX += childSubtreeWidth + horizontalSpacing;
        }



        return subtreeWidth;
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

    private void GetBoundsRecursive(
        FamilyTreeNode node,
        ref float minX, ref float minY,
        ref float maxX, ref float maxY,
        HashSet<FamilyTreeNode> visited = null)
    {
        if (node == null) return;
        visited ??= new HashSet<FamilyTreeNode>();
        if (visited.Contains(node)) return;

        visited.Add(node);

        float radius = 40f;
        minX = Math.Min(minX, (float)node.X - radius);
        minY = Math.Min(minY, (float)node.Y - radius);
        maxX = Math.Max(maxX, (float)node.X + radius);
        maxY = Math.Max(maxY, (float)node.Y + radius);

        foreach (var child in node.Children)
            GetBoundsRecursive(child, ref minX, ref minY, ref maxX, ref maxY, visited);

        foreach (var spouse in node.Spouses)
            GetBoundsRecursive(spouse, ref minX, ref minY, ref maxX, ref maxY, visited);
    }


    private void TreeResetRequested(object sender, EventArgs e)
    {
        TreeCanvas.CenterTree();
        TreeCanvas.Redraw();
    }

    private void Traverse(FamilyTreeNode node, List<FamilyTreeNode> all, HashSet<string> visited)
    {
        if (node == null || visited.Contains(node.Id))
            return;

        all.Add(node);
        visited.Add(node.Id);

        // ▶ Traverse Children
        foreach (var child in node.Children)
            Traverse(child, all, visited);

        // ▶ Traverse Spouse
        if (node.Spouse != null)
            Traverse(node.Spouse, all, visited);

        // ▶ Traverse Parent
        if (node.Parent != null)
            Traverse(node.Parent, all, visited);

        // ▶ Traverse Siblings
        if (node.Parent?.Children != null)
        {
            foreach (var sibling in node.Parent.Children)
            {
                if (sibling != node)
                {
                    Traverse(sibling, all, visited);

                    // ▶ Sibling's Spouse
                    if (sibling.Spouse != null)
                        Traverse(sibling.Spouse, all, visited);

                    // ▶ Sibling's Children (Nephews/Nieces)
                    foreach (var child in sibling.Children)
                        Traverse(child, all, visited);
                }
            }
        }

        //  Traverse Spouse’s Family (In-laws)
        if (node.Spouse?.Parent != null)
        {
            Traverse(node.Spouse.Parent, all, visited);

            // Spouse’s Siblings (Brother/Sister-in-law)
            foreach (var inlawSibling in node.Spouse.Parent.Children)
            {
                if (inlawSibling != node.Spouse)
                {
                    Traverse(inlawSibling, all, visited);

                    if (inlawSibling.Spouse != null)
                        Traverse(inlawSibling.Spouse, all, visited);
                }
            }
        }
    }
    void ApplyOffset(FamilyTreeNode node, double offsetX, double offsetY)
    {
        node.X += offsetX;
        node.Y += offsetY;

        foreach (var child in node.Children)
        {
            ApplyOffset(child, offsetX, offsetY);
        }
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdFamilyTreePageViewModel vm)
        {
            vm.OnAppearing();


        }
    }
}