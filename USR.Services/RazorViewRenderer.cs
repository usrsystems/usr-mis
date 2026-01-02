using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace USR.Services
{
    public interface IRazorViewRenderer
    {
        Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model);
        Task<string> RenderInMemoryTemplateAsync<TModel>(string templateContent, TModel model);
    }
    public class RazorViewRenderer : IRazorViewRenderer
    {
        private IRazorViewEngine _viewEngine;
        private ITempDataProvider _tempDataProvider;
        private IServiceProvider _serviceProvider;

        public RazorViewRenderer(IRazorViewEngine viewEngine, ITempDataProvider tempDataProvider, IServiceProvider serviceProvider)
        {
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
        }


        public async Task<string> RenderInMemoryTemplateAsync<TModel>(string templateContent, TModel model)
        {
            try
            {
                var viewName = Guid.NewGuid().ToString();
                var viewContent = $"@model {typeof(TModel).FullName}\n" + templateContent;
                var view = new StringView(viewName, viewContent);

                await using var stringWriter = new StringWriter();

                var actionContext = new ActionContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        RequestServices = _serviceProvider
                    }
                };

                var viewEngineResult = _viewEngine.FindView(actionContext, view.ViewName, false);
                if (!viewEngineResult.Success)
                {
                    throw new InvalidOperationException($"Could not find view: {view.ViewName}");
                }

                var viewContext = new ViewContext(
                    actionContext,
                    viewEngineResult.View,
                    new ViewDataDictionary<TModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary()) { Model = model },
                    new TempDataDictionary(new DefaultHttpContext(), _tempDataProvider),
                    stringWriter,
                    new HtmlHelperOptions()
                );

                await viewEngineResult.View.RenderAsync(viewContext);
                return stringWriter.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return "";
            }

        }

        public async Task<string> RenderTemplateAsync<TModel>(string templateContent, TModel model)
        {
            var modelType = typeof(TModel).FullName; // Get the full type name for the @model directive
            if (string.IsNullOrWhiteSpace(modelType))
                throw new InvalidOperationException("Unable to determine the model type.");

            // Add the @model directive to the template content
            var viewContent = $"@model {modelType}\n{templateContent}";

            // Create a dynamic in-memory view
            var view = new StringView(Guid.NewGuid().ToString(), viewContent);

            var actionContext = GetActionContext();

            // Create ViewDataDictionary for the model
            var viewData = new ViewDataDictionary<TModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

            try
            {
                using var output = new StringWriter();
                var viewContext = new ViewContext(
                    actionContext,
                    view,
                    viewData,
                    new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                    output,
                    new HtmlHelperOptions()
                );

                // Render the template
                await view.RenderAsync(viewContext);
                return output.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return "";
            }
        }

        public async Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model)
        {
            var actionContext = GetActionContext();
            var view = FindView(actionContext, viewName);
            var viewData = new ViewDataDictionary<TModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

            using (var output = new StringWriter())
            {
                var viewContext = new ViewContext(
                    actionContext,
                    view,
                    viewData,
                    new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                    output,
                    new HtmlHelperOptions()
                );
                await view.RenderAsync(viewContext);
                return output.ToString();
            }
        }

        private IView FindView(ActionContext actionContext, string viewName)
        {
            var getViewResult = _viewEngine.GetView(executingFilePath: null, viewPath: viewName, isMainPage: true);
            if (getViewResult.Success)
            {
                return getViewResult.View;
            }

            var findViewResult = _viewEngine.FindView(actionContext, viewName, isMainPage: true);
            if (findViewResult.Success)
            {
                return findViewResult.View;
            }

            var searchedLocations = getViewResult.SearchedLocations.Concat(findViewResult.SearchedLocations);
            var errorMessage = string.Join(
                Environment.NewLine,
                new[] { $"Unable to find view '{viewName}'. The following locations were searched:" }.Concat(searchedLocations)); ;

            throw new InvalidOperationException(errorMessage);
        }

        private ActionContext GetActionContext()
        {
            var httpContext = new DefaultHttpContext
            {
                RequestServices = _serviceProvider
            };

            return new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        }
    }
}
