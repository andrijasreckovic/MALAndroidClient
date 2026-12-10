using AniListApp.Common;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AniListApp
{
    public static class Api
    {
        private static RestClient _client;
        private static bool authorizationSet = false;
        public static string BaseUrl => "https://api.myanimelist.net/v2/";

        public static RestClient Client
        {
            get
            {
                if (_client == null)
                {
                    _client = new RestClient();
                }

                var token = SecureStorage.Default.GetToken();

                if (token != null && !authorizationSet)
                {
                    authorizationSet = true;
                    _client.AddDefaultHeader("Authorization", $"{token.TokenType} {token.Token}");
                }

                return _client;
            }
        }
    }
}
