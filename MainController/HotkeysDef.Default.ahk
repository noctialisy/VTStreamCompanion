; This file is only an example
; Add your keys here and rename the file to HotkeysDef before launching the script
; In future releases I will be adding an UI to set your keys so you won't have to
; change anything in here
~Numpad0::
    {
        Run "python " A_ScriptDir "\..\pythonScripts\StreamerBot_ExecuteCommand.py TwitchMarker", ,"Hide"
        return
        
    }

; Voicemeeter mute/unmute
; The number in the square brackets has to be changed to the bus you want to mute
~Numpad1::
    {
        if (voicemeeter.Bus[6].mute == true)
        {
            voicemeeter.Bus[6].mute := false
        }
        else
        {
            voicemeeter.Bus[6].mute := true
        }
        return

    }

~Numpad2::
    {
        if (voicemeeter.Bus[7].mute == true)
        {
            voicemeeter.Bus[7].mute := false
        }
        else
        {
            voicemeeter.Bus[7].mute := true
        }
        return

    }