Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Threading
Public Class CLS_APP_LOGGER
    ' 画面と自動連動するリスト（起動～これまでの全ログを保持）
    Public Shared ReadOnly Property Logs As New ObservableCollection(Of String)

    ' UIスレッドのDispatcherを保持する変数
    Private ReadOnly _dispatcher As System.Windows.Threading.Dispatcher

    Public Sub New()
        ' インスタンス生成時（メイン画面のUIスレッド）のDispatcherを記憶する
        _dispatcher = Dispatcher.CurrentDispatcher
    End Sub

    ' 特定のログ追記メソッド（このメソッド経由でのみ追加する）
    Public Sub ADD_LOG(STR_MESSAGE As String)

        Dim cleanMessage As String = If(STR_MESSAGE, String.Empty) _
        .Replace(vbCrLf, " ") _
        .Replace(vbCr, " ") _
        .Replace(vbLf, " ")

        Dim formatted As String = $"[{DateTime.Now:HH:mm:ss.fff}] {cleanMessage}"

        ' 記憶しておいたUIスレッドのDispatcherを使って安全に追加する
        If _dispatcher IsNot Nothing AndAlso Not _dispatcher.CheckAccess() Then
            _dispatcher.Invoke(Sub()
                                   Logs.Add(formatted)
                               End Sub)
        Else
            Logs.Add(formatted)
        End If
    End Sub
End Class
