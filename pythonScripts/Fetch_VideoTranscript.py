# This script handles the extraction and analysis of video transcripts using AI models.

import sys, os, re, json, requests
import ffmpeg, whisper, httpx
from openai import OpenAI

video_path = ""
json_transcript = ""
extraction_path = os.path.dirname(__file__) + "/../ExtractedVideoFiles/"
model_path = os.path.dirname(__file__) + "/../Models/"
whisper_model_name = "ggml-base.bin"

# Tries to open and load the settings file
try:
    with open(os.path.dirname(__file__) + "/../settings.json", "r") as f:
        settings = json.load(f)
        ai_audio_model = settings["ai_audio_model"].lower()
        ai_video = settings["ai_video"].lower()
        ai_video_use_remote = settings["ai_video_use_remote"].lower()

        ai_video_timeout_sec = int(settings["ai_video_timeout_sec"])

        ai_video_local_endpoint = settings["ai_video_local_endpoint"]
        ai_video_local_api_key = settings["ai_video_local_api_key"]
        ai_video_local_model = settings["ai_video_local_model"]

        ai_video_remote_endpoint = settings["ai_video_remote_endpoint"]
        ai_video_remote_api_key = settings["ai_video_remote_api_key"]
        ai_video_remote_model = settings["ai_video_remote_model"]

except FileExistsError:
    print("Error loading settings.")
    exit(1)

except FileNotFoundError:
    print("Settings file not found.")
    exit(1)

def prepare_transcript(transcript: str, video_name: str):
    # Prepares transcript better readability
    with open(extraction_path + video_name.split('.')[0] + "_prep.txt", "w", encoding="utf-8") as f:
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


def ai_analyze_transcript(transcript: str, video_name: str, extraction_path: str = extraction_path):
    debug = False
    openrouter = False

    if ai_video == "false":
        print("AI video analysis is disabled in settings. Exiting.")
        return
    
    if ai_video_use_remote == "true":
        openrouter = True
        print("Using OpenRouter for AI analysis.")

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

    # Pick AI Execution Method
    if openrouter:
        # If OpenRouter is enabled
        if (not os.path.exists(extraction_path + video_name + "_result_openrouter.json")):

            with open(extraction_path + video_name + "_result_openrouter.json", "w", encoding="utf-8") as f:

                client = OpenAI(
                    base_url=ai_video_remote_endpoint,
                    api_key=ai_video_remote_api_key,

                )

                completion = client.chat.completions.create(
                    model=ai_video_remote_model,
                    messages=[
                        {"role": "system", "content": "You are a viral short-form content expert. You identify segments from video transcripts that can go viral on platforms like TikTok, YouTube Shorts, and Instagram Reels. The JSON should have a single top-level key 'segments' which is a list of segment objects. Do not add any explanatory text before or after the JSON object."},
                        {"role": "user", "content": prompt_template}
                    ]
                )

                f.write(completion.choices[0].message.content)

    else: 
        # If LLM Studio / Msty is running
        if requests.get(f"{ai_video_local_endpoint}/models").status_code == 200 and (not os.path.exists(extraction_path + video_name + "_result.json")):

                try:
                    with open(extraction_path + video_name + "_result.json", "w", encoding="utf-8") as f:

                        long_timeout_client = httpx.Client(timeout=ai_video_timeout_sec) # Set client timeout to 2h

                        client = OpenAI(
                            base_url=ai_video_local_endpoint,
                            api_key=ai_video_local_api_key,
                            http_client=long_timeout_client

                        )

                        completion = client.chat.completions.create(
                            model=ai_video_local_model,
                            messages=[
                                {"role": "system", "content": "You are a viral short-form content expert. You identify segments from video transcripts that can go viral on platforms like TikTok, YouTube Shorts, and Instagram Reels. The JSON should have a single top-level key 'segments' which is a list of segment objects. Do not add any explanatory text before or after the JSON object."},
                                {"role": "user", "content": prompt_template}
                            ]
                        )

                        if debug:
                            completion = requests.post(f"{ai_video_local_endpoint}/v1/chat/completions", json={
                                "model": ai_video_local_model,
                                "messages": [
                                    {"role": "system", "content": "You are a viral short-form content expert. You identify segments from video transcripts that can go viral on platforms like TikTok, YouTube Shorts, and Instagram Reels. The JSON should have a single top-level key 'segments' which is a list of segment objects. Do not add any explanatory text before or after the JSON object."},
                                    {"role": "user", "content": prompt_template}
                                ]
                            })

                        f.write(completion.choices[0].message.content)

                except Exception as e:
                    print("There was an unexpected error runing the AI request.")
                    print(e)

                    os.remove(extraction_path + video_name + "_result.json")



if len(sys.argv) > 1:
    video_path = sys.argv[1]
    video_name = os.path.basename(video_path)

    if os.path.exists(extraction_path + video_name.split('.')[0] + "_prep.txt"):
        with open(extraction_path + video_name.split('.')[0] + "_prep.txt", "r") as f:
            transcript = f.read()
            ai_analyze_transcript(transcript, video_name, extraction_path)

    else:
        if not os.path.exists(extraction_path):
            os.makedirs(extraction_path)

        if not os.path.exists(model_path):
            os.makedirs(model_path)

        if not os.path.exists(extraction_path + video_name.split('.')[0] + ".txt"):
            # Run FFmpeg to extract the audio
            print(f"Extracting audio from {video_name} and transcribing...")
            (
                ffmpeg
                .input(video_path)
                .output(extraction_path + video_name.split('.')[0] + ".wav", format='wav', acodec='pcm_s16le', ac=2, ar='48000', vn=None, map='0:2')
                .run()
            )

            # Use Whisper AI to transcribe the audio
            print("Audio extraction complete. Now transcribing with Whisper...")
            
            # Open transcript file for writing
            with open(extraction_path + video_name.split('.')[0] + ".txt", "w", encoding="utf-8") as f:
                model = whisper.load_model(ai_audio_model, download_root=model_path)
                audio = whisper.load_audio(extraction_path + video_name.split('.')[0] + ".wav")

                o = sys.stdout  # Save original stdout
                sys.stdout = f  # Redirect stdout to the file
                result = whisper.transcribe(model, audio, language="en", verbose=True)
                sys.stdout = o  # Reset stdout
            
            print("Transcription complete. Preparing transcript for analysis...")


        with open(extraction_path + video_name.split('.')[0] + ".txt", "r", encoding="utf-8") as f:
            transcript = f.read()
            prepare_transcript(transcript, video_name)

        # Check if the prep file was created successfully
        if not os.path.exists(extraction_path + video_name.split('.')[0] + "_prep.txt"):
            print("Transcript preparation failed. Exiting.")
            exit(1)

        with open(extraction_path + video_name.split('.')[0] + "_prep.txt", "r", encoding="utf-8") as f:
            transcript = f.read()
            ai_analyze_transcript(transcript, video_name, extraction_path)
            print(f"Transcript for {video_name} is available in {extraction_path}.")

else:
    print("Usage: python Fetch_VideoTranscript.py <video_path>")
    exit(1)
