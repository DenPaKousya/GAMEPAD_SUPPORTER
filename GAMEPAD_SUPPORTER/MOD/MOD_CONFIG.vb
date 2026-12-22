Imports GAMEPAD_SUPPORTER.My

Module MOD_CONFIG

    Public Structure SRT_CONFIG
        Public PROCESS As SRT_CONFIG_PROCESS
        Public GAMEPAD As SRT_CONFIG_GAMEPAD
    End Structure

    Public Structure SRT_CONFIG_PROCESS
        Public NAME As String 'ffxiv_dx11,chrome,notepad,Hidemaru
    End Structure

    Public Structure SRT_CONFIG_GAMEPAD
        Public XINPUT_ID As Integer
        Public KIND As Integer
    End Structure

    Public Function FUNC_GET_CONFIG() As SRT_CONFIG
        Dim SRT_RET As SRT_CONFIG
        With SRT_RET.PROCESS
            .NAME = My.Settings.PROCESS_NAME
        End With

        With SRT_RET.GAMEPAD
            .XINPUT_ID = My.Settings.GAMEPAD_XINPUT_ID
            .KIND = My.Settings.GAMEPAD_KIND
        End With

        Return SRT_RET
    End Function
End Module
