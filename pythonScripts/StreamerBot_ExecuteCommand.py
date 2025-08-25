import sys, json, requests

# Enable / Disable debug logging
debug = False

# Read arguments passed to the script
arguments = sys.argv

if debug:
    print(arguments)

# Read settings.json to find bots paths and commands (doesn't do anything if the file is not found)
with open('./../settings.json', 'r', encoding='utf8') as settings_file:
    json_settings = json.load(settings_file)
    api_url = json_settings['streamerbot_websocket_url']

    if debug:
        print(api_url)

    # Must have at least one argument besides the script name
    if len(arguments) <= 1:
        print('No command specified.')
        print('')
        exit()

    else:
        command_list = requests.get(api_url + 'GetActions').json()["actions"]
        #print(command_list)

        for command in command_list:
            if command['name'] == arguments[1]:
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
        action_result = requests.post(api_url + 'DoAction', json = request)

        print(action_result.text)
        