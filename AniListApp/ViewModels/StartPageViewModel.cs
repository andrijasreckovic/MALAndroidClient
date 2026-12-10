using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using Microsoft.Maui.Controls.PlatformConfiguration;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using Newtonsoft.Json.Linq;
using static AniListApp.BusinessLayer.ApiClasses.AnimeRankingItem;
using Newtonsoft.Json;
using static AniListApp.BusinessLayer.ApiClasses.ItemDetails;

namespace AniListApp.ViewModels
{
    public class StartPageViewModel
    {
        public CProp<string> PageTitle {  get; set; } = new CProp<string>();
        public ObservableCollection<ItemDto> PopularAnimes { get; set; } = new ObservableCollection<ItemDto>();
        public ICommand LogInCommand { get; }

        public const string clientId = "";

        public StartPageViewModel()
        {
            PageTitle.Value = "Welcome to (unofficial) MyAnimeList client!";
            LogInCommand = new Command(LogInRedirect);

            LoadItems();
        }

        private async void LogInRedirect()
        {

            var (challenge, verifier) = Pkce.Generate();

            Console.WriteLine(challenge);
            Console.WriteLine(verifier);

            try
            {
#if WINDOWS

                WinUIEx.WebAuthenticatorResult result = await WinUIEx.WebAuthenticator.AuthenticateAsync(
                    new Uri($"https://myanimelist.net/v1/oauth2/authorize?response_type=code&client_id={clientId}&code_challenge={verifier}"),
                    new Uri("myapp://"));

                string authCode = result.Properties["code"];
#else
                WebAuthenticatorResult authResult = await WebAuthenticator.Default.AuthenticateAsync(
                    new Uri($"https://myanimelist.net/v1/oauth2/authorize?response_type=code&client_id={clientId}&code_challenge={verifier}"),
                    new Uri("myapp://"));

                string authCode = authResult.Get("code");
#endif

                string urlToken = "https://myanimelist.net/v1/oauth2/token";

                var request = new RestRequest(urlToken, Method.Post);
                
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");
                request.AddParameter("client_id", clientId, ParameterType.GetOrPost);
                request.AddParameter("code", authCode, ParameterType.GetOrPost);
                request.AddParameter("code_verifier", verifier, ParameterType.GetOrPost);
                request.AddParameter("grant_type", "authorization_code", ParameterType.GetOrPost);

                var response = Api.Client.Execute(request);

                var token = response.Content;

                var tokenTest = System.Text.Json.JsonSerializer.Deserialize<TokenDto>(token);

                string accessToken = tokenTest.access_token;

                if (token != null)
                {
                    Task tokenTask = SecureStorage.Default.SetAsync("token", token);
                    await tokenTask;

                    DateTime now = DateTime.Now;
                    string strDate = now.ToString("O");
                    Task timeTask = SecureStorage.Default.SetAsync("time", strDate);
                    await timeTask;

                    AccessToken ac = SecureStorage.Default.GetToken();

                    App.Current.MainPage = new AppShell();
                }
            }
            catch (TaskCanceledException e)
            {
                // Use stopped auth
            }

        }

        private void LoadItems()
        {
            DateTime time = DateTime.Now;

            string currentYear = time.Year.ToString();
            int currentMonth = time.Month;

            string currentSeason = currentMonth switch
            {
                1 or 2 or 3 => "winter",
                4 or 5 or 6 => "spring",
                7 or 8 or 9 => "summer",
                10 or 11 or 12 => "fall"
            };

            string endPoint = $"https://api.myanimelist.net/v2/anime/season/{currentYear}/{currentSeason}?limit=10&sort='anime_score'&fields=mean";

            RestRequest request = new RestRequest(endPoint, Method.Get);
            request.AddHeader("X-MAL-CLIENT-ID", clientId);

            var response = Api.Client.Execute(request);
            var animeListJson = response.Content;

            Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(animeListJson);

            var podaci = myDeserializedClass.data;

            string animeId = "";
            int rank = 1;

            foreach(var item in podaci)
            {
                ItemDto anime = new ItemDto();

                string titleCheck = item.node.title;

                if(titleCheck.Length >= 30)
                {
                    titleCheck = titleCheck.Substring(0, 27) + "...";
                }

                anime.Id = item.node.id;
                anime.Title = titleCheck;
                anime.Image = item.node.main_picture.medium;
                anime.Rank = rank++;
                anime.Score = "Score: " + item.node.mean.ToString();

                PopularAnimes.Add(anime);
            }
        }
    }
}
