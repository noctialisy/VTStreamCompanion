using System;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Streamer.bot.Plugin.Interface;
using System.Threading.Tasks;

public class CPHInline
{
	private static readonly HttpClient _httpClient = new HttpClient{Timeout = TimeSpan.FromSeconds(30)};

    public void Init() {
        // Ensure we are working with a clean slate
        _httpClient.DefaultRequestHeaders.Clear();

    }

    public void Dispose() {
        // Free up allocations
        _httpClient.Dispose();

    }

    public bool Execute() {
        // ...
        string cherryInput = "";
        string url = "https://example.com";
        string memo = "0";
        string username = "noctialisy";

        // Check if a reward name matches your target title
        if (CPH.TryGetArg("rewardName", out string rewardName))
        {
            if (rewardName == "Cherry Ask AI") 
            {
                if (!CPH.TryGetArg("rawInput", out cherryInput)) return false;
                if (!CPH.TryGetArg("userName", out username)) return false;
                url = url + "/cherry-talk";
                memo = "1";

            }
            else if (rewardName == "Fox Blessings")
            {
                if (!CPH.TryGetArg("userName", out username)) return false;
                if (!CPH.TryGetArg("userId", out string userId)) return false;

                url = url + "/cherry-talk";

                // Update Attendance and Souls
                string userAttendance = CPH.GetTwitchUserVar<string>(username, "Attendance", true);

                // Check if userAttendance is empty
                if (string.IsNullOrEmpty(userAttendance))
                {
                    userAttendance = "0";
                }

                int userAttendanceInt = 0;
                int newUserAttendance = 0;
                if (int.TryParse(userAttendance, out userAttendanceInt))
                {
                    newUserAttendance = userAttendanceInt + 1;
                    CPH.SetTwitchUserVar(username, "Attendance", newUserAttendance, true);

                }

                string userSoul = CPH.GetTwitchUserVar<string>(username, "Soul", true);

                // Check if userSouls is empty
                if (string.IsNullOrEmpty(userSoul))
                {
                    userSoul = "0";
                }

                int userSoulInt = 0;
                if (int.TryParse(userSoul, out userSoulInt))
                {
                    CPH.SetTwitchUserVar(username, "Soul", userSoulInt + 1, true);

                }

                // Check username
                if (username == "etherealeleth")
                {
                    username = "Eleth";

                }
                else if (username == "thatguyalexier")
                {
                    username = "Alex";

                }
                else if (username == "IchigoTaisho")
                {
                    username = "Ichii";
                }
                
                url = "https://n8n.noctialisy.com/webhook/cherry-talk";
                cherryInput = $"Greet the twitch user {username} and thank them for praying at noctialisy's shrine.";
                string outputMessage = $"{username} just prayed at the temple and received one good soul. They have prayed a total of {newUserAttendance} times.";
                CPH.SendMessage(outputMessage, true, true);

            }
            else
            {
                url = url + "/cherry-alert";

                if (CPH.TryGetArg("rawInput", out string input0) && !string.IsNullOrWhiteSpace(input0) && input0 != "%rawInput%")
                {
                    cherryInput = input0;
                }
                else if (CPH.TryGetArg("message", out string input1) && !string.IsNullOrWhiteSpace(input1) && input1 != "%message%")
                {
                    cherryInput = input1;
                }
                else
                {
                    return false;
                }

            }

        }
        else
        {
            url = url + "/cherry-alert";

            if (CPH.TryGetArg("rawInput", out string input0) && !string.IsNullOrWhiteSpace(input0) && input0 != "%rawInput%")
            {
                cherryInput = input0;
            }
            else if (CPH.TryGetArg("message", out string input1) && !string.IsNullOrWhiteSpace(input1) && input1 != "%message%")
            {
                cherryInput = input1;
            }
            else
            {
                return false;
            }

        }

        //System.Threading.Thread.Sleep(1500);

        Task.Run(async () =>
        {
            CPH.LogError($"Message sent: {cherryInput}");
            HttpResponseMessage response = await _httpClient.GetAsync($"{url}?text={cherryInput}&username={username}&memo={memo}");

            if (response.IsSuccessStatusCode)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                CPH.SetArgument("n8nResponse", responseString);

            }

        }).Wait();

        return true;
        
    }
    
}