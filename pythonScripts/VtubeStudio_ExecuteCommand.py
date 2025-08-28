import sys
import Classes.Handlers

# Must have at least one argument besides the script name
if len(sys.argv) <= 1:
    print('No command specified.')
    print('')
    exit()

else:
    vtubestudio_helper = Classes.Handlers.VtubeStudioHandler()
    result = vtubestudio_helper.run_hotkey(sys.argv[1])
    #print(result)

