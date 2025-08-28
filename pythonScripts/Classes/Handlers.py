import sys, os, re, json, requests, websocket
import ffmpeg, whisper, httpx
from openai import OpenAI

# Base Handler Class for default functions
class Handler:
    def load_settings_file(self):
        settings_path = os.path.dirname(__file__) + '/../../settings.json'

        try:
            with open(settings_path, 'r', encoding='utf8') as settings_file:
                self.json_settings = json.load(settings_file)

        except FileNotFoundError:
            print("Setting file not found!")
            exit(1)

# MixItUp Helper
class MixItUpHandler(Handler):
    def __init__(self):
        self.load_settings_file()
        self.api_url = self.json_settings['mixitup_api_url'] + self.json_settings['api_commands_address']
        self.get_command_list()

    def get_command_list(self):
        self.command_list = requests.get(self.api_url + '?skip=0&pageSize=1000').json()["Commands"]

    def execute_command(self, req_command: str):
        for command in self.command_list['Commands']:
            if command['Name'] == req_command:
                command_id = command['ID']

        request = {
            'Platform': 'Twitch',
            'Arguments': ''
        }
        action_result = requests.post(self.api_url + command_id, json = request)
        #print(action_result.text)

# StreamerBot Helper
class StreamBotHandler(Handler):
    def __init__(self):
        self.load_settings_file()
        self.api_url = self.json_settings['streamerbot_websocket_url']
        self.get_command_list()

    def get_command_list(self):
        self.command_list = requests.get(self.api_url + 'GetActions').json()["actions"]

    def execute_command(self, req_command: str):
        for command in self.command_list:
            if command['name'] == req_command:
                command_id = command['id']
                command_name = command['name']
                break

        request = {
            'action': {
                'id': command_id,
                'name': command_name
            },
            'args': {}
        }
        action_result = requests.post(self.api_url + 'DoAction', json = request)
        #print(action_result.text)

# OBS Helper
class OBSHandler(Handler):
    def __init__(self):
        print("Still working")

    def test():
        ws = websocket.create_connection("ws://localhost:4455")

        scene_data = {
            "request-type": "SetCurrentScene",
            "scene-name": "TestScene" 

        }

        #print(json.dumps(scene_data))
        ws.send(json.dumps(scene_data))
        ws.close()

# VtubeStudio Helper
class VtubeStudioHandler(Handler):
    def __init__(self):
        self.load_settings_file()
        self.load_settings()

    # Load default settings
    def load_settings(self):
        json_settings = self.json_settings
        self.ws_url = json_settings['vtube_studio_websocket_url']
        self.ws_token = json_settings['vtube_studio_websocket_token']
        self.plugin_name = json_settings['vtube_studio_plugin_name']
        self.plugin_developer = json_settings['vtube_studio_plugin_developer']
        self.ws = websocket.create_connection(self.ws_url)

        # Check if the WebSocket token is set
        # If not, request it from the VTube Studio API
        if not self.ws_token:
            print("VTube Studio WebSocket token is not set in settings.")
            self.auth_request()

        else:
            print("Token is present in settings.")

    # Auth the plugin
    def auth_request(self):
        data = """{
            "apiName": "VTubeStudioPublicAPI",
            "apiVersion": "1.0",
            "requestID": "SomeID",
            "messageType": "AuthenticationTokenRequest",
            "data": {
                "pluginName": \"""" + self.plugin_name + """\",
                "pluginDeveloper": \"""" + self.plugin_developer + """\"
            }
        }"""
        self.ws.send(data)
        result = self.ws.recv()
        print("Received '%s'" % result)

        result = json.loads(result)

        if result['messageType'] == 'AuthenticationTokenResponse':
            print("Authentication token received.")
            self.ws_token = result['data']['authenticationToken']

            # Update the settings.json with the new token
            with open(os.path.dirname(__file__) + '/../settings.json', 'r+', encoding='utf8') as settings_file:
                json_settings = json.load(settings_file)
                json_settings['vtube_studio_websocket_token'] = self.ws_token
                settings_file.seek(0)
                json.dump(json_settings, settings_file, indent=4)
                settings_file.truncate()

    # Attempts to run the specified hotkey
    def run_hotkey(self, req):
        data = """{
            "apiName": "VTubeStudioPublicAPI",
            "apiVersion": "1.0",
            "requestID": "SomeID",
            "messageType": "AuthenticationRequest",
            "data": {
                "pluginName": \"""" + self.plugin_name + """\",
                "pluginDeveloper": \"""" + self.plugin_developer + """\",
                "authenticationToken": \"""" + self.ws_token + """\"
            }
        }"""
        self.ws.send(data)
        auth_state = self.ws.recv()
        print(auth_state)

        # Check if the authentication was successful
        auth_state = json.loads(auth_state)
        if auth_state['data']['authenticated'] != True:
            print("Authentication failed. Running authentication request.")
            self.auth_request()

            data = """{
                "apiName": "VTubeStudioPublicAPI",
                "apiVersion": "1.0",
                "requestID": "SomeID",
                "messageType": "AuthenticationRequest",
                "data": {
                    "pluginName": \"""" + self.plugin_name + """\",
                    "pluginDeveloper": \"""" + self.plugin_developer + """\",
                    "authenticationToken": \"""" + self.ws_token + """\"
                }
            }"""
            self.ws.send(data)
            auth_state = self.ws.recv()
            print(auth_state)

        # Request all Hotkeys
        hotkey_req = """{
            "apiName": "VTubeStudioPublicAPI",
            "apiVersion": "1.0",
            "requestID": "SomeID",
            "messageType": "HotkeysInCurrentModelRequest"
            
        }"""
        self.ws.send(hotkey_req)
        hotkeys = self.ws.recv()
        hotkeys_container = json.loads(hotkeys)

        # Find the matching hotkey ID
        hotkey_id = None
        for hotkey in hotkeys_container['data']['availableHotkeys']:
            if hotkey['name'] == req:
                hotkey_id = hotkey['hotkeyID']
                break


        if hotkey_id is None:
            print(f"Hotkey '{req}' not found.")
            return
        else:
            hotkey_req = """{
                "apiName": "VTubeStudioPublicAPI",
                "apiVersion": "1.0",
                "requestID": "SomeID",
                "messageType": "HotkeyTriggerRequest",
                "data": {
                    "hotkeyID": \"""" + hotkey_id + """\",
                    "itemInstanceID": ""
                }
            }"""

        # Execute hotkey
        self.ws.send(hotkey_req)
        return self.ws.recv()

# AI Video Helper class
class AIVideoHandler(Handler):
    def __init__(self):
        self.load_settings_file()
        self.load_settings()

    # Loads the setting file
    def load_settings(self):
        self.video_path = ""
        self.json_transcript = ""
        self.extraction_path = os.path.dirname(__file__) + "/../../extractedVideoFiles/"
        self.model_path = os.path.dirname(__file__) + "/../../models/"
        self.whisper_model_name = "ggml-base.bin"
        
        settings = self.json_settings
        self.ai_audio_model = settings["ai_audio_model"].lower()
        self.ai_video = settings["ai_video"].lower()
        self.ai_video_use_remote = settings["ai_video_use_remote"].lower()
        self.ai_video_timeout_sec = int(settings["ai_video_timeout_sec"])
        self.ai_video_local_endpoint = settings["ai_video_local_endpoint"]
        self.ai_video_local_api_key = settings["ai_video_local_api_key"]
        self.ai_video_local_model = settings["ai_video_local_model"]
        self.ai_video_remote_endpoint = settings["ai_video_remote_endpoint"]
        self.ai_video_remote_api_key = settings["ai_video_remote_api_key"]
        self.ai_video_remote_model = settings["ai_video_remote_model"]
    
    # Main code
    def parse(self, video_path: str):
        video_name = os.path.basename(video_path)

        if os.path.exists(self.extraction_path + video_name.split('.')[0] + "_prep.txt"):
            with open(self.extraction_path + video_name.split('.')[0] + "_prep.txt", "r") as f:
                transcript = f.read()
                self.ai_analyze_transcript(transcript, video_name, self.extraction_path)

        else:
            if not os.path.exists(self.extraction_path):
                os.makedirs(self.extraction_path)

            if not os.path.exists(self.model_path):
                os.makedirs(self.model_path)

            if not os.path.exists(self.extraction_path + video_name.split('.')[0] + ".txt"):
                # Run FFmpeg to extract the audio
                print(f"Extracting audio from {video_name} and transcribing...")
                (
                    ffmpeg
                    .input(video_path)
                    .output(self.extraction_path + video_name.split('.')[0] + ".wav", format='wav', acodec='pcm_s16le', ac=2, ar='48000', vn=None, map='0:2')
                    .run()
                )

                # Use Whisper AI to transcribe the audio
                print("Audio extraction complete. Now transcribing with Whisper...")
                
                # Open transcript file for writing
                with open(self.extraction_path + video_name.split('.')[0] + ".txt", "w", encoding="utf-8") as f:
                    model = whisper.load_model(self.ai_audio_model, download_root=self.model_path)
                    audio = whisper.load_audio(self.extraction_path + video_name.split('.')[0] + ".wav")

                    o = sys.stdout  # Save original stdout
                    sys.stdout = f  # Redirect stdout to the file
                    whisper.transcribe(model, audio, language="en", verbose=True)
                    sys.stdout = o  # Reset stdout
                
                print("Transcription complete. Preparing transcript for analysis...")


            with open(self.extraction_path + video_name.split('.')[0] + ".txt", "r", encoding="utf-8") as f:
                transcript = f.read()
                self.prepare_transcript(transcript, video_name)

            # Check if the prep file was created successfully
            if not os.path.exists(self.extraction_path + video_name.split('.')[0] + "_prep.txt"):
                print("Transcript preparation failed. Exiting.")
                exit(1)

            with open(self.extraction_path + video_name.split('.')[0] + "_prep.txt", "r", encoding="utf-8") as f:
                transcript = f.read()
                self.ai_analyze_transcript(transcript, video_name, self.extraction_path)
                print(f"Transcript for {video_name} is available in {self.extraction_path}.")

    # Prepare the transcript for better readability
    def prepare_transcript(self, transcript: str, video_name: str):
        with open(self.extraction_path + video_name.split('.')[0] + "_prep.txt", "w", encoding="utf-8") as f:
            count = 1

            lines = transcript.split("\n")
            previous_line = ""

            for line in lines:
                # Remove the timestamp
                line = re.sub(r"\[.*\] ", '', line)

                # Check if the line is the same (remove repetitions)
                if line == previous_line or line.strip() == "":
                    continue
                else:
                    previous_line = line

                # Output the line to the file and increase the line count
                output_line = f"{count}\n{line.strip()}\n"
                f.write(output_line)
                count += 1

    # Uses AI to analyse the transcript and attempts to find moments
    def ai_analyze_transcript(self, transcript: str, video_name: str, extraction_path: str):
        result_path = extraction_path + video_name + "_result.json"
        ai_video_model = self.ai_video_local_model
        ai_video_url = self.ai_video_local_endpoint
        ai_video_key = self.ai_video_local_api_key

        if self.ai_video == "false":
            print("AI video analysis is disabled in settings. Exiting.")
            return
        
        if self.ai_video_use_remote == "true":
            print("Using OpenRouter for AI analysis.")

            result_path = extraction_path + video_name + "_result_openrouter.json"
            ai_video_model = self.ai_video_remote_model
            ai_video_url = self.ai_video_remote_endpoint
            ai_video_key = self.ai_video_remote_api_key

        prompt_template = f"""Provided to you is a transcript of a video. 
        Your task is to identify all segments that can be extracted as engaging, viral short-form content suitable for platforms like TikTok, YouTube Shorts, and Instagram Reels.
        For each segment, provide:
        1.  `start_line_number`: The line number where the moment starts (int).
        2.  `end_line_number`: The line number where the moment ends (int).
        3.  `yt_title`: A catchy, concise YouTube title for this segment (max 70 characters).
        4.  `hook`: A compelling hook for the video, describing the first 3-5 seconds to grab attention.
        5.  `description`: A brief summary of the segment's content and why it's engaging.
        6.  `platforms`: A list of specific platforms (e.g., ["TikTok", "YouTube_Shorts"]) for which this segment is best suited. Default to ["TikTok", "YouTube_Shorts", "Instagram_Reels"] if unsure.
        7.  `hashtags`: A list of relevant hashtags (e.g., ["#viral", "#funnyclips"]).

        Respond ONLY with a valid JSON object containing a single key "segments", which is a list of these segment objects. Ensure all times are in seconds. Validate durations. Make sure the JSON is well-formed.

        Example of a segment object:
        {{
        "start_line_number": 2,
        "end_line_number": 5,
        "yt_title": "Amazing Trick Shot!",
        "hook": "You won't believe what happens next!",
        "description": "A skilled performer lands an incredible trick shot that defies expectations.",
        "platforms": ["TikTok", "Instagram_Reels"],
        "hashtags": ["#trickshot", "#amazing", "#skill"]
        }}

        Here is the transcription: 
        {transcript}"""
        
        if (not os.path.exists(result_path)):
            try:
                with open(result_path, "w", encoding="utf-8") as f:
                    long_timeout_client = httpx.Client(timeout=self.ai_video_timeout_sec)
                    client = OpenAI(
                        base_url=ai_video_url,
                        api_key=ai_video_key,
                        http_client=long_timeout_client

                    )

                    completion = client.chat.completions.create(
                        model=ai_video_model,
                        messages=[
                            {"role": "system", "content": "You are a viral short-form content expert. You identify segments from video transcripts that can go viral on platforms like TikTok, YouTube Shorts, and Instagram Reels. The JSON should have a single top-level key 'segments' which is a list of segment objects. Do not add any explanatory text before or after the JSON object."},
                            {"role": "user", "content": prompt_template}
                        ]
                    )

                    f.write(completion.choices[0].message.content)

            except Exception as e:
                print("There was an unexpected error runing the AI request.")
                print(e)

                os.remove(result_path)
