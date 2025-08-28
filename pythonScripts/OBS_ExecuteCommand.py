import sys
import Classes.Handlers

# Enable / Disable debug logging
debug = False

# Read arguments passed to the script
arguments = sys.argv

if debug:
    print(arguments)

# Still intesting mode
obs_handler = Classes.Handlers.OBSHandler()
obs_handler.test()