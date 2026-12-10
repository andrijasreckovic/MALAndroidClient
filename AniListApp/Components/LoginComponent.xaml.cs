using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using RestSharp;
using System.Text.Json;

namespace AniListApp.Components;

public partial class LoginComponent : ContentView
{
	public LoginComponent()
	{
		InitializeComponent();
	}

    private async void LogInCommand(object sender, EventArgs e)
    {

        var (challenge, verifier) = Pkce.Generate();

        Console.WriteLine(challenge);
        Console.WriteLine(verifier);

        string clientId = "";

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

            var tokenTest = JsonSerializer.Deserialize<TokenDto>(token);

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

            //string tknType = tokenTest.token_type;
            //var request2 = new RestRequest("https://api.myanimelist.net/v2/users/@me", Method.Get);
            //request2.AddHeader("Authorization", $"{tknType} {accessToken}");

            //var response2 = Api.Client.Execute(request2);

            int a = 5;
        }
        catch (TaskCanceledException ex)
        {
            // Use stopped auth
        }

    }
}