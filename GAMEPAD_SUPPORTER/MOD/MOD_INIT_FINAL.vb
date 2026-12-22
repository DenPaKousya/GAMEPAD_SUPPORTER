Module MOD_INIT_FINAL
    Public Function FUNC_INIT()
        APPLICATION_OPERATION_LOG = New CLS_APP_LOGGER

        ReDim TARGET_PROCESS(0) 'プロセスをクリア
        APPLICATION_CONFIG = FUNC_GET_CONFIG()
        Call APPLICATION_OPERATION_LOG.ADD_LOG("設定ファイル読み込み。完了。")

        Return True
    End Function

    Public Function FUNC_FINAL()

        ReDim TARGET_PROCESS(0) 'プロセスをクリア

        Return True
    End Function

End Module
