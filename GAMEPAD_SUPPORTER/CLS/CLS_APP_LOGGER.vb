Imports System.Collections.ObjectModel
Imports System.Windows
Public Class CLS_APP_LOGGER
    ' 画面と自動連動するリスト（起動～これまでの全ログを保持）
    Public Shared ReadOnly Property Logs As New ObservableCollection(Of String)

    ' 特定のログ追記メソッド（このメソッド経由でのみ追加する）
    Public Sub ADD_LOG(STR_MESSAGE As String)

        Dim cleanMessage As String = If(STR_MESSAGE, String.Empty) _
        .Replace(vbCrLf, " ") _
        .Replace(vbCr, " ") _
        .Replace(vbLf, " ")

        Dim formatted As String = $"[{DateTime.Now:HH:mm:ss.fff}] {cleanMessage}"

        ' UIスレッドから安全に追加するための処理
        If Application.Current IsNot Nothing AndAlso Application.Current.Dispatcher IsNot Nothing Then
            Application.Current.Dispatcher.Invoke(Sub()
                                                      Logs.Add(formatted)
                                                  End Sub)
        Else
            Logs.Add(formatted)
        End If
    End Sub
End Class
