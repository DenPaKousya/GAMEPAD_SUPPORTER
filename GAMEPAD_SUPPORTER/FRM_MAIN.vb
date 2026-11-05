Imports System.ComponentModel

Public Class FRM_MAIN

#Region "変数"
    Private BLN_DO_EVENTS As Boolean = False
#End Region

#Region "初期化・終了処理"
    Private Sub SUB_CTRL_NEW_INIT()
        Call FUNC_INIT()

        Me.Icon = My.Resources.ICON_APPLICATION
        Me.NTI_TASK.Icon = My.Resources.ICON_APPLICATION

    End Sub

    Private Sub SUB_CTRL_VIEW_INIT()
        Call SUB_START_TIMER()
    End Sub

    Private Sub SUB_CTRL_VALUE_INIT()

    End Sub
    Private Sub SUB_CTRL_VIEW_FIN()
        Call SUB_STOP_TIMER()
    End Sub

    Private Sub SUB_CTRL_DISPOSED_FIN() '画面破棄時の追記処理(Dispose時)

        Call FUNC_FINAL()
    End Sub

#End Region

#Region "タイマー"
    Friend Sub SUB_START_TIMER()
        Call Application.DoEvents()
        TIM_EVENT.Enabled = True
        Call Application.DoEvents()
    End Sub

    Friend Sub SUB_STOP_TIMER()
        Call Application.DoEvents()
        TIM_EVENT.Enabled = False
        Call Application.DoEvents()
    End Sub
#End Region

#Region "実行処理群"
    Private Sub SUB_EVENT()

        If BLN_DO_EVENTS Then
            Exit Sub
        End If
        BLN_DO_EVENTS = True
        Call Application.DoEvents()

        TARGET_PROCESS = FUNC_GET_PROCESS(APPLICATION_CONFIG.PROCESS.NAME)

        Dim INT_VID As Integer
        INT_VID = FUNC_GET_GAME_PAD_KIND_VENDOR_ID(APPLICATION_CONFIG.GAMEPAD.KIND)
        Dim INT_PID As Integer
        INT_PID = FUNC_GET_GAME_PAD_KIND_PRODUCT_ID(APPLICATION_CONFIG.GAMEPAD.KIND)
        USE_GAMEPAD = FUNC_GET_TARGET_FROM_VPID(INT_VID, INT_PID)

        Call SUB_VIEW_NOTIFY()

        Call Application.DoEvents()
        BLN_DO_EVENTS = False
    End Sub

    Private Sub SUB_HIDE()
        If Not Me.Visible Then
            Exit Sub
        End If

        Call Me.Hide()
        Me.Visible = False
        Call Application.DoEvents()
    End Sub

    Private Sub SUB_SETTING()
        Dim STR_MESSAGE As String
        STR_MESSAGE = ""
        With APPLICATION_CONFIG.PROCESS
            STR_MESSAGE &= "PROCESS_NAME:" & .NAME & System.Environment.NewLine
        End With
        With APPLICATION_CONFIG.GAMEPAD
            STR_MESSAGE &= "GAMEPAD_XINPUT_ID:" & .XINPUT_ID & System.Environment.NewLine
            STR_MESSAGE &= "GAMEPAD_KIND:" & .KIND & "-" & FUNC_GET_GAME_PAD_KIND_NAME(.KIND) & System.Environment.NewLine
        End With

        Call MessageBox.Show(STR_MESSAGE)
    End Sub

    Private Sub SUB_CLOSE()
        NTI_TASK.Visible = False
        Call Me.Close()
    End Sub

#End Region

#Region "画面表示系"
    Private Sub SUB_VIEW_NOTIFY()
        Dim STR_TEXT As String
        STR_TEXT = ""
        If (TARGET_PROCESS.Length - 1) <= 0 Then
            STR_TEXT &= "対象のプロセスが見つかりません。"
            STR_TEXT &= "(" & APPLICATION_CONFIG.PROCESS.NAME & ")"
        Else
            STR_TEXT &= "プロセス"
            STR_TEXT &= "(" & APPLICATION_CONFIG.PROCESS.NAME & ")"
            STR_TEXT &= "が見つかりました。" & System.Environment.NewLine
            For i = 1 To (TARGET_PROCESS.Length - 1)
                STR_TEXT &= If(i = 1, "", ",") & TARGET_PROCESS(i).Id
            Next
        End If

        NTI_TASK.Text = STR_TEXT
    End Sub
#End Region

#Region "NEW"
    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        Call SUB_CTRL_NEW_INIT()
    End Sub

#End Region

#Region "イベント-メニュークリック"
    Private Sub TSM_SETTING_Click(sender As Object, e As EventArgs) Handles TSM_SETTING.Click
        Call SUB_SETTING()
    End Sub

    Private Sub TSM_CLOSE_Click(sender As Object, e As EventArgs) Handles TSM_CLOSE.Click
        Call SUB_CLOSE()
    End Sub

#End Region

#Region "イベント-タイマーチック"
    Private Sub TIM_EVENT_Tick(sender As Object, e As EventArgs) Handles TIM_EVENT.Tick
        Call SUB_EVENT()
    End Sub

#End Region

    Private Sub FRM_MAIN_Load(sender As Object, e As EventArgs) Handles Me.Load
        Call SUB_CTRL_VIEW_INIT()
        Call SUB_CTRL_VALUE_INIT()
    End Sub

    Private Sub FRM_MAIN_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Call SUB_HIDE()
    End Sub

    Private Sub FRM_MAIN_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub FRM_MAIN_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Call SUB_CTRL_VIEW_FIN()
    End Sub

    Private Sub FRM_MAIN_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        Call SUB_CTRL_DISPOSED_FIN()
    End Sub

End Class
