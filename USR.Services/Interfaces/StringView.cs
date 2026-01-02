using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace USR.Services
{
    public class StringView : IView
    {
        public StringView(string viewName, string content)
        {
            ViewName = viewName;
            Content = content;
        }

        public string ViewName { get; }
        public string Content { get; }

        public Task RenderAsync(ViewContext context)
        {
            using var writer = context.Writer;
            writer.Write(Content);
            return Task.CompletedTask;
        }

        public string Path { get; }
    }

}
