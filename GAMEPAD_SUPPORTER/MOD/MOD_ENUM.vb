Module MOD_ENUM
    Public Enum ENM_GAMEPAD_KIND
        LEADJOY_SABER_PLUS = 1
        SCUF_OMEGA
    End Enum


    Public Function FUNC_GET_GAME_PAD_KIND_NAME(ByVal ENM_KIND As ENM_GAMEPAD_KIND) As String
        Dim STR_RET As String
        STR_RET = ""

        Select Case ENM_KIND
            Case ENM_GAMEPAD_KIND.LEADJOY_SABER_PLUS
                STR_RET = "Leadjoy Saber Plus"
            Case ENM_GAMEPAD_KIND.SCUF_OMEGA
                STR_RET = "SCUF Omega"
            Case Else
                STR_RET = "Unknwon GamePad"
        End Select

        Return STR_RET
    End Function

    Public Function FUNC_GET_GAME_PAD_KIND_VENDOR_ID(ByVal ENM_KIND As ENM_GAMEPAD_KIND) As Integer
        Dim INT_RET As String
        INT_RET = ""

        Select Case ENM_KIND
            Case ENM_GAMEPAD_KIND.LEADJOY_SABER_PLUS
                INT_RET = 16689
            Case ENM_GAMEPAD_KIND.SCUF_OMEGA
                INT_RET = 6940
            Case Else
                INT_RET = 0
        End Select

        Return INT_RET
    End Function

    Public Function FUNC_GET_GAME_PAD_KIND_PRODUCT_ID(ByVal ENM_KIND As ENM_GAMEPAD_KIND) As Integer
        Dim INT_RET As String
        INT_RET = ""

        Select Case ENM_KIND
            Case ENM_GAMEPAD_KIND.LEADJOY_SABER_PLUS
                INT_RET = 13593
            Case ENM_GAMEPAD_KIND.SCUF_OMEGA
                INT_RET = 14890
            Case Else
                INT_RET = 0
        End Select

        Return INT_RET
    End Function

End Module
