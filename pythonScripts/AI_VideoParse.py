import sys
import Classes.Handlers

if len(sys.argv) > 1:
    video_parser_ai = Classes.Handlers.AIVideoHandler()
    video_parser_ai.parse(sys.argv[1])

else:
    print("Usage: python Fetch_VideoTranscript.py <video_path>")
    exit(1)
