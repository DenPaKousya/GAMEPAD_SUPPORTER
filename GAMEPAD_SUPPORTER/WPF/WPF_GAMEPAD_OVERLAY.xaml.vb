Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Forms.AxHost
Imports System.Windows.Media

Public Class WPF_GAMEPAD_OVERLAY

    Private ReadOnly ActiveBrush As New System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(&HDD, &H0, &HC8, &HFF)) ' 押下時：明るいシアン
    Private ReadOnly NormalBrush As New System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(&H88, &H33, &H33, &H33)) ' 通常時：半透明グレー
    Private _timer As System.Windows.Threading.DispatcherTimer

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

        ' 約60fps (16ms間隔) で入力監視
        _timer = New System.Windows.Threading.DispatcherTimer With {.Interval = TimeSpan.FromMilliseconds(16)}
        AddHandler _timer.Tick, AddressOf UpdateControllerState
        _timer.Start()
    End Sub

    ' ウィンドウのどこをドラッグしても移動可能にする
    Private Sub Window_MouseLeftButtonDown(sender As Object, e As System.Windows.Input.MouseButtonEventArgs)
        If e.ButtonState = System.Windows.Input.MouseButtonState.Pressed Then
            Me.DragMove()
        End If
    End Sub

    ' 状態更新
    Private Sub UpdateControllerState(sender As Object, e As EventArgs)

        If Not FUNC_CHECK_GAME_PAD_STATE() Then
            Exit Sub
        End If
        Dim SRT_GET As SRT_STATE_GAME_PAD
        SRT_GET = FUNC_GET_GAME_PAD_STATE()

        ' 各UIパーツの色を更新
        With SRT_GET
            SetButtonState(BtnA, .A)
            SetButtonState(BtnB, .B)
            SetButtonState(BtnX, .X)
            SetButtonState(BtnY, .Y)

            SetButtonState(BtnUp, .DPadUp)
            SetButtonState(BtnDown, .DPadDown)
            SetButtonState(BtnLeft, .DPadLeft)
            SetButtonState(BtnRight, .DPadRight)

            SetButtonState(BtnLB, .LeftShoulder)
            SetButtonState(BtnRB, .RightShoulder)
            SetButtonState(BtnL3, .LeftThumb)
            SetButtonState(BtnR3, .RightThumb)

            SetButtonState(BtnStart, .Start)
            SetButtonState(BtnBack, .Back)

            SetButtonState(BtnLT, .LeftTrigger)
            SetButtonState(BtnRT, .RightTrigger)
        End With

    End Sub

    Private Sub SetButtonState(target As Border, isPressed As Boolean)
        target.Background = If(isPressed, ActiveBrush, NormalBrush)
    End Sub

    Private Sub ChkTransparent_Changed(sender As Object, e As RoutedEventArgs)
        If MainBorder Is Nothing Then Return

        If ChkTransparent.IsChecked = True Then
            MainBorder.Background = Brushes.Transparent
            MainBorder.BorderBrush = Brushes.Transparent
        Else
            MainBorder.Background = New SolidColorBrush(Color.FromArgb(&H99, &H14, &H14, &H14))
            MainBorder.BorderBrush = New SolidColorBrush(Color.FromArgb(&H66, &HFF, &HFF, &HFF))
        End If
    End Sub

    ' ✕ボタンクリック
    Private Sub CloseButton_Click(sender As Object, e As RoutedEventArgs)
        Me.Close()
    End Sub

    ' ウィンドウが閉じられたときにタイマーも確実に停止する
    Protected Overrides Sub OnClosed(e As EventArgs)
        If _timer IsNot Nothing Then
            _timer.Stop()
        End If
        MyBase.OnClosed(e)
    End Sub

End Class
