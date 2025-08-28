import sys
import Classes.Handlers

# Must have at least one argument besides the script name
if len(sys.argv) <= 1:
    print('No command specified.')
    print('')
    exit()

else:
    mixitup_handler = Classes.Handlers.MixItUpHandler()
    mixitup_handler.execute_command(sys.argv[1])