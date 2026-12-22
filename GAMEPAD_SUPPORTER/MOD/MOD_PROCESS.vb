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

    Public Function FUNC_CHECK_PROCESS(ByRef PRC_CURRENT As Process(), ByRef PRC_CHECK As Process()) As Boolean

        If Not (PRC_CURRENT.Length = PRC_CHECK.Length) Then
            Return True
        End If

        For i = 1 To (PRC_CURRENT.Length - 1)
            If Not (PRC_CURRENT(i).Id = PRC_CHECK(i).Id) Then
                Return True
            End If
        Next

        Return False
    End Function
End Module
