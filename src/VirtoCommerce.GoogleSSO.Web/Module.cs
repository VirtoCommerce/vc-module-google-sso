using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VirtoCommerce.GoogleSSO.Core.Models;
using VirtoCommerce.GoogleSSO.Data.Services;
using VirtoCommerce.Platform.Core.Modularity;
using VirtoCommerce.Platform.Core.Security.ExternalSignIn;
using VirtoCommerce.Platform.Security.ExternalSignIn;

namespace VirtoCommerce.GoogleSSO.Web;

public class Module : IModule, IHasConfiguration
{
    public ManifestModuleInfo ModuleInfo { get; set; }
    public IConfiguration Configuration { get; set; }

    public void Initialize(IServiceCollection serviceCollection)
    {
        var googleSsoSection = Configuration.GetSection("GoogleSSO");

        if (googleSsoSection.GetChildren().Any())
        {
            var options = new GoogleSsoOptions();
            googleSsoSection.Bind(options);
            serviceCollection.Configure<GoogleSsoOptions>(googleSsoSection);

            if (options.Enabled)
            {
                var authBuilder = new AuthenticationBuilder(serviceCollection);

                //https://docs.microsoft.com/en-us/azure/active-directory/develop/microsoft-identity-web
                authBuilder.AddOpenIdConnect(options.AuthenticationType, options.AuthenticationCaption,
                    openIdConnectOptions =>
                    {
                        openIdConnectOptions.ClientId = options.ApplicationId;
                        openIdConnectOptions.ClientSecret = options.Secret;

                        openIdConnectOptions.Authority = "https://accounts.google.com";
                        openIdConnectOptions.UseTokenLifetime = true;
                        openIdConnectOptions.CallbackPath = new PathString("/signin-google");
                        openIdConnectOptions.SignInScheme = IdentityConstants.ExternalScheme;

                        openIdConnectOptions.Scope.Add("openid");
                        openIdConnectOptions.Scope.Add("profile");
                        openIdConnectOptions.Scope.Add("email");

                        openIdConnectOptions.Events.OnRedirectToIdentityProvider = context =>
                        {
                            var oidcUrl = context.Properties.GetOidcUrl();
                            if (!string.IsNullOrEmpty(oidcUrl))
                            {
                                context.ProtocolMessage.RedirectUri = oidcUrl;
                            }
                            return Task.CompletedTask;
                        };

                        openIdConnectOptions.Events.OnRedirectToIdentityProviderForSignOut = context =>
                        {
                            // Google publishes no end_session_endpoint, so it cannot end the session of one
                            // relying party only. Its /Logout endpoint signs the browser out of every Google account.
                            if (!options.SignOutFromGoogle)
                            {
                                // The platform has already removed its own cookies (SignInManager.SignOutAsync),
                                // so just go back to the application instead of calling Google.
                                context.Response.Redirect(string.IsNullOrEmpty(context.Properties?.RedirectUri) ? "/" : context.Properties.RedirectUri);
                                context.HandleResponse();
                            }
                            else if (string.IsNullOrEmpty(context.ProtocolMessage.IssuerAddress))
                            {
                                context.ProtocolMessage.IssuerAddress = "https://accounts.google.com/Logout";
                            }

                            return Task.CompletedTask;
                        };
                    });

                // register default external provider implementation
                serviceCollection.AddSingleton<GoogleSSOExternalSignInProvider>();
                serviceCollection.AddSingleton(provider => new ExternalSignInProviderConfiguration
                {
                    AuthenticationType = options.AuthenticationType,
                    Provider = provider.GetService<GoogleSSOExternalSignInProvider>(),
                    LogoUrl = "Modules/$(VirtoCommerce.GoogleSSO)/Content/provider-logo.webp"
                });
            }
        }
    }

    public void PostInitialize(IApplicationBuilder appBuilder)
    {
        // Nothing to do here
    }

    public void Uninstall()
    {
        // Nothing to do here
    }
}
