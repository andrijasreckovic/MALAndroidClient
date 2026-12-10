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
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static AniListApp.BusinessLayer.ApiClasses.AnimeRankingItem;

namespace AniListApp.ViewModels
{
    public class MyAnimePageViewModel: INotifyPropertyChanged
    {
        public ObservableCollection<ItemDto> AnimeList { get; set; } = new ObservableCollection<ItemDto>();
        public ObservableCollection<string> AnimeStatus { get; set; }

        public string selectedStatus;
        public string SelectedStatus
        {
            get => selectedStatus;
            set
            {
                if (selectedStatus != value)
                {
                    selectedStatus = value;
                    AnimeList.Clear();
                    Rank = 1;
                    EndPoint = null;
                    LoadAnimeList().ConfigureAwait(false);
                    OnPropertyChanged();
                }
            }
        }
        public ICommand LoadItemsCommand { get; }
        public ICommand LoadMoreCommand { get; }
        public string EndPoint { get; set; }
        public int Rank { get; set; }

        public MyAnimePageViewModel()
        {
            LoadItemsCommand = new Command(async () => await LoadAnimeList());
            LoadMoreCommand = new Command(async () => await LoadAnimeList());
            Rank = 1;
            AnimeStatus = new ObservableCollection<string>(["Watching", "Completed", "On hold", "Dropped", "Planning to watch"]);
            SelectedStatus = AnimeStatus.FirstOrDefault();

        }
        public async Task LoadAnimeList()
        {

            AccessToken token = SecureStorage.Default.GetToken();

            if (EndPoint.IsNullOrEmpty())
            {
                string listStatus = SelectedStatus switch
                {
                    "Watching" => "watching",
                    "Completed" => "completed",
                    "On hold" => "on_hold",
                    "Dropped" => "dropped",
                    "Planning to watch" => "plan_to_watch"
                };

                EndPoint = $"https://api.myanimelist.net/v2/users/@me/animelist?limit=50&fields=list_status&sort=list_updated_at&status={listStatus}";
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
                anime.Score = "My score: " + item.list_status.score;

                string itemStatus = item.list_status.status switch
                {
                    "watching" => "Watching",
                    "completed" => "Completed",
                    "on_hold" => "On hold",
                    "dropped" => "Dropped",
                    "plan_to_watch" => "Planning to watch"
                };
                anime.Status = "Status: " + itemStatus;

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
