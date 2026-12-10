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
    class MyMangaPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ItemDto> MangaList { get; set; } = new ObservableCollection<ItemDto>();
        public ObservableCollection<string> MangaStatus { get; set; }

        public string selectedStatus;
        public string SelectedStatus
        {
            get => selectedStatus;
            set
            {
                if (selectedStatus != value)
                {
                    selectedStatus = value;
                    OnPropertyChanged();
                    MangaList.Clear();
                    Rank = 1;
                    EndPoint = null;
                    LoadMangaList().ConfigureAwait(false);
                }
            }
        }
        public ICommand LoadMoreCommand { get; }
        public ICommand LoadItemsCommand { get; }
        public string EndPoint { get; set; }
        public int Rank { get; set; }

        public MyMangaPageViewModel()
        {
            LoadItemsCommand = new Command(async () => await LoadMangaList());
            LoadMoreCommand = new Command(async () => await LoadMangaList());
            Rank = 1;
            MangaStatus = new ObservableCollection<string>(["Reading", "Completed", "On hold", "Dropped", "Planning to read"]);
            SelectedStatus = MangaStatus.FirstOrDefault();

        }
        public async Task LoadMangaList()
        {

            AccessToken token = SecureStorage.Default.GetToken();

            if (EndPoint.IsNullOrEmpty())
            {
                string listStatus = SelectedStatus switch
                {
                    "Reading" => "reading",
                    "Completed" => "completed",
                    "On hold" => "on_hold",
                    "Dropped" => "dropped",
                    "Planning to read" => "plan_to_read"
                };

                EndPoint = $"https://api.myanimelist.net/v2/users/@me/mangalist?limit=50&fields=list_status&sort=list_updated_at&status={listStatus}";
            }

            RestRequest request = new RestRequest(EndPoint, Method.Get);
            request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

            var response = Api.Client.Execute(request);

            var mangaListJson = response.Content;
            Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(mangaListJson);

            var podaci = myDeserializedClass.data;

            foreach (var item in podaci)
            {
                ItemDto manga = new ItemDto();

                string titleCheck = item.node.title;

                if (titleCheck.Length >= 40)
                {
                    titleCheck = titleCheck.Substring(0, 40) + "...";
                }

                manga.Id = item.node.id;
                manga.Title = titleCheck;
                manga.Image = item.node.main_picture.medium;
                manga.Rank = Rank++;
                manga.Score = "My score: " + item.list_status.score;

                string itemStatus = item.list_status.status switch
                {
                    "reading" => "Reading",
                    "completed" => "Completed",
                    "on_hold" => "On hold",
                    "dropped" => "Dropped",
                    "plan_to_read" => "Planning to read"
                };
                manga.Status = "Status: " + itemStatus;

                MangaList.Add(manga);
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
