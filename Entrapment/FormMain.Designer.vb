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
        drawBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        drawBox.BackColor = SystemColors.AppWorkspace
        drawBox.Location = New Point(663, 94)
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
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1119, 577)
        Controls.Add(drawBox)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMain"
        SizeGripStyle = SizeGripStyle.Hide
        Text = "Entrapment [testing]"
        CType(drawBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents drawBox As PictureBox
    Friend WithEvents gameTimer As Timer

End Class
