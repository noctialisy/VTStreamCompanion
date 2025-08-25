import sys, subprocess

# Def Main
def main():
    python = "./venv/Scripts/python.exe"
    pip = "./venv/Scripts/pip.exe"

    commands = sys.argv

    if len(commands) <= 1:
        print('No command specified.')
        print('')

    else:
        for command in commands:
            if command == "activate_venv":
                subprocess.run('./venv/Scripts/Activate.ps1')

            if command == "prepare_venv":
                subprocess.run('python -m venv ./venv')

            if command == "pip_upgrade":
                subprocess.run(python + ' -m pip install --upgrade pip')

            if command == "install_requirements":
                subprocess.run(python + ' -m pip install --upgrade pip')
                subprocess.run(pip + ' install -r ./requirements.txt')

main()