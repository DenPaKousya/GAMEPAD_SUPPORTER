Imports System.ComponentModel
Imports System.Threading

Public Class FRM_MAIN

#Region "列挙定数"
    Private Enum ENM_EVENTS_CONTENT
        CHECK_ENVIRONMENT = 1
        VIEW_OVERLAY_GAMEPAD
        VIEW_OVERLAY_LOG
        SHOW_SETTING
        CLOSE
    End Enum
#End Region

#Region "変数"
    Private BLN_DO_EVENTS As Boolean = False

    Private _cts As CancellationTokenSource ' 監視ループ停止用のトークン
#End Region

#Region "初期化・終了処理"
    Private Sub SUB_CTRL_NEW_INIT()
        Call FUNC_INIT()

        Me.Icon = My.Resources.ICON_APPLICATION
        Me.NTI_TASK.Icon = My.Resources.ICON_APPLICATION

    End Sub

    Private Sub SUB_CTRL_VIEW_INIT()
        Call SUB_START_TIMER()

        Call StartGamepadPolling()
    End Sub

    Private Sub SUB_CTRL_VALUE_INIT()

    End Sub
    Private Sub SUB_CTRL_VIEW_FIN()
        Call SUB_STOP_TIMER()
        If _cts IsNot Nothing Then
            _cts.Cancel()
        End If
    End Sub

    Private Sub SUB_CTRL_DISPOSED_FIN() '画面破棄時の追記処理(Dispose時)

        Call FUNC_FINAL()
    End Sub

#End Region

#Region ""
    Private Sub StartGamepadPolling()
        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token

        Task.Run(Sub()
                     Dim prevState As New SRT_STATE_GAME_PAD()
                     Dim currState As New SRT_STATE_GAME_PAD()
                     Dim sw As New Stopwatch()
                     Const TargetIntervalMs As Integer = 16 ' 約60FPS

                     While Not token.IsCancellationRequested
                         sw.Restart()

                         ' ※MOD_XINPUTから最新状態を取得する処理（関数名は実装に合わせて調整してください）
                         If FUNC_CHECK_GAME_PAD_STATE() Then
                             currState = FUNC_GET_GAME_PAD_STATE()
                             ' 離された瞬間（True → False）のボタンだけを抽出
                             Dim released As SRT_STATE_GAME_PAD = FUNC_GET_RELEASED_STATE(prevState, currState)

                             ' --- トリガー判定（離した瞬間に1回だけ実行される） ---
                             If currState.RightTrigger And released.A Then
                                 Call FUNC_SEND_KEYS_MASK(TARGET_PROCESS(1), ENM_SEND_VK.VK_1, ENM_MASK_KEYS.NONE)
                                 APPLICATION_OPERATION_LOG.ADD_LOG("Send [1]")
                             End If

                             If currState.LeftTrigger And released.A Then
                                 Call FUNC_SEND_KEYS_MASK(TARGET_PROCESS(1), ENM_SEND_VK.VK_1, ENM_MASK_KEYS.CTRL)
                                 APPLICATION_OPERATION_LOG.ADD_LOG("Send [Ctrl + 1]")
                             End If

                             ' 現在の状態を「前回の状態」として保存（構造体なので値コピーされる）
                             prevState = currState
                         Else
                             ' コントローラー切断時は前回状態をリセット
                             prevState = New SRT_STATE_GAME_PAD()
                         End If

                         Dim sleepTime As Integer = TargetIntervalMs - CInt(sw.ElapsedMilliseconds)
                         If sleepTime > 0 Then Thread.Sleep(sleepTime)
                     End While
                 End Sub, token)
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
    Private Sub SUB_EVENT(ByVal ENM_CONTENT As ENM_EVENTS_CONTENT)

        If BLN_DO_EVENTS Then
            Exit Sub
        End If
        BLN_DO_EVENTS = True
        Call Application.DoEvents()

        Select Case ENM_CONTENT
            Case ENM_EVENTS_CONTENT.CHECK_ENVIRONMENT
                Call SUB_CHECK_ENVIRONMENT()
            Case ENM_EVENTS_CONTENT.SHOW_SETTING
                Call SUB_SETTING()
            Case ENM_EVENTS_CONTENT.VIEW_OVERLAY_GAMEPAD
                Call SUB_VIEW_OVERLAY_GAMEPAD()
            Case ENM_EVENTS_CONTENT.VIEW_OVERLAY_LOG
                Call SUB_VIEW_OVERLAY_LOG()
            Case ENM_EVENTS_CONTENT.CLOSE
                Call SUB_CLOSE()
        End Select

        Call Application.DoEvents()
        BLN_DO_EVENTS = False
    End Sub

    Private Sub SUB_CHECK_ENVIRONMENT()
        Dim PRC_CHECK As Process()
        PRC_CHECK = FUNC_GET_PROCESS(APPLICATION_CONFIG.PROCESS.NAME)

        Dim INT_VID As Integer
        INT_VID = FUNC_GET_GAME_PAD_KIND_VENDOR_ID(APPLICATION_CONFIG.GAMEPAD.KIND)
        Dim INT_PID As Integer
        INT_PID = FUNC_GET_GAME_PAD_KIND_PRODUCT_ID(APPLICATION_CONFIG.GAMEPAD.KIND)
        USE_GAMEPAD = FUNC_GET_TARGET_FROM_VPID(INT_VID, INT_PID)

        Call SUB_VIEW_NOTIFY(PRC_CHECK)
        If FUNC_CHECK_PROCESS(TARGET_PROCESS, PRC_CHECK) Then
            Call APPLICATION_OPERATION_LOG.ADD_LOG(FUNC_GET_MESSAGE_PROCESS_DISCOVERY(PRC_CHECK))
            TARGET_PROCESS = PRC_CHECK
        End If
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

    Private Sub SUB_VIEW_OVERLAY_GAMEPAD()
        Dim VIEW_OVERLAY As New WPF_GAMEPAD_OVERLAY()
        Call VIEW_OVERLAY.Show()
    End Sub

    Private _viewOverlay As WPF_LOG_OVERLAY = Nothing

    Private Sub SUB_VIEW_OVERLAY_LOG()
        If _viewOverlay IsNot Nothing AndAlso _viewOverlay.IsLoaded Then
            _viewOverlay.Close()
            _viewOverlay = Nothing
            Exit Sub
        End If

        ' 閉じていた場合は新しく生成して表示する
        _viewOverlay = New WPF_LOG_OVERLAY(APPLICATION_OPERATION_LOG)

        ' ウィンドウ内の「✕」ボタンや Alt+F4 で閉じられたときにも変数を Nothing に戻す
        AddHandler _viewOverlay.Closed, Sub(s, e)
                                            _viewOverlay = Nothing
                                        End Sub

        _viewOverlay.Show()
    End Sub

    Private Sub SUB_CLOSE()
        NTI_TASK.Visible = False
        Call Me.Close()
    End Sub

#End Region

#Region "画面表示系"
    Private Sub SUB_VIEW_NOTIFY(ByRef PRC_PROCESS As Process())
        Dim STR_TEXT As String
        STR_TEXT = FUNC_GET_MESSAGE_PROCESS_DISCOVERY(PRC_PROCESS)

        NTI_TASK.Text = STR_TEXT
    End Sub

    Private Function FUNC_GET_MESSAGE_PROCESS_DISCOVERY(ByRef PRC_PROCESS As Process()) As String
        Dim STR_RET As String
        STR_RET = ""

        If (PRC_PROCESS.Length - 1) <= 0 Then
            STR_RET &= "対象のプロセスが見つかりません。"
            STR_RET &= "(" & APPLICATION_CONFIG.PROCESS.NAME & ")"
        Else
            STR_RET &= "プロセス"
            STR_RET &= "(" & APPLICATION_CONFIG.PROCESS.NAME & ")"
            STR_RET &= "が見つかりました。" & System.Environment.NewLine
            For i = 1 To (PRC_PROCESS.Length - 1)
                STR_RET &= If(i = 1, "", ",") & PRC_PROCESS(i).Id
            Next
        End If

        Return STR_RET
    End Function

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
        Call SUB_EVENT(ENM_EVENTS_CONTENT.SHOW_SETTING)
    End Sub

    Private Sub TSM_GAMEPAD_OVERLAY_Click(sender As Object, e As EventArgs) Handles TSM_GAMEPAD_OVERLAY.Click
        Call SUB_EVENT(ENM_EVENTS_CONTENT.VIEW_OVERLAY_GAMEPAD)
    End Sub

    Private Sub TSM_LOG_OVERLAY_Click(sender As Object, e As EventArgs) Handles TSM_LOG_OVERLAY.Click
        Call SUB_EVENT(ENM_EVENTS_CONTENT.VIEW_OVERLAY_LOG)
    End Sub

    Private Sub TSM_CLOSE_Click(sender As Object, e As EventArgs) Handles TSM_CLOSE.Click
        Call SUB_EVENT(ENM_EVENTS_CONTENT.CLOSE)
    End Sub

#End Region

#Region "イベント-タイマーチック"
    Private Sub TIM_EVENT_Tick(sender As Object, e As EventArgs) Handles TIM_EVENT.Tick
        Call SUB_EVENT(ENM_EVENTS_CONTENT.CHECK_ENVIRONMENT)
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
