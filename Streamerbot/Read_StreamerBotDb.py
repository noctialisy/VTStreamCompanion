# This script reads a Json DB following the structure of ./Data/userSavedData_example.json

import os, argparse, json, datetime

#Requires an imput path
parser = argparse.ArgumentParser(description="")
parser.add_argument("path", type=str, help="The path of the json db file to read.")

args = parser.parse_args()
streamerbot_data_path = args.path

def convert(value):
    if value == 0:
        return 0
    else:
        return datetime.datetime.strptime(value, "%A, %B %d, %Y %H:%M:%S").timestamp()

with open(streamerbot_data_path, "r", encoding="utf-8") as db_file:
    db_data = json.load(db_file)
    time_watch_sort = []
    last_seen_sort = []
    excluded_users = [
        "hinansetsu",
        "streamelements",
        "soundalerts",
        "kofistreambot"
    ]

    # Sort db by time watched
    time_watch_sort = sorted(db_data, key=lambda k: k['totalWatchTime'], reverse=True)
    last_seen_sort = sorted(db_data, key=lambda k: convert(k['lastActiveDate']), reverse=True)

    list_to_print = last_seen_sort

    for item in list_to_print:
        if item["type"] == "Youtube":
            continue

        if item["name"] in excluded_users:
            continue

        print(item["name"] + " | time: " + str(item["lastWatchTime"]) + " | last seen: " + str(item["lastActiveDate"]))