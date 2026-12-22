Imports System.Collections.Specialized
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media

Public Class WPF_LOG_OVERLAY
    Private ReadOnly _logger As CLS_APP_LOGGER

    Public Sub New(logger As CLS_APP_LOGGER)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

        ' Nullチェック（安全対策）
        If logger Is Nothing Then Throw New ArgumentNullException(NameOf(logger))

        _logger = logger

        ' 1. 受け取ったインスタンスのログリストを紐づけ
        LogListBox.ItemsSource = _logger.Logs

        ' 2. 初回表示時に一番下までスクロール
        ScrollToBottom()

        ' 3. ログ追加時の自動スクロールイベントを登録
        AddHandler _logger.Logs.CollectionChanged, AddressOf OnLogsChanged

    End Sub

    Private Sub OnLogsChanged(sender As Object, e As NotifyCollectionChangedEventArgs)
        If e.Action = NotifyCollectionChangedAction.Add Then
            ScrollToBottom()
        End If
    End Sub

    Private Sub ScrollToBottom()
        If LogListBox.Items.Count > 0 Then
            LogListBox.ScrollIntoView(LogListBox.Items(LogListBox.Items.Count - 1))
        End If
    End Sub

    ' ドラッグ移動
    Private Sub Window_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
        If e.ButtonState = MouseButtonState.Pressed Then Me.DragMove()
    End Sub

    Private Sub ChkTransparent_Changed(sender As Object, e As RoutedEventArgs)
        If MainBorder Is Nothing OrElse LogListBox Is Nothing Then Return

        If ChkTransparent.IsChecked = True Then
            ' 【完全透過モード】背景・枠線を Transparent にすると、文字とコントロール以外の余白がクリック透過になる
            MainBorder.Background = Brushes.Transparent
            MainBorder.BorderBrush = Brushes.Transparent
            LogListBox.Background = Brushes.Transparent
            LogListBox.BorderBrush = Brushes.Transparent
        Else
            ' 【半透明モード】背景を戻すと、ウィンドウ全体でドラッグ移動やリサイズがしやすくなる
            MainBorder.Background = New SolidColorBrush(Color.FromArgb(&HB0, &H10, &H10, &H10))
            MainBorder.BorderBrush = New SolidColorBrush(Color.FromArgb(&H66, &HFF, &HFF, &HFF))
            LogListBox.Background = New SolidColorBrush(Color.FromArgb(&H44, &H0, &H0, &H0))
            LogListBox.BorderBrush = New SolidColorBrush(Color.FromArgb(&H33, &HFF, &HFF, &HFF))
        End If
    End Sub

    ' 閉じるボタン（ウィンドウを閉じても AppLogger.Logs の中身は消えない）
    Private Sub CloseButton_Click(sender As Object, e As RoutedEventArgs)
        Call Me.Close()
    End Sub

    Private Sub WPF_LOG_OVERLAY_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        RemoveHandler CLS_APP_LOGGER.Logs.CollectionChanged, AddressOf OnLogsChanged
        Me.Close()
    End Sub


End Class
