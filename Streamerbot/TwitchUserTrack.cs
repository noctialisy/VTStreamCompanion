// This script logs some basic user tracking to a file during streams
// Author: Noctialisy - All rights reserved
// Last Update: 2026-12-24

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Streamer.bot.Plugin.Interface;

public class CPHInline
{
    public string currentDate;
    public string currentStreamDate;
    public string currentStream;
    public string streamDataFile;
    public string userDataFile;
    public int currentViewers;
    public List<string> streamData;
    public List<List<string>> userInfos;
    public List<Dictionary<string, object>> presentUsers;
    public string userPlatform;
    public string currencyName;
    public int newUserSoulCoinValue;
    public Boolean isLive;
    public List<UserCustomData> userSavedData;
    public UserCustomData userData;

    /*
    * Class for UserData
    */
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

    public void Init()
    {
        currentDate = DateTime.Now.ToString("F");
        currentStreamDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        currentStream = DateTime.Now.ToString("yyyy-MM-dd");
        streamDataFile = "personalFiles/streamData" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
        userDataFile = "personalFiles/userSavedData.json";
        currentViewers = 0;
        streamData = [];
        userInfos = [];
        presentUsers = [];
        userPlatform = "Twitch"; // To change between Twitch and Youtube just replace the string here
        currencyName = "SoulCoin";
        newUserSoulCoinValue = 0;
        userSavedData = new List<UserCustomData>();
        userData = null;
        isLive = false;
        
    }

    public void Dispose()
    {
        currentDate = DateTime.Now.ToString("F");
        currentStreamDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        currentStream = DateTime.Now.ToString("yyyy-MM-dd");
        streamDataFile = "personalFiles/streamData" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
        userDataFile = "personalFiles/userSavedData.json";
        currentViewers = 0;
        streamData = [];
        userInfos = [];
        presentUsers = [];
        userPlatform = "Twitch"; // To change between Twitch and Youtube just replace the string here
        currencyName = "SoulCoin";
        newUserSoulCoinValue = 0;
        userSavedData = new List<UserCustomData>();
        userData = null;
        isLive = false;
        
    }

    public bool ReadUserDB()
    {
        // Read the JSON file database
        using (StreamReader reader = new StreamReader(userDataFile))
        {
            string jsonContent = reader.ReadToEnd();

            // Deserialize the JSON content into a list of user information
            userSavedData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserCustomData>>(jsonContent);

        }

        return true;
    }

    public bool PersistUserDB()
    {
        // Serialize the updated user data back to JSON
        string updatedJsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(userSavedData, Newtonsoft.Json.Formatting.Indented);
        using (StreamWriter writer = new StreamWriter(userDataFile))
        {
            writer.Write(updatedJsonContent);

        }

        return true;
    }
    
    public bool GetCurrentUsers()
    {
        userInfos = [];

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

        return true;

    }

    public bool CollectStreamData()
    {
        CPH.LogInfo($"--------------------- Collecting stream data ---------------------");

        foreach (var user in presentUsers)
        {
            string tmpUserName = user["userName"] as string;

            if (tmpUserName != "CherryFire" && tmpUserName != "hinansetsu" && tmpUserName != "streamelements" && tmpUserName != "soundalerts" && tmpUserName != "kofistreambot")
            {
                currentViewers++;
                
            }

        }

        string trackingData = currentViewers + "," + currentStreamDate + ";";
        streamData.Add(trackingData);
        string[] tmpStreamData = streamData.ToArray();
        File.AppendAllLines(streamDataFile, tmpStreamData);

        CPH.LogInfo($"--------------------- End Collection ---------------------");

        return true;

    }

    public UserCustomData GetUserInfo(string userId, string userName, string userType = "Twitch")
    {
        UserCustomData userDataTmp = userSavedData.Find(u => u.id == userId && u.type == userType);

        // If the user is not found, create a new entry
        if (userDataTmp is null)
        {
            CPH.LogInfo("userData is null");
            userDataTmp = new UserCustomData
            {
                id = userId,
                name = userName,
                type = userType,
                lastActiveDate = currentDate,
                lastWatchDate = currentStream,
                lastWatchTime = 0,
                totalWatchTime = 0,
                currencyName = currencyName,
                currentCurrencyValue = 0
            };
            userSavedData.Add(userDataTmp);
            
        }

        return userDataTmp;

    }

    public bool AddUserSoulCoins(string userId, string platform = "Twitch")
    {
        string userSoulCoins = "0";
        int botSoulCoins = 0;

        // Get user SoulCoin
        if (platform.ToLower() == "twitch")
        {
            userSoulCoins = CPH.GetTwitchUserVarById<string>(userId, currencyName, true);
        }
        else if (platform.ToLower() == "youtube")
        {
            userSoulCoins = CPH.GetYouTubeUserVarById<string>(userId, currencyName, true);
        }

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
            if (platform.ToLower() == "twitch")
            {
                CPH.SetTwitchUserVarById(userId, currencyName, newUserSoulCoinValue.ToString(), true);
            }
            else if (platform.ToLower() == "youtube")
            {
                CPH.SetYouTubeUserVarById(userId, currencyName, newUserSoulCoinValue.ToString(), true);
            }

        }

        return true;

    }

    public bool UpdateUserInfo()
    {
        // Read the User DB file first to get the info
        ReadUserDB();

        foreach (List<string> user in userInfos)
        {
            string foundUserId = user[0];
            string foundUserDisplayName = user[1];
            string foundUserName = user[2];
            string foundUserType = user[3];

            // Log the user info
            CPH.LogInfo($"Processing user: {foundUserName} (ID: {foundUserId}, Platform: {foundUserType})");

            // Find the user data in the local DB
            userData = GetUserInfo(foundUserId, foundUserName, foundUserType);
            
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

                // Confirm last watch time with soulcoins
                int timeInCoins = (int)Math.Round(userData.currentCurrencyValue / 10.0);
                if (timeInCoins > userData.totalWatchTime)
                {
                    userData.totalWatchTime = timeInCoins;
                    
                }
                
            }

            // Update existing user data
            userData.lastActiveDate = currentDate;
            userData.currentCurrencyValue += 10;

            AddUserSoulCoins(foundUserId, foundUserType);

        }

        PersistUserDB();

        return true;

    }

    public bool GetUserWatchTime()
    {
        ReadUserDB();
        if (CPH.TryGetArg("userId", out string userId))
        {
            if (CPH.TryGetArg("userName", out string userName))
            {
                userData = GetUserInfo(userId, userName, "Twitch");
                int watchTime = (int)Math.Round(userData.currentCurrencyValue / 10.0);
                DateTime startDate = DateTime.Now;
                DateTime endDate = startDate.AddMinutes(watchTime);

                TimeSpan span = endDate.Subtract(startDate);
                CPH.SendMessage($"User: {userName} watchtime is: {span.Days} days, {span.Hours} hours, {span.Minutes} minutes and {span.Seconds} seconds.");
                //CPH.LogError($"User: {userName} watchtime is: {span.Days} days, {span.Hours} hours, {span.Minutes} minutes and {span.Seconds} seconds.");

                return true;
                
            }
            
        }


        return false;
    }
    
	public bool Execute()
    {
        CPH.TryGetArg("isLive", out isLive);

        // Handles Watch Time
        if (CPH.TryGetArg("triggerName", out string triggerName))
        {
            if (triggerName == "Command Triggered")
            {
                if (CPH.TryGetArg("command", out string inputCommand))
                {
                    if (inputCommand == "!watchtime")
                    {
                        GetUserWatchTime();
                        //CPH.SendMessage("Function is coming in a future expansion.", true, false);
                        
                    }

                }

                return true;
                
            }
            
        }

        // Track stream analytics
        if (isLive)
        {
            CPH.LogInfo($"--------------------- Started {userPlatform} User Presence Check ---------------------");
            GetCurrentUsers();
            CollectStreamData();

            if (userInfos.Count > 0)
            {
                UpdateUserInfo();

            }

            CPH.LogInfo($"--------------------- Finished {userPlatform} User Presence Check ---------------------");

        }

        return true;
        
    }

}
