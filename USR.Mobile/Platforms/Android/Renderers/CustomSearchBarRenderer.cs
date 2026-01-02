using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using Android.Graphics;
using Android.Views;
using System;
namespace USR.Mobile.Platforms.Android.Renderers
{


    public class CustomSearchBarRenderer
    {
        public static void CustomizeSearchBar()
        {
            SearchBarHandler.Mapper.AppendToMapping("CustomSearchBar", (handler, view) =>
            {
                try
                {
                    if (handler.PlatformView is AndroidX.AppCompat.Widget.SearchView nativeSearchView)
                    {
                        // Find the "search_plate" view (SearchBar background)
                        var plateId = nativeSearchView.Context.Resources.GetIdentifier("android:id/search_plate", null, null);
                        var plate = nativeSearchView.FindViewById(plateId);

                        // Set the background color to transparent
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error customizing SearchBar: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine(ex.StackTrace);
                }
            });
        }
    }
}
