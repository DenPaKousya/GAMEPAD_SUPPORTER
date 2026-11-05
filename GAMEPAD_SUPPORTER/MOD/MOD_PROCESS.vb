Module MOD_PROCESS

    Public Function FUNC_GET_PROCESS(ByVal STR_PROCESS_NAME As String) As Process()
        Dim SRT_RET() As Process
        ReDim SRT_RET(0)
        For Each p In Process.GetProcesses()
            If (p.MainWindowHandle = IntPtr.Zero) Then
                Continue For
            End If

            If (p.ProcessName = STR_PROCESS_NAME) Then
                Dim INT_INDEX As Integer
                INT_INDEX = SRT_RET.Length
                ReDim Preserve SRT_RET(INT_INDEX)
                SRT_RET(INT_INDEX) = p
            End If
        Next

        Return SRT_RET
    End Function

End Module
