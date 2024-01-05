Public Class FormMain
    Dim game As New Class_Game
    Dim out As IO.StreamWriter
    Public gameGraphics As Graphics


    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gameTimer.Stop()
        'make game fullscreen
        WindowState = FormWindowState.Maximized
        drawBox.Dock = DockStyle.Right
        ' Initialize the game loop and set state to STOPPED
        game.GameState = Class_Game.State.Stopped
        game.numSpaces = game.grid.Calculate_Grid()
        drawBox.Width = game.grid.boardWidth
        gameGraphics = drawBox.CreateGraphics
        game.Load_Deck()
        game.Load_Spaces()
    End Sub

    Private Sub FormMain_Click(sender As Object, e As EventArgs) Handles MyBase.Click
        'game.GameState = Class_Game.State.Running
        gameTimer.Start()
        'paint
        'drawBox.Invalidate()
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        'game.draw(gameGraphics)
        game.grid.Draw_Grid(gameGraphics)
    End Sub

    Private Sub drawBox_Click(sender As Object, e As EventArgs) Handles drawBox.Click
        Dim p1 As Point
        p1 = drawBox.PointToClient(MousePosition)
        'MsgBox(p1.ToString)
    End Sub
End Class
