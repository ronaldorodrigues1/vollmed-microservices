// Copyright (c) Duende Software. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using Duende.IdentityModel;

namespace MedVoll.Identity;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResource()
            {
                Name = "verification",
                UserClaims =
                [
                    JwtClaimTypes.Email,
                    JwtClaimTypes.EmailVerified
                ]
            }
        ];

    public static IEnumerable<ApiScope> ApiScopes =>
        [
            new ApiScope(name: "medvoll.api", displayName: "Medvoll API")
        ];

    public static IEnumerable<Client> Clients =>
        [
            new Client
            {
                ClientId = "medvoll.web",
                ClientName = "Medvoll Web Client",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = true,
                ClientSecrets = { new Secret("secret".Sha256()) },
                
                RedirectUris = { "https://localhost:7236/signin-oidc" },
                PostLogoutRedirectUris = { "https://localhost:7236/signout-callback-oidc" },

                AllowedScopes = { "openid", "profile", "medvoll.api" },

                AllowOfflineAccess = true,
            }
        ];
}
