// Simple Giveaway support code
// Author: Noctialisy - 2026-12-24 - All rights reserved
// Last Update: 2026-12-24
//
// --- Global Variables used ---
// GiveawayInfoMessage: Message to announce and such
// GiveawayList: Comma separated user list for the giveaway entries
// 
// --- Commands Tracked ---
// !giveaway
// !give_entries
// !give_enter
// !give_remove
// !give_clear
// !give_pickwinner

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Streamer.bot.Plugin.Interface;

public class CPHInline
{
    // Main Variables
    public string currentGiveawayInfoMessage;
    public string giveawayList;

    public void Init()
    {
        currentGiveawayInfoMessage = CPH.GetGlobalVar<string>("GiveawayInfoMessage", true);
        giveawayList = CPH.GetGlobalVar<string>("GiveawayList", true);
        
    }
    
    public bool Execute()
    {
        // Main logic for the giveaway
        if (CPH.TryGetArg("triggerName", out string triggerName))
        {
            CPH.SetGlobalVar("Test", triggerName, true);

            if (triggerName == "Command Triggered")
            {
                if (CPH.TryGetArg("command", out string inputCommand))
                {
                    if (inputCommand == "!giveaway")
                    {
                        // Print Giveaway message
                        CPH.SendMessage(currentGiveawayInfoMessage, true, false);

                    }
                    else if (inputCommand == "!give_enter")
                    {
                        AddUser();

                    }
                    else if (inputCommand.Contains("give_remove"))
                    {
                        RemoveUser();
                        
                    }
                    else if (inputCommand == "!give_entries")
                    {
                        ListEntries();

                    }
                    else if (inputCommand == "!give_clear")
                    {
                        ClearGiveaway();

                    }
                    else if (inputCommand == "!give_pickwinner")
                    {
                        PickGiveawayWinner();
                        // Maybe reset logic here

                    }
                    
                }
                
            }
            else if (triggerName == "Timed Action")
            {
                if (CPH.TryGetArg("timerName", out string inputTimerName))
                {
                    if (inputTimerName == "")
                    {
                        // Logic when triggered by timed event
                        CPH.SendMessage(currentGiveawayInfoMessage, true, false);

                    }
                    
                }
                
            }
            
        }

        return true;
        
    }
    
    public bool AddUser()
    {
        // Logic for the user entering the giveaway
        // Check userName first
        if (CPH.TryGetArg("userName", out string userName))
        {
            // Check if the user is not in the giveaway list
            if (!giveawayList.Contains(userName) || giveawayList == "X")
            {
                // Add user
                if (giveawayList == "X")
                {
                    giveawayList = userName;

                }
                else
                {
                    giveawayList = giveawayList + "," + userName;

                }

                CPH.SetGlobalVar("GiveawayList", giveawayList, true);
                CPH.SendMessage($"User: {userName} entered the giveaway!", true, false);

            }
            else
            {
                CPH.SendMessage($"User: {userName} is already in the giveaway.", true, false);
                
            }

        }
        else
        {
            return false;

        }

        return true;

    }

    public bool RemoveUser()
    {
        // Logic to remove a user from the giveaway
        if (CPH.TryGetArg("input0", out string removeUserName))
        {
            if (giveawayList.Contains(removeUserName))
            {
                giveawayList = giveawayList.Replace("," + removeUserName, "");
                CPH.SetGlobalVar("GiveawayList", giveawayList, true);
                CPH.SendMessage($"User: {removeUserName} removed from the giveaway.", true, false);
                
            }
            else
            {
                CPH.SendMessage($"User: {removeUserName} not in the giveaway.", true, false);
                
            }
            
        }
        else
        {
            return false;

        }

        return true;

    }

    public bool ListEntries()
    {
        // Logic for display the user entries
        if (giveawayList != "X")
        {
            CPH.SendMessage($"Current giveaway entries are: {giveawayList}", true, false);

        }
        else
        {
            CPH.SendMessage("Nobody in the giveaway yet", true, false);

        }

        return true;

    }

	public bool ClearGiveaway()
    {
        // Logic to clear the giveaway entries
        CPH.SetGlobalVar("GiveawayList", "X", true);
        CPH.SendMessage("Giveaway entries cleared", true, false);

        return true;

    }
    
    public bool PickGiveawayWinner()
    {
        // Logic for the winner selection
        Random rnd = new Random();

        CPH.SendMessage("And the winner of the giveaway winner is... ", true, false);
        List<string> giveawayEntriesList = new List<string>(giveawayList.Split(','));
        int totalEntries = giveawayEntriesList.Count;
        int extractedWinner = rnd.Next(totalEntries+1);
        string extractedWinnerName = giveawayEntriesList[extractedWinner];
        CPH.SendMessage($"Let's all congratulate to: {extractedWinnerName} for winning the giveaway!! Weeeee", true, false);

        return true;

    }

}
