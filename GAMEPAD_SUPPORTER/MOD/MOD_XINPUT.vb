Imports System.Runtime.InteropServices
Public Module MOD_XINPUT

#Region "ライブラリインポート"
    <DllImport("xinput1_4.dll")>
    Private Function XInputGetState(dwUserIndex As Integer, ByRef pState As XINPUT_STATE) As Integer
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Private Structure XINPUT_STATE
        Public dwPacketNumber As UInteger
        Public Gamepad As XINPUT_GAMEPAD
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure XINPUT_GAMEPAD
        Public wButtons As UShort
        Public bLeftTrigger As Byte
        Public bRightTrigger As Byte
        Public sThumbLX As Short
        Public sThumbLY As Short
        Public sThumbRX As Short
        Public sThumbRY As Short
    End Structure

    ' ボタン定数（ビットマスク）
    <Flags>
    Private Enum GamepadButtons As UShort
        DPadUp = &H1
        DPadDown = &H2
        DPadLeft = &H4
        DPadRight = &H8
        Start = &H10
        Back = &H20
        LeftThumb = &H40
        RightThumb = &H80
        LeftShoulder = &H100
        RightShoulder = &H200
        A = &H1000
        B = &H2000
        X = &H4000
        Y = &H8000
    End Enum

#End Region

#Region "外部・構造体"
    Public Structure SRT_STATE_GAME_PAD
        Public DPadUp As Boolean
        Public DPadDown As Boolean
        Public DPadLeft As Boolean
        Public DPadRight As Boolean
        Public Start As Boolean
        Public Back As Boolean
        Public LeftThumb As Boolean
        Public RightThumb As Boolean
        Public LeftShoulder As Boolean
        Public RightShoulder As Boolean
        Public LeftTrigger As Boolean
        Public RightTrigger As Boolean
        Public A As Boolean
        Public B As Boolean
        Public X As Boolean
        Public Y As Boolean
    End Structure
#End Region

#Region "外部・変数"
#End Region

#Region "内部・変数"
    Private STR_LAST_ERROR As String
    Private INT_USE As Integer = 0 ' 0～3
    Private SRT_STATE As SRT_STATE_GAME_PAD
#End Region

    Public Function FUNC_INIT_XPINT(ByVal INT_INDEX_GAME_PAD As Integer) As Boolean
        STR_LAST_ERROR = ""
        Call SUB_INIT_STATE(SRT_STATE)

        INT_USE = INT_INDEX_GAME_PAD

        Dim INT_RET As Integer
        Dim state As New XINPUT_STATE()
        INT_RET = XInputGetState(INT_USE, state)
        If Not (INT_RET = 0) Then
            STR_LAST_ERROR = "Error" & ":" & "XInputGetState"
            Return False
        End If
        Return True
    End Function

    Private Sub SUB_INIT_STATE(ByRef SRT_DATA As SRT_STATE_GAME_PAD)

        With SRT_DATA
            .DPadUp = False
            .DPadDown = False
            .DPadLeft = False
            .DPadRight = False
            .Start = False
            .Back = False
            .LeftThumb = False
            .RightThumb = False
            .LeftShoulder = False
            .RightShoulder = False
            .LeftTrigger = False
            .RightTrigger = False
            .A = False
            .B = False
            .X = False
            .Y = False
        End With

    End Sub

    Public Function FUNC_GET_LAST_ERROR_STRING() As String
        Return STR_LAST_ERROR
    End Function

    Public Function FUNC_GET_GAME_PAD_STATE() As SRT_STATE_GAME_PAD
        Return SRT_STATE
    End Function

    Public Function FUNC_CHECK_GAME_PAD_STATE() As Boolean
        Call SUB_INIT_STATE(SRT_STATE)

        Dim INT_RET As Integer
        Dim state As New XINPUT_STATE()
        INT_RET = XInputGetState(INT_USE, state)
        If Not (INT_RET = 0) Then
            STR_LAST_ERROR = "Error" & ":" & "XInputGetState"
            Return False
        End If

        'トリガー
        Const CST_TRIGGER_THRESHOLD As Byte = 128
        With SRT_STATE
            .LeftTrigger = (state.Gamepad.bLeftTrigger > CST_TRIGGER_THRESHOLD)
            .RightTrigger = (state.Gamepad.bRightTrigger > CST_TRIGGER_THRESHOLD)
        End With

        'ボタン
        Dim GBT_BUTTONS As GamepadButtons
        GBT_BUTTONS = CType(state.Gamepad.wButtons, GamepadButtons)
        With SRT_STATE
            .DPadUp = GBT_BUTTONS.HasFlag(GamepadButtons.DPadUp)
            .DPadDown = GBT_BUTTONS.HasFlag(GamepadButtons.DPadDown)
            .DPadLeft = GBT_BUTTONS.HasFlag(GamepadButtons.DPadLeft)
            .DPadRight = GBT_BUTTONS.HasFlag(GamepadButtons.DPadRight)
            .Start = GBT_BUTTONS.HasFlag(GamepadButtons.Start)
            .Back = GBT_BUTTONS.HasFlag(GamepadButtons.Back)
            .LeftThumb = GBT_BUTTONS.HasFlag(GamepadButtons.LeftThumb)
            .RightThumb = GBT_BUTTONS.HasFlag(GamepadButtons.RightThumb)
            .LeftShoulder = GBT_BUTTONS.HasFlag(GamepadButtons.LeftShoulder)
            .RightShoulder = GBT_BUTTONS.HasFlag(GamepadButtons.RightShoulder)
            .A = GBT_BUTTONS.HasFlag(GamepadButtons.A)
            .B = GBT_BUTTONS.HasFlag(GamepadButtons.B)
            .X = GBT_BUTTONS.HasFlag(GamepadButtons.X)
            .Y = GBT_BUTTONS.HasFlag(GamepadButtons.Y)
        End With

        Return True
    End Function

    Public Function FUNC_GET_RELEASED_STATE(ByVal prevState As SRT_STATE_GAME_PAD, ByVal currState As SRT_STATE_GAME_PAD) As SRT_STATE_GAME_PAD
        Dim released As New SRT_STATE_GAME_PAD()

        released.DPadUp = prevState.DPadUp AndAlso Not currState.DPadUp
        released.DPadDown = prevState.DPadDown AndAlso Not currState.DPadDown
        released.DPadLeft = prevState.DPadLeft AndAlso Not currState.DPadLeft
        released.DPadRight = prevState.DPadRight AndAlso Not currState.DPadRight

        released.Start = prevState.Start AndAlso Not currState.Start
        released.Back = prevState.Back AndAlso Not currState.Back

        released.LeftThumb = prevState.LeftThumb AndAlso Not currState.LeftThumb
        released.RightThumb = prevState.RightThumb AndAlso Not currState.RightThumb

        released.LeftShoulder = prevState.LeftShoulder AndAlso Not currState.LeftShoulder
        released.RightShoulder = prevState.RightShoulder AndAlso Not currState.RightShoulder

        released.LeftTrigger = prevState.LeftTrigger AndAlso Not currState.LeftTrigger
        released.RightTrigger = prevState.RightTrigger AndAlso Not currState.RightTrigger

        released.A = prevState.A AndAlso Not currState.A
        released.B = prevState.B AndAlso Not currState.B
        released.X = prevState.X AndAlso Not currState.X
        released.Y = prevState.Y AndAlso Not currState.Y

        Return released
    End Function

End Module
