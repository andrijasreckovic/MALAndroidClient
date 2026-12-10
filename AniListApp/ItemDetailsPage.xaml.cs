using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using RestSharp;
using static AniListApp.BusinessLayer.ApiClasses.ItemDetails;

namespace AniListApp;

public partial class ItemDetailsPage : ContentPage
{
	public int Id { get; set; }
    public string Title { get; set; }
    public string Image { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public string Rank { get; set; }
    public string Status { get; set; }
    public string Score { get; set; }
    public string NumEpisodes { get; set; }
    public string Synopsis { get; set; }
    public string Genres { get; set; }
    public string Studios { get; set; }
    public CProp<bool> AddedAnime { get; set; } = new CProp<bool>();
    public CProp<bool> AddedManga { get; set; } = new CProp<bool>();
    public CProp<bool> EditedAnime { get; set; } = new CProp<bool>();
    public CProp<bool> EditedManga { get; set; } = new CProp<bool>();

    public ItemDetailsPage(int id, string type)
    {
        Id = id;
        string clientId = "";
        AccessToken token = SecureStorage.Default.GetToken();
        string endPoint = "";

        if (type == "anime")
        {
            endPoint = $"https://api.myanimelist.net/v2/{type}/{Id}?fields=id,title,main_picture,start_date,end_date,synopsis,mean,rank,status,genres,num_episodes,studios";
        }
        else
        {
            endPoint = $"https://api.myanimelist.net/v2/{type}/{Id}?fields=id,title,main_picture,start_date,end_date,synopsis,mean,rank,status,genres,num_chapters,studios";
        }

        RestRequest request = new RestRequest(endPoint, Method.Get);
        request.AddHeader("X-MAL-CLIENT-ID", clientId);

        var response = Api.Client.Execute(request);

        var animeListJson = response.Content;
        Roota podaci = JsonConvert.DeserializeObject<Roota>(animeListJson);

        Title = podaci.title;
        Image = podaci.main_picture.large;
        StartDate = $"Start date: {podaci.start_date}";
        EndDate = $"End date: {podaci.end_date}";
        Rank = $"Rank: {podaci.rank}";
        Status = $"Status: ";
        Status += podaci.status switch
        {
            "finished_airing" => "Finished airing",
            "currently_airing" => "Currently airing",
            "not_yet_aired" => "Not yet airing",
            "finished" => "Finished",
            "currently_publishing" => "Currently publishing",
            "not_yet_published" => "Not yet published",
            "on_hiatus" => "On hiatus"
        };
        Score = $"Score: {podaci.mean}";

        if(type == "anime")
        {
            NumEpisodes = $"Number of episodes: {podaci.num_episodes}";
        }
        else
        {
            NumEpisodes = $"Number of chapters: {podaci.num_chapters}";
        }

        Synopsis = podaci.synopsis;
        Genres = "Genres:\n";
        foreach (var genre in podaci.genres)
        {
            Genres += $"   -{genre.name}\n";
        }
        if (type == "anime")
        {
            Studios = "Studios:\n";
            foreach (var studio in podaci.studios)
            {
                Studios += $"   -{studio.name}\n";
            }
        }

        if(token != null)
        {
            string endPoint2 = $"https://api.myanimelist.net/v2/{type}/{podaci.id}?fields=my_list_status";

            RestRequest request2 = new RestRequest(endPoint2, Method.Get);
            request2.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

            var response2 = Api.Client.Execute(request2);

            var animeListJson2 = response2.Content;
            Roota podaci2 = JsonConvert.DeserializeObject<Roota>(animeListJson2);

            if(podaci2.my_list_status != null)
            {
                if(type == "anime")
                {
                    AddedAnime.Value = false;
                    EditedAnime.Value = true;
                    AddedManga.Value = false;
                    EditedManga.Value = false;
                }
                else
                {
                    AddedAnime.Value = false;
                    EditedAnime.Value = false;
                    AddedManga.Value = false;
                    EditedManga.Value = true;

                }
            }
            else
            {
                if (type == "anime")
                {
                    AddedAnime.Value = true;
                    EditedAnime.Value = false;
                    AddedManga.Value = false;
                    EditedManga.Value = false;
                }
                else
                {
                    AddedAnime.Value = false;
                    EditedAnime.Value = false;
                    AddedManga.Value = true;
                    EditedManga.Value = false;
                }
            }

            int a = 2;
        }
        else
        {
            AddedAnime.Value = false;
            EditedAnime.Value = false;
            AddedManga.Value = false;
            EditedManga.Value = false;
        }

        InitializeComponent();
	}

    private void CloseModal(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PopModalAsync();
    }
    private void AddItemAnime(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PushModalAsync(new UpdateItemPage(Id, "anime"));
    }
    private void AddItemManga(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PushModalAsync(new UpdateItemPage(Id, "manga"));
    }
    private void EditItemAnime(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PushModalAsync(new UpdateItemPage(Id, "anime"));
    }
    private void EditItemManga(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PushModalAsync(new UpdateItemPage(Id, "manga"));
    }
}