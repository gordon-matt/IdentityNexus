using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.WebAssets;
using IdentityNexus.Components;
using Localize.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;

namespace IdentityNexus;

/// <summary>Mounts the IdentityNexus management UI.</summary>
public static class EndpointRouteBuilderExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>
        /// Mounts the management UI at <see cref="IdentityNexusOptions.BasePath"/>. Secure the
        /// returned group the same way as any other endpoint:
        /// <code>app.MapIdentityNexus().RequireAuthorization("Administrators");</code>
        /// </summary>
        /// <returns>The route group at the mount path. Antiforgery is disabled for the Blazor endpoints in that group.</returns>
        /// <remarks>
        /// The assembly's embedded files and the NetForge assets are mapped on the host, not only inside the group.
        /// <c>_framework/blazor.web.js</c> is served from the host web root. When that file is missing, the request
        /// ends with a problem response whose status is 404.
        /// </remarks>
        public RouteGroupBuilder MapIdentityNexus()
        {
            if (endpoints is IApplicationBuilder app)
            {
                app.UseLocalize();
            }

            endpoints.MapLocalizeCulture();

            var options = endpoints.ServiceProvider.GetRequiredService<IOptions<IdentityNexusOptions>>().Value;
            endpoints.MapEmbeddedContent(typeof(EndpointRouteBuilderExtensions).Assembly);
            endpoints.MapNetForgeAssets();

            var group = endpoints.MapGroup(options.BasePath);
            group.MapGet("_framework/blazor.web.js", ServeBlazorScript).ExcludeFromDescription();

            group.MapRazorComponents<IdentityNexusApp>()
                .AddInteractiveServerRenderMode()
                .DisableAntiforgery();

            return group;
        }
    }

    private static IResult ServeBlazorScript(IWebHostEnvironment environment)
    {
        var file = environment.WebRootFileProvider.GetFileInfo("_framework/blazor.web.js");

        return !file.Exists
            ? Results.Problem(
                "blazor.web.js was not found in the web root. IdentityNexus needs the host to be built with " +
                "the ASP.NET Core Web SDK, and static web assets to be enabled outside Development " +
                "(they are copied into wwwroot on publish).",
                statusCode: StatusCodes.Status404NotFound)
            : file.PhysicalPath is { } physicalPath
            ? Results.File(physicalPath, "text/javascript")
            : Results.Stream(file.CreateReadStream(), "text/javascript", lastModified: file.LastModified);
    }
}