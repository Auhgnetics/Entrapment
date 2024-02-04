<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.gMenu = New System.Windows.Forms.MenuStrip()
        Me.g_System = New System.Windows.Forms.ToolStripMenuItem()
        Me.g_Reset = New System.Windows.Forms.ToolStripMenuItem()
        Me.g_Close = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConfigureToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.g_Fullscreen = New System.Windows.Forms.ToolStripMenuItem()
        Me.gMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'gMenu
        '
        Me.gMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.g_System, Me.ConfigureToolStripMenuItem})
        Me.gMenu.Location = New System.Drawing.Point(0, 0)
        Me.gMenu.Name = "gMenu"
        Me.gMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.gMenu.Size = New System.Drawing.Size(800, 24)
        Me.gMenu.TabIndex = 0
        Me.gMenu.Text = "Home"
        '
        'g_System
        '
        Me.g_System.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.g_Reset, Me.g_Close})
        Me.g_System.Name = "g_System"
        Me.g_System.Size = New System.Drawing.Size(57, 20)
        Me.g_System.Text = "System"
        '
        'g_Reset
        '
        Me.g_Reset.Enabled = False
        Me.g_Reset.Name = "g_Reset"
        Me.g_Reset.Size = New System.Drawing.Size(103, 22)
        Me.g_Reset.Text = "Reset"
        Me.g_Reset.ToolTipText = "Reset workspace to empty defaults."
        '
        'g_Close
        '
        Me.g_Close.Name = "g_Close"
        Me.g_Close.Size = New System.Drawing.Size(103, 22)
        Me.g_Close.Text = "Close"
        Me.g_Close.ToolTipText = "Save workspace and close to system"
        '
        'ConfigureToolStripMenuItem
        '
        Me.ConfigureToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.g_Fullscreen})
        Me.ConfigureToolStripMenuItem.Name = "ConfigureToolStripMenuItem"
        Me.ConfigureToolStripMenuItem.Size = New System.Drawing.Size(72, 20)
        Me.ConfigureToolStripMenuItem.Text = "Configure"
        '
        'g_Fullscreen
        '
        Me.g_Fullscreen.CheckOnClick = True
        Me.g_Fullscreen.Name = "g_Fullscreen"
        Me.g_Fullscreen.Size = New System.Drawing.Size(180, 22)
        Me.g_Fullscreen.Text = "Fullscreen"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.gMenu)
        Me.MainMenuStrip = Me.gMenu
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.gMenu.ResumeLayout(False)
        Me.gMenu.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gMenu As MenuStrip
    Friend WithEvents g_System As ToolStripMenuItem
    Friend WithEvents g_Close As ToolStripMenuItem
    Friend WithEvents g_Reset As ToolStripMenuItem
    Friend WithEvents ConfigureToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents g_Fullscreen As ToolStripMenuItem
End Class
