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
    public class TopMangaPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> MangaType { get; set; }
        public string selectedType;
        public ICommand LoadMoreCommand { get; }
        public int Rank { get; set; }
        public string EndPoint { get; set; }
        public ObservableCollection<ItemDto> MangaList { get; set; } = new ObservableCollection<ItemDto>();

        public string SelectedType
        {
            get => selectedType;
            set
            {
                if (selectedType != value)
                {
                    selectedType = value;
                    MangaList.Clear();
                    Rank = 1;
                    EndPoint = null;
                    LoadMangaList().ConfigureAwait(false);
                    OnPropertyChanged();
                }
            }
        }

        public TopMangaPageViewModel()
        {
            Rank = 1;
            MangaType = new ObservableCollection<string>(["All", "Manga", "Light novels", "Manhwa", "Most popular"]);
            SelectedType = MangaType.FirstOrDefault();
            LoadMoreCommand = new Command(async () => await LoadMangaList());

        }

        private async Task LoadMangaList()
        {
            AccessToken token = SecureStorage.Default.GetToken();

            if (EndPoint.IsNullOrEmpty())
            {
                string listType = SelectedType switch
                {
                    "All" => "all",
                    "Manga" => "manga",
                    "Light novels" => "novels",
                    "Manhwa" => "manhwa",
                    "Most popular" => "bypopularity"
                };

                EndPoint = $"https://api.myanimelist.net/v2/manga/ranking?ranking_type={listType}&limit=10&fields=mean";
            }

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

                MangaList.Add(anime);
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
