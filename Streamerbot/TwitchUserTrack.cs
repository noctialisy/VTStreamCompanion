using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Streamer.bot.Plugin.Interface;

public class CPHInline
{
	public class UserCustomData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string lastActiveDate { get; set; }
        public string lastWatchDate { get; set; }
        public int lastWatchTime { get; set; }
        public int totalWatchTime { get; set; }
        public string currencyName { get; set; }
        public int currentCurrencyValue { get; set; }
    }
    
	public bool Execute()
    {
        // This script logs some basic user tracking to a file during streams
        string currentDate = DateTime.Now.ToString("F");
        string currentStreamDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string currentStream = DateTime.Now.ToString("yyyy-MM-dd");
        string streamDataFile = "personalFiles/streamData" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
        string userDataFile = "personalFiles/userSavedData.json";
        int currentViewers = 0;
        List<string> streamData = [];
        List<List<string>> userInfos = [];
        List<Dictionary<string, object>> presentUsers = [];
        // To change between Twitch and Youtube just replace the string here
        string userPlatform = "Twitch";
        string currencyName = "SoulCoin";
        int newUserSoulCoinValue = 0;
        Boolean isLive = false;

        CPH.TryGetArg("isLive", out isLive);
        CPH.LogInfo($"--------------------- Started {userPlatform} User Presence Check ---------------------");

        // Get current users ASAP
        if (CPH.TryGetArg("users", out presentUsers))
        {
            foreach (var user in presentUsers)
            {
                // Print a string with the user info
                CPH.LogInfo($"Found user: {user["userName"]} (ID: {user["id"]}, Platform: {userPlatform})");

                // Add user to userInfo array
                userInfos.Add([user["id"] as string, user["display"] as string, user["userName"] as string, userPlatform]);

            }

        }

        // Tack stream analytics
        if (isLive)
        {
            CPH.LogInfo($"--------------------- Collecting stream data ---------------------");

            foreach (var user in presentUsers)
            {
                string tmpUserName = user["userName"] as string;

                if (tmpUserName != "hinansetsu" && tmpUserName != "streamelements" && tmpUserName != "soundalerts" && tmpUserName != "kofistreambot")
                {
                    currentViewers++;
                }

            }

            string trackingData = currentViewers + "," + currentStreamDate + ";";
            streamData.Add(trackingData);
            string[] tmpStreamData = streamData.ToArray();
            File.AppendAllLines(streamDataFile, tmpStreamData);

            CPH.LogInfo($"--------------------- End Collection ---------------------");

        }

        if (userInfos.Count > 0)
        {
            List<UserCustomData> userSavedData = new List<UserCustomData>();
            UserCustomData userData = null;

            // Read the JSON file database
            using (StreamReader reader = new StreamReader(userDataFile))
            {
                string jsonContent = reader.ReadToEnd();

                // Deserialize the JSON content into a list of user information
                userSavedData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserCustomData>>(jsonContent);

            }

            foreach (List<string> user in userInfos)
            {
                string foundUserId = user[0];
                string foundUserDisplayName = user[1];
                string foundUserName = user[2];
                string foundUserType = user[3];

                // Log the user info
                CPH.LogInfo($"Processing user: {foundUserName} (ID: {foundUserId}, Platform: {foundUserType})");

                // Find the user data in the local DB
                userData = userSavedData.Find(u => u.id == foundUserId && u.type == foundUserType);

                // If the user is not found, create a new entry
                if (userData is null)
                {
                    CPH.LogInfo("userData is null");
                    userData = new UserCustomData
                    {
                        id = foundUserId,
                        name = foundUserName,
                        type = foundUserType,
                        lastActiveDate = currentDate,
                        lastWatchDate = currentStream,
                        lastWatchTime = 0,
                        totalWatchTime = 0,
                        currencyName = currencyName,
                        currentCurrencyValue = 0
                    };
                    userSavedData.Add(userData);

                }

                // Update last stream time if live
                if (isLive)
                {
                    // If it is a new day reset last stream time counter
                    if (userData.lastWatchDate is null || userData.lastWatchDate != currentStream)
                    {
                        userData.lastWatchTime = 0;

                    }

                    // Update the watched minutes
                    userData.lastWatchDate = currentStream;
                    userData.lastWatchTime += 1;
                    userData.totalWatchTime += 1;

                }

                // Update existing user data
                userData.lastActiveDate = currentDate;
                userData.currentCurrencyValue += 10;

                // Update SoulCoins in bot
                // User is watching on Twitch
                if (foundUserType.ToLower() == "twitch")
                {
                    // Get user SoulCoin
                    string userSoulCoins = CPH.GetTwitchUserVarById<string>(foundUserId, currencyName, true);
                    int botSoulCoins = 0;

                    if (int.TryParse(userSoulCoins, out botSoulCoins))
                    {
                        if (botSoulCoins == 0)
                        {
                            botSoulCoins = userData.currentCurrencyValue;

                        }
                        else if (botSoulCoins >= userData.currentCurrencyValue)
                        {
                            userData.currentCurrencyValue = botSoulCoins;

                        }

                        // Update user SoulCoin
                        newUserSoulCoinValue = botSoulCoins + 10;
                        userData.currentCurrencyValue = newUserSoulCoinValue;
                        CPH.SetTwitchUserVarById(foundUserId, currencyName, newUserSoulCoinValue.ToString(), true);

                    }

                }
                // User is watching on Youtube
                else if (foundUserType.ToLower() == "youtube")
                {
                    // Get user SoulCoin
                    string userSoulCoins = CPH.GetYouTubeUserVarById<string>(foundUserId, currencyName, true);
                    int botSoulCoins = 0;

                    if (int.TryParse(userSoulCoins, out botSoulCoins))
                    {
                        if (botSoulCoins == 0)
                        {
                            botSoulCoins = userData.currentCurrencyValue;

                        }
                        else if (botSoulCoins != userData.currentCurrencyValue)
                        {
                            userData.currentCurrencyValue = botSoulCoins;

                        }

                        // Update user SoulCoin
                        newUserSoulCoinValue = botSoulCoins + 10;
                        userData.currentCurrencyValue = newUserSoulCoinValue;
                        CPH.SetYouTubeUserVarById(foundUserId, currencyName, newUserSoulCoinValue.ToString(), true);

                    }

                }

            }


            // Serialize the updated user data back to JSON
            string updatedJsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(userSavedData, Newtonsoft.Json.Formatting.Indented);
            using (StreamWriter writer = new StreamWriter(userDataFile))
            {
                writer.Write(updatedJsonContent);

            }

        }

        CPH.LogInfo($"--------------------- Finished {userPlatform} User Presence Check ---------------------");

        return true;
        
    }
}
