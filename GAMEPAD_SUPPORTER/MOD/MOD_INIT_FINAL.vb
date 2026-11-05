Module MOD_INIT_FINAL
    Public Function FUNC_INIT()

        ReDim TARGET_PROCESS(0) 'プロセスをクリア
        APPLICATION_CONFIG = FUNC_GET_CONFIG()

        Return True
    End Function

    Public Function FUNC_FINAL()

        ReDim TARGET_PROCESS(0) 'プロセスをクリア

        Return True
    End Function

End Module
