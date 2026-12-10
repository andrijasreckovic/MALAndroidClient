using AniListApp.BusinessLayer.DTO;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AniListApp.Common
{
    public static class SecureStorageExtensions
    {
        public static AccessToken GetToken(this ISecureStorage storage)
        {
            var tokenRaw = Task.Run(async () => await storage.GetAsync("token")).Result;

            if (tokenRaw == null)
            {
                return null;
            }

            var token = JsonSerializer.Deserialize<TokenDto>(tokenRaw);

            string accessToken = token.access_token;
            string tokenType = token.token_type;
            int exp = token.expires_in;
            string refreshToken = token.refresh_token; //ubaci u IF

            var timeToken = Task.Run(async () => await storage.GetAsync("time")).Result;

            DateTime old = DateTime.ParseExact(timeToken, "O", CultureInfo.InvariantCulture);

            if ((DateTime.Now - old).TotalSeconds > exp)
            {
                string urlToken = "https://myanimelist.net/v1/oauth2/token";

                var request = new RestRequest(urlToken, Method.Post);

                request.AddHeader("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");
                request.AddParameter("grant_type", "refresh_token", ParameterType.GetOrPost);
                request.AddParameter("refresh_token", refreshToken, ParameterType.GetOrPost);

                var response = Api.Client.Execute(request);

                var tokenNew = response.Content;

                if (tokenNew != null)
                {
                    Task tokenTask = SecureStorage.Default.SetAsync("token", tokenNew);

                    DateTime now = DateTime.Now;
                    string strDate = now.ToString("O");
                    Task timeTask = SecureStorage.Default.SetAsync("time", strDate);

                }
            }

            return new AccessToken { TokenType = tokenType, Token = accessToken };
        }
    }
}
