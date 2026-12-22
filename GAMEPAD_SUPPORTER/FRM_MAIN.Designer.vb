<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_MAIN
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        NTI_TASK = New NotifyIcon(components)
        CMS_MENU = New ContextMenuStrip(components)
        TSS_01 = New ToolStripSeparator()
        TSM_SETTING = New ToolStripMenuItem()
        TSM_GAMEPAD_OVERLAY = New ToolStripMenuItem()
        TSS_02 = New ToolStripSeparator()
        TSM_CLOSE = New ToolStripMenuItem()
        TSS_03 = New ToolStripSeparator()
        TSM_EMPTY = New ToolStripMenuItem()
        TIM_EVENT = New Timer(components)
        TSM_LOG_OVERLAY = New ToolStripMenuItem()
        CMS_MENU.SuspendLayout()
        SuspendLayout()
        ' 
        ' NTI_TASK
        ' 
        NTI_TASK.ContextMenuStrip = CMS_MENU
        NTI_TASK.Visible = True
        ' 
        ' CMS_MENU
        ' 
        CMS_MENU.Font = New Font("メイリオ", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        CMS_MENU.Items.AddRange(New ToolStripItem() {TSS_01, TSM_SETTING, TSM_GAMEPAD_OVERLAY, TSM_LOG_OVERLAY, TSS_02, TSM_CLOSE, TSS_03, TSM_EMPTY})
        CMS_MENU.Name = "CMS_MENU"
        CMS_MENU.Size = New Size(185, 154)
        ' 
        ' TSS_01
        ' 
        TSS_01.Name = "TSS_01"
        TSS_01.Size = New Size(181, 6)
        ' 
        ' TSM_SETTING
        ' 
        TSM_SETTING.Name = "TSM_SETTING"
        TSM_SETTING.Size = New Size(184, 22)
        TSM_SETTING.Text = "設定"
        ' 
        ' TSM_GAMEPAD_OVERLAY
        ' 
        TSM_GAMEPAD_OVERLAY.Name = "TSM_GAMEPAD_OVERLAY"
        TSM_GAMEPAD_OVERLAY.Size = New Size(184, 22)
        TSM_GAMEPAD_OVERLAY.Text = "パッドオーバーレイ"
        ' 
        ' TSS_02
        ' 
        TSS_02.Name = "TSS_02"
        TSS_02.Size = New Size(181, 6)
        ' 
        ' TSM_CLOSE
        ' 
        TSM_CLOSE.Name = "TSM_CLOSE"
        TSM_CLOSE.Size = New Size(184, 22)
        TSM_CLOSE.Text = "終了"
        ' 
        ' TSS_03
        ' 
        TSS_03.Name = "TSS_03"
        TSS_03.Size = New Size(181, 6)
        ' 
        ' TSM_EMPTY
        ' 
        TSM_EMPTY.Name = "TSM_EMPTY"
        TSM_EMPTY.Size = New Size(184, 22)
        TSM_EMPTY.Text = "--"
        ' 
        ' TIM_EVENT
        ' 
        TIM_EVENT.Interval = 500
        ' 
        ' TSM_LOG_OVERLAY
        ' 
        TSM_LOG_OVERLAY.Name = "TSM_LOG_OVERLAY"
        TSM_LOG_OVERLAY.Size = New Size(184, 22)
        TSM_LOG_OVERLAY.Text = "動作ログ"
        ' 
        ' FRM_MAIN
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(200, 100)
        ControlBox = False
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FRM_MAIN"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        Text = "***"
        WindowState = FormWindowState.Minimized
        CMS_MENU.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents NTI_TASK As NotifyIcon
    Friend WithEvents CMS_MENU As ContextMenuStrip
    Friend WithEvents TSS_01 As ToolStripSeparator
    Friend WithEvents TSM_SETTING As ToolStripMenuItem
    Friend WithEvents TSS_02 As ToolStripSeparator
    Friend WithEvents TSM_CLOSE As ToolStripMenuItem
    Friend WithEvents TSS_03 As ToolStripSeparator
    Friend WithEvents TSM_EMPTY As ToolStripMenuItem
    Friend WithEvents TIM_EVENT As Timer
    Friend WithEvents TSM_GAMEPAD_OVERLAY As ToolStripMenuItem
    Friend WithEvents TSM_LOG_OVERLAY As ToolStripMenuItem

End Class
