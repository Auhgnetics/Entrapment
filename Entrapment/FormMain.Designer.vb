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
        lable_text_cardsRemaining = New Label()
        LCardsRemaining = New Label()
        CType(drawBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' drawBox
        ' 
        drawBox.AccessibleRole = AccessibleRole.None
        drawBox.BackColor = SystemColors.AppWorkspace
        drawBox.BackgroundImageLayout = ImageLayout.None
        drawBox.Dock = DockStyle.Right
        drawBox.Location = New Point(788, 0)
        drawBox.Margin = New Padding(0)
        drawBox.Name = "drawBox"
        drawBox.Size = New Size(331, 577)
        drawBox.TabIndex = 0
        drawBox.TabStop = False
        ' 
        ' gameTimer
        ' 
        gameTimer.Enabled = True
        gameTimer.Interval = 16
        ' 
        ' lable_text_cardsRemaining
        ' 
        lable_text_cardsRemaining.AutoSize = True
        lable_text_cardsRemaining.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lable_text_cardsRemaining.Location = New Point(12, 9)
        lable_text_cardsRemaining.Name = "lable_text_cardsRemaining"
        lable_text_cardsRemaining.Size = New Size(107, 17)
        lable_text_cardsRemaining.TabIndex = 1
        lable_text_cardsRemaining.Text = "Cards Remaining"
        ' 
        ' LCardsRemaining
        ' 
        LCardsRemaining.AutoSize = True
        LCardsRemaining.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LCardsRemaining.Location = New Point(12, 26)
        LCardsRemaining.Name = "LCardsRemaining"
        LCardsRemaining.Size = New Size(47, 37)
        LCardsRemaining.TabIndex = 2
        LCardsRemaining.Text = "00"
        ' 
        ' FormMain
        ' 
        AccessibleRole = AccessibleRole.None
        AutoScaleMode = AutoScaleMode.None
        BackgroundImageLayout = ImageLayout.None
        CausesValidation = False
        ClientSize = New Size(1119, 577)
        ControlBox = False
        Controls.Add(LCardsRemaining)
        Controls.Add(lable_text_cardsRemaining)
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
        PerformLayout()
    End Sub

    Friend WithEvents drawBox As PictureBox
    Friend WithEvents gameTimer As Timer
    Friend WithEvents lable_text_cardsRemaining As Label
    Friend WithEvents LCardsRemaining As Label

End Class
