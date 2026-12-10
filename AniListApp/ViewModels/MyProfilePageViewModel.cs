using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static AniListApp.BusinessLayer.ApiClasses.Profile;

namespace AniListApp.ViewModels
{
    public class MyProfilePageViewModel
    {
        public string Welcome { get; set; }
        public string Image { get; set; }
        public CProp<string> Birthday { get; set; } = new CProp<string>();
        public string JoinedAt { get; set; }
        public CProp<string> Gender { get; set; } = new CProp<string>();
        public MyProfilePageViewModel()
        {
            string endPoint = "https://api.myanimelist.net/v2/users/@me?fields=anime_statistics";
            AccessToken token = SecureStorage.Default.GetToken();

            RestRequest request = new RestRequest(endPoint, Method.Get);
            request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

            var response = Api.Client.Execute(request);

            var animeListJson = response.Content;
            Root podaci = JsonConvert.DeserializeObject<Root>(animeListJson);

            Welcome = $"Welcome " + podaci.name;
            Image = podaci.picture;

            if(podaci.birthday != null)
            {
                Birthday.Value = "Birthday: " + podaci.birthday;
                Birthday.IsActive = true;
            }
            else
            {
                Birthday.IsActive = false;
            }

            JoinedAt = "Joined at: " + podaci.joined_at.ToShortDateString().ToString();

            if(podaci.gender != null)
            {
                Gender.Value = "Gender: " + podaci.gender;
                Gender.IsActive = true;
            }
            else
            {
                Gender.IsActive = false;
            }
        }
    }
}
