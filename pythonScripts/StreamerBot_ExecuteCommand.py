import sys
import Classes.Handlers

# Must have at least one argument besides the script name
if len(sys.argv) <= 1:
    print('No command specified.')
    exit(1)

else:
    streambot_helper = Classes.Handlers.StreamBotHandler()
    streambot_helper.execute_command(sys.argv[1])