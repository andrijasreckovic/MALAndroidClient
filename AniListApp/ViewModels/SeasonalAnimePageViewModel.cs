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
using static AniListApp.BusinessLayer.ApiClasses.ItemDetails;

namespace AniListApp.ViewModels
{
    public class SeasonalAnimePageViewModel : INotifyPropertyChanged
    {
        public CProp<string> AnimeYear { get; set; } = new CProp<string>();
        public ObservableCollection<string> AnimeSeason { get; set; }
        public ICommand LoadMoreCommand { get; }
        public int Rank { get; set; }
        public string EndPoint { get; set; }
        public string selectedSeason;

        public ObservableCollection<ItemDto> AnimeList { get; set; } = new ObservableCollection<ItemDto>();

        public ICommand ShowListCommand { get; }
        public string SelectedSeason
        {
            get => selectedSeason;
            set
            {
                if (selectedSeason != value)
                {
                    selectedSeason = value;
                    AnimeList.Clear();
                    Rank = 1;
                    EndPoint = null;
                    LoadAnimeListAsync().ConfigureAwait(false);
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ChangeTypeCommand { get; }

        public SeasonalAnimePageViewModel()
        {
            Rank = 1;
            AnimeSeason = new ObservableCollection<string>(["Winter", "Spring", "Summer", "Fall"]);
            SelectedSeason = AnimeSeason.FirstOrDefault();

            ChangeTypeCommand = new Command(async () => await LoadAnimeListAsync());

            LoadAnimeListAsync().ConfigureAwait(false);

            ShowListCommand = new Command(async () => await LoadAnimeListAsync());

            LoadMoreCommand = new Command(async () => await LoadAnimeListAsync());
        }

        private async Task LoadAnimeListAsync()
        {
            int yearInput = 0;
            if (AnimeYear.Value == null)
                return;
            else if (AnimeYear.Value.Length != 4)
                return;
            else if (!int.TryParse(AnimeYear.Value, out yearInput))
                return;
            else if (yearInput < 1900 || yearInput > DateTime.Now.Year)
                return;

            if (EndPoint.IsNullOrEmpty())
            {
                string listSeason = SelectedSeason switch
                {
                    "Winter" => "winter",
                    "Spring" => "spring",
                    "Summer" => "summer",
                    "Fall" => "fall"
                };

                EndPoint = $"https://api.myanimelist.net/v2/anime/season/{yearInput}/{listSeason}?limit=50&fields=mean";
            }

            AccessToken token = SecureStorage.Default.GetToken();

            RestRequest request = new RestRequest(EndPoint, Method.Get);
            request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

            var response = Api.Client.Execute(request);

            var animeListJson = response.Content;
            Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(animeListJson);

            var podaci = myDeserializedClass.data;

            string animeId = "";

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
