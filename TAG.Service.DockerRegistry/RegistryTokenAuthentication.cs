using System;
using Waher.Networking.HTTP;
using Waher.Security;
using Waher.Security.JWT;

namespace TAG.Service.DockerRegistry
{
    /// <summary>
    /// Authenticates clients using JWT tokens, without offering the Bearer scheme to clients that do not use tokens.
    /// Docker interprets the realm of a Bearer challenge as the URL of a token server, and fails to log in if it is not,
    /// even if the Basic scheme is also offered.
    /// </summary>
    public class RegistryTokenAuthentication : JwtAuthentication
    {
        /// <summary>
        /// Authenticates clients using JWT tokens, without offering the Bearer scheme to clients that do not use tokens.
        /// Docker interprets the realm of a Bearer challenge as the URL of a token server, and fails to log in if it is not,
        /// even if the Basic scheme is also offered.
        /// </summary>
        /// <param name="RequireEncryption">If encryption is required.</param>
        /// <param name="MinStrength">Minimum security strength of algorithms used.</param>
        /// <param name="Realm">Realm.</param>
        /// <param name="Users">Optional Collection of users to authenticate against.
        /// If no collection is provided, any JWT token created by the factory will
        /// be accepted.</param>
        /// <param name="Factory">JWT token factory.</param>
        public RegistryTokenAuthentication(bool RequireEncryption, int MinStrength, string Realm, IUserSource Users, JwtFactory Factory)
            : base(RequireEncryption, MinStrength, Realm, Users, Factory)
        {
        }

        /// <summary>
        /// Gets available challenges for the authenticating client to respond to.
        /// </summary>
        /// <param name="Request">HTTP Request object.</param>
        /// <returns>Challenge strings.</returns>
        public override string[] GetChallenges(HttpRequest Request)
        {
            if (string.IsNullOrEmpty(GetAccessToken(Request)))
                return Array.Empty<string>();
            else
                return base.GetChallenges(Request);     // Tells the client what is wrong with its token.
        }
    }
}
