<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        drawBox = New PictureBox()
        gameTimer = New Timer(components)
        CType(drawBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' drawBox
        ' 
        drawBox.AccessibleRole = AccessibleRole.None
        drawBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        drawBox.BackColor = SystemColors.AppWorkspace
        drawBox.BackgroundImageLayout = ImageLayout.None
        drawBox.Location = New Point(663, 94)
        drawBox.Margin = New Padding(0)
        drawBox.Name = "drawBox"
        drawBox.Size = New Size(331, 417)
        drawBox.TabIndex = 0
        drawBox.TabStop = False
        ' 
        ' gameTimer
        ' 
        gameTimer.Enabled = True
        gameTimer.Interval = 20
        ' 
        ' FormMain
        ' 
        AccessibleRole = AccessibleRole.None
        AutoScaleMode = AutoScaleMode.None
        BackgroundImageLayout = ImageLayout.None
        CausesValidation = False
        ClientSize = New Size(1119, 577)
        ControlBox = False
        Controls.Add(drawBox)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        ImeMode = ImeMode.Off
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMain"
        ShowIcon = False
        SizeGripStyle = SizeGripStyle.Hide
        Text = "Entrapment [testing]"
        WindowState = FormWindowState.Maximized
        CType(drawBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents drawBox As PictureBox
    Friend WithEvents gameTimer As Timer

End Class
