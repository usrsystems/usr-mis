using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Helpers
{
    public class ToolbarItemHelper
    {
        public static readonly BindableProperty IsVisibleProperty =
            BindableProperty.CreateAttached(
                "IsVisible",
                typeof(bool),
                typeof(ToolbarItemHelper),
                true,
                propertyChanged: OnIsVisibleChanged);

        public static bool GetIsVisible(BindableObject view)
        {
            return (bool)view.GetValue(IsVisibleProperty);
        }

        public static void SetIsVisible(BindableObject view, bool value)
        {
            view.SetValue(IsVisibleProperty, value);
        }

        private static void OnIsVisibleChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ToolbarItem toolbarItem && toolbarItem.Parent is Page page)
            {
                bool isVisible = (bool)newValue;

                if (isVisible)
                {
                    if (!page.ToolbarItems.Contains(toolbarItem))
                        page.ToolbarItems.Add(toolbarItem);
                }
                else
                {
                    if (page.ToolbarItems.Contains(toolbarItem))
                        page.ToolbarItems.Remove(toolbarItem);
                }
            }
        }
    }
}
