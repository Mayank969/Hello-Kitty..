using Microsoft.AspNetCore.Mvc.Razor;

namespace Nop.Web.Framework.Custom1.Themes
{
    public partial class AdminViewLocationExpanderCustom : IViewLocationExpander
    {
        /// <summary>
        /// Invoked by a Microsoft.AspNetCore.Mvc.Razor.RazorViewEngine to determine the
        /// values that would be consumed by this instance of Microsoft.AspNetCore.Mvc.Razor.IViewLocationExpander.
        /// The calculated values are used to determine if the view location has changed since the last time it was located.
        /// </summary>
        /// <param name="context">Context</param>
        public virtual void PopulateValues(ViewLocationExpanderContext context)
        {
            //no per-request values needed
        }

        /// <summary>
        /// Invoked by a Microsoft.AspNetCore.Mvc.Razor.RazorViewEngine to determine potential locations for a view.
        /// </summary>
        /// <param name="context">Context</param>
        /// <param name="viewLocations">View locations</param>
        /// <returns>View locations</returns>
        public virtual IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            // Apply only for Admin area
            if (!string.Equals(context.AreaName, "Admin", System.StringComparison.OrdinalIgnoreCase))
                return viewLocations;

            // Your custom override paths (searched first)
            var customLocations = new[]
            {
                "/Areas/Admin/Views.Custom/{1}/{0}.cshtml",
                "/Areas/Admin/Views.Custom/Shared/{0}.cshtml"
            };

            // Prepend custom paths to default view locations
            return customLocations.Concat(viewLocations);
        }
    }
}
