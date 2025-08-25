#Requires AutoHotkey >=2.0
#Include Modules\Voicemeeter\VMR.ahk
#Include Modules\Json\LightJson.ahk

;Find and read setting file
jsonString := FileRead(A_ScriptDir "\..\settings.json")
Data := LightJson.parse(jsonString)
LoadInterceptor := Data["ahk_interceptor"]
UseMouse := Data["ahk_interceptor_mouse"]
TargetDeviceVID := Number(Data["ahk_interceptor_vid"])
TargetDevicePID := Number(Data["ahk_interceptor_pid"])

;Start voicemeeter module
voicemeeter := VMR().Login()

;Switch cases based on Interception setup
cm1 := ""

if (LoadInterceptor = "true") {
    ;AutoHotInterception Setup
    Persistent
    #include Modules\AutoHotInterception\Lib\AutoHotInterception.ahk
    global AHI := AutoHotInterception()

    if (UseMouse = "true") {
        tergetDeviceId := AHI.GetMouseId(TargetDeviceVID, TargetDevicePID)

    } else {
        tergetDeviceId := AHI.GetKeyboardId(TargetDeviceVID, TargetDevicePID)

    }

    cm1 := AHI.CreateContextManager(tergetDeviceId)

    ; Start Hotkey in interceptor mode
    #HotIf cm1 !== "" && cm1.IsActive
    #Include HotkeysDef.ahk
    #HotIf

} else {
    #Include HotkeysDef.ahk
    
}
