
Module MOD_RAW_INPUT

    Public Function FUNC_GET_TARGET_FROM_VPID(ByVal INT_VID As Integer, ByVal INT_PID As Integer) As Linearstar.Windows.RawInput.RawInputDevice
        Dim RID_ALL() As Linearstar.Windows.RawInput.RawInputDevice
        RID_ALL = Linearstar.Windows.RawInput.RawInputDevice.GetDevices
        For Each d In RID_ALL
            Dim INT_VID_CHECK As Integer
            INT_VID_CHECK = FUNC_GET_VENDOR_ID(d)

            Dim INT_PID_CHECK As Integer
            INT_PID_CHECK = FUNC_GET_PRODUCT_ID(d)

            If Not (INT_VID_CHECK = INT_VID) Then
                Continue For
            End If

            If Not (INT_PID_CHECK = INT_PID) Then
                Continue For
            End If
            If Not (d.UsageAndPage = Linearstar.Windows.RawInput.HidUsageAndPage.Keyboard) Then
                Continue For
            End If

            Return d
        Next

        Return Nothing
    End Function

    Private Function FUNC_GET_VENDOR_ID(ByRef RID_DEVICE As Linearstar.Windows.RawInput.RawInputDevice) As Integer
        Dim INT_RET As Integer

        Try
            INT_RET = RID_DEVICE.VendorId
        Catch ex As Exception
            Return 0
        End Try

        Return INT_RET
    End Function

    Private Function FUNC_GET_PRODUCT_ID(ByRef RID_DEVICE As Linearstar.Windows.RawInput.RawInputDevice) As Integer
        Dim INT_RET As Integer

        Try
            INT_RET = RID_DEVICE.ProductId
        Catch ex As Exception
            Return 0
        End Try

        Return INT_RET
    End Function
End Module
