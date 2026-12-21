// It is suggested to use this script with the N8N Platform

using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Streamer.bot.Plugin.Interface;
using Twitch.Common.Models.Api;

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
        // Main Execution
        string cherryInput = "";
        string cherryType = "reward";
        string url = "https://example.com";
        string memo = "0";
        string username = "noctialisy";
        int delay = 0;

        // Check trigger type
        if (CPH.TryGetArg("triggerName", out string triggerName))
        {
            // Fetch inputs if there are any
            if (CPH.TryGetArg("rawInput", out string input0) && !string.IsNullOrWhiteSpace(input0) && input0 != "%rawInput%")
            {
                cherryInput = input0;
            }
            else if (CPH.TryGetArg("message", out string input1) && !string.IsNullOrWhiteSpace(input1) && input1 != "%message%")
            {
                cherryInput = input1;
            }

            // Check trigger type
            if (triggerName == "Chat Message") // Is a normal message
            {
                delay = 0;
                cherryType = "message";

                // Actions that Cherry will handle from Chat
                if (Regex.IsMatch(cherryInput, @".*[C|c]herry.*"))
                {
                    if (Regex.IsMatch(cherryInput, @".*clip that.*"))
                    {
                        CPH.TryGetArg("isLive", out Boolean isLive);

                        // Create OBS Marker in recording
                        // Requires hybrid MP4
                        if (CPH.ObsIsRecording())
                        {
                            CPH.ObsCreateRecordChapter("P.Mark"); 
                            
                        }

                        // Do clipping
                        if (isLive)
                        {
                            CPH.CreateStreamMarker("P.Mark");
                            ClipData clip = CPH.CreateClip("Clipped Moment!!", 60);
                            string clipCreatorName = clip.CreatorName;
                            string clipUrl = clip.Url;
                            string clipGameId = clip.GameId;

                            CPH.SendMessage(clipUrl, true, false);
                            
                        }

                        return true;
                        
                    }

                    return true;
                    
                }
                else
                {
                    return true;
                }


            }
            else if (triggerName == "Cheer" || triggerName.Contains("ubscription")) // Alerts
            {
                delay = 2500;
                cherryType = "trigger";

            }
            else if (triggerName == "Reward Redemption")
            {
                delay = 2500;
                cherryType = "reward";

                // Fetch and checks rewards
                if (CPH.TryGetArg("rewardName", out string rewardName))
                {
                    cherryType = "reward";

                    if (rewardName == "Cherry Ask AI") 
                    {
                        if (!CPH.TryGetArg("rawInput", out cherryInput)) return false;
                        if (!CPH.TryGetArg("userName", out username)) return false;
                        memo = "1";

                    }
                    else if (rewardName == "Fox Blessings")
                    {
                        if (!CPH.TryGetArg("userName", out username)) return false;
                        if (!CPH.TryGetArg("userId", out string userId)) return false;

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

                        // Fix username
                        if (username == "MJValentino_")
                        {
                            username = "MJ";
                        }
                        else if (username == "etherealeleth")
                        {
                            username = "Eleth";

                        }
                        else if (username == "thatguyalexier")
                        {
                            username = "Alex";

                        }
                        else if (username == "ichigotaisho")
                        {
                            username = "Ichii";
                        }
                        
                        cherryInput = $"Greet the twitch user {username} and thank them for praying at noctialisy's shrine.";
                        string outputMessage = $"{username} just prayed at the temple and received one good soul. They have prayed a total of {newUserAttendance} times.";
                        CPH.SendMessage(outputMessage, true, true);

                    }

                }

            }

        }

        System.Threading.Thread.Sleep(delay);

        // Execute the request
        Task.Run(async () =>
        {
            CPH.LogError($"Message sent: {cherryInput}");
            HttpResponseMessage response = await _httpClient.GetAsync($"{url}?text={cherryInput}&username={username}&type={cherryType}&memo={memo}");

            if (response.IsSuccessStatusCode)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                CPH.SetArgument("n8nResponse", responseString);
                //CPH.SetGlobalVar("Test1", responseString, true);

                // If the type is a message reply, write the message to the chat
                if (cherryType == "message")
                {
                    CPH.SendMessage(responseString, true, false);

                }

            }

        }).Wait();

        // End
        return true;
        
    }
    
}