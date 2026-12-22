using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.WebAssets;
using IdentityNexus.Components;
using Localize.Components;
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
        /// Framework files are served from the host web root under the mount path, because the UI's
        /// <c>&lt;base href&gt;</c> makes Blazor request them there. When <c>blazor.web.js</c> is missing, the request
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
            group.MapBlazorFrameworkFiles();

            group.MapRazorComponents<IdentityNexusApp>()
                .AddInteractiveServerRenderMode()
                .DisableAntiforgery();

            return group;
        }
    }
}