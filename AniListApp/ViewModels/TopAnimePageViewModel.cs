using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static AniListApp.BusinessLayer.ApiClasses.AnimeRankingItem;

namespace AniListApp.ViewModels
{
    public class TopAnimePageViewModel: INotifyPropertyChanged
    {
        public ObservableCollection<string> AnimeType { get; set; }
        public string selectedType;
        AccessToken token = SecureStorage.Default.GetToken();
        public int Rank { get; set; }
        public ObservableCollection<ItemDto> AnimeList { get; set; } = new ObservableCollection<ItemDto>();

        public string SelectedType
        {
            get => selectedType;
            set
            {
                if(selectedType != value)
                {
                    selectedType = value;
                    AnimeList.Clear();
                    Rank = 1;
                    EndPoint = null;
                    LoadAnimeList().ConfigureAwait(false);
                    OnPropertyChanged();
                }
            }
        }
        public string EndPoint {  get; set; }
        public ICommand LoadMoreCommand { get; }

        public TopAnimePageViewModel()
        {
            Rank = 1;
            AnimeType = new ObservableCollection<string>(["All", "TV series", "Movies", "Most popular"]);
            SelectedType = AnimeType.FirstOrDefault();
            LoadMoreCommand = new Command(async () => await LoadAnimeList());

        }

        private async Task LoadAnimeList()
        {
            AccessToken token = SecureStorage.Default.GetToken();

            if (EndPoint.IsNullOrEmpty())
            {
                string listType = SelectedType switch
                {
                    "All" => "all",
                    "TV series" => "tv",
                    "Movies" => "movie",
                    "Most popular" => "bypopularity"
                };

                EndPoint = $"https://api.myanimelist.net/v2/anime/ranking?ranking_type={listType}&limit=10&fields=mean";
            }

            RestRequest request = new RestRequest(EndPoint, Method.Get);
            request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

            var response = Api.Client.Execute(request);

            var animeListJson = response.Content;
            Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(animeListJson);

            var podaci = myDeserializedClass.data;

            foreach (var item in podaci)
            {
                ItemDto anime = new ItemDto();

                string titleCheck = item.node.title;

                if (titleCheck.Length >= 40)
                {
                    titleCheck = titleCheck.Substring(0, 40) + "...";
                }

                anime.Id = item.node.id;
                anime.Title = titleCheck;
                anime.Image = item.node.main_picture.medium;
                anime.Rank = Rank++;
                anime.Score = "Score: " + item.node.mean.ToString();

                AnimeList.Add(anime);
            }
            EndPoint = myDeserializedClass.paging.next;

        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
