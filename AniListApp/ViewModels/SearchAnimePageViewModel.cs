using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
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
    public class SearchAnimePageViewModel : INotifyPropertyChanged
    {
        public CProp<string> Keyword { get; set; } = new CProp<string>();
        public bool timerTrack { get; set; }
        public ObservableCollection<ItemDto> AnimeList { get; set; } = new ObservableCollection<ItemDto>();

        public SearchAnimePageViewModel()
        {
            Keyword.OnChange = Wait;
            timerTrack = false;
            LoadAnimeList();
        }

        public async void Wait()
        {
            if(timerTrack == false)
            {
                timerTrack = true;
                await Task.Delay(2000);
                LoadAnimeList();
                timerTrack = false;
            }
        }
        public void LoadAnimeList()
        {
            if (!string.IsNullOrEmpty(Keyword.Value) && Keyword.Value.TrimEnd(new Char[] {' '}).Length >= 3)
            {
                AnimeList.Clear();

                AccessToken token = SecureStorage.Default.GetToken();

                string endPoint = $"https://api.myanimelist.net/v2/anime?q={Keyword.Value}&limit=5&fields=mean";

                RestRequest request = new RestRequest(endPoint, Method.Get);
                request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

                var response = Api.Client.Execute(request);

                var animeListJson = response.Content;
                Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(animeListJson);

                var podaci = myDeserializedClass.data;

                int rank = 1;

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
                    anime.Rank = rank++;
                    anime.Score = "Score: " + item.node.mean.ToString();

                    AnimeList.Add(anime);
                }
            }

            OnPropertyChanged(nameof(AnimeList));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
