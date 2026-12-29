namespace VirtoCommerce.GoogleSSO.Core.Models;

public class GoogleSsoOptions
{
    /// <summary>
    /// Determines whether the user authentication via Google SSO is enabled.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Sets AuthenticationType value for Google SSO authentication provider.
    /// </summary>
    public string AuthenticationType { get; set; } = "GoogleSSO";

    /// <summary>
    /// Sets human-readable caption for Google SSO authentication provider. It is visible on sign-in page.
    /// </summary>
    public string AuthenticationCaption { get; set; } = "Google";

    /// <summary>
    /// Application ID of the VirtoCommerce platform application registered in Google Developer Console.
    /// </summary>
    public string ApplicationId { get; set; }

    /// <summary>
    /// Client Secret for Google SSO authentication provider.
    /// </summary>
    public string Secret { get; set; }

    /// <summary>
    /// Default user type for users created by Google SSO accounts.
    /// </summary>
    public string DefaultUserType { get; set; } = "Manager";

    /// <summary>
    /// Default user roles for users created by Google SSO accounts.
    /// </summary>
    public string[] DefaultUserRoles { get; set; }

    /// <summary>
    /// Login type priority
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// Allow creating new user when a user authenticates via AD for the first time
    /// </summary>
    public bool AllowCreateNewUser { get; set; } = true;

    /// <summary>
    /// Display dedicated login form or not
    /// </summary>
    public bool HasLoginForm { get; set; } = true;

    /// <summary>
    /// When true, signing out of Virto Commerce also redirects the browser to https://accounts.google.com/Logout,
    /// which signs the user out of ALL Google accounts in the browser (Gmail, Drive, etc.).
    /// Google does not support signing out of a single relying party, so by default only the local session is ended.
    /// </summary>
    public bool SignOutFromProvider { get; set; }

    /// <summary>
    /// The "prompt" parameter of the sign-in request. The default value makes the provider show the account picker,
    /// so nobody can silently sign in again with the previous user's account. Set an empty value to use the provider's default behavior.
    /// </summary>
    public string Prompt { get; set; } = "select_account";
}
