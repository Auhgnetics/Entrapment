Public Class FormMain
    Dim game As New Class_Game
    Dim out As IO.StreamWriter
    Public gameGraphics As Graphics
    Dim t1 As DateTime : Dim t2 As DateTime
    Dim td As TimeSpan
    Dim prevPoint As Point : Dim tempPoint As Point
    Dim p1 As Point : Dim p2 As Point
    Dim gs As Class_GridSpace

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        game.GameState = Class_Game.State.Stopped
        gameTimer.Stop()
        'make game fullscreen
        drawBox.Dock = DockStyle.Right
        ' Initialize the game loop and set state to STOPPED
        game.numSpaces = game.grid.Calculate_Grid()
        drawBox.Width = game.grid.boardWidth
        game.Load_Deck()
        game.Load_Spaces()
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub drawBox_Click(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            tempPoint = drawBox.PointToClient(MousePosition)
            game.Select_Space(tempPoint)
        ElseIf e.Button = MouseButtons.Right Then
            ' Right click
        End If
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        game.Highlight_Space(prevPoint)

        'Draw_Grid()
        drawBox.Invalidate()
    End Sub
    Public Sub Draw_Space(e As PaintEventArgs)
        'Need to sort spaces
        'only draw the spaces that have changed
        ' make a temp list to store a copy of drawables

        If game.GameState = Class_Game.State.Running Then

            For Each i As Class_GridSpace In game.gridSpaces
                e.Graphics.DrawImage(i.image, i.gridRect)
            Next
            game.tempSpaces.Clear()
        End If
    End Sub
    Public Sub Draw_Grid()
        For i = 0 To game.grid.boardWidth Step game.grid.gridSpan
            p1.X = i : p1.Y = 0
            p2.X = i : p2.Y = game.grid.verticalStop
            gameGraphics.DrawLine(New Pen(Brushes.Black(), 1), p1, p2)
        Next i
        For i = 0 To game.grid.verticalStop Step game.grid.gridSpan
            'If (i * gridSpan) > horizontalStop Then Exit For
            p1.X = 0 : p1.Y = i
            p2.X = game.grid.boardWidth : p2.Y = i
            gameGraphics.DrawLine(Pens.Black, p1, p2)
        Next i
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint
        Draw_Space(e)
        e.Graphics.Flush()
        'e.Dispose()
    End Sub

    Private Sub drawBox_MouseMove(sender As Object, e As MouseEventArgs) Handles drawBox.MouseMove
        prevPoint = drawBox.PointToClient(MousePosition)
    End Sub

    Private Sub drawBox_MouseEnter(sender As Object, e As EventArgs) Handles drawBox.MouseEnter
        Cursor.Hide()
    End Sub

    Private Sub drawBox_MouseLeave(sender As Object, e As EventArgs) Handles drawBox.MouseLeave
        Cursor.Show()
    End Sub

    Private Sub FormMain_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick
        If e.Button = MouseButtons.Left Then
            gameTimer.Start()
            game.GameState = Class_Game.State.Running
        ElseIf e.Button = MouseButtons.Right Then
            ' clear all spaces
            'on Right Click
            game.Clear_Selected()
        End If
    End Sub
End Class
