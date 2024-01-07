Public Class FormMain
    Dim game As New Class_Game
    Dim out As IO.StreamWriter
    Public gameGraphics As Graphics
    Dim t1 As DateTime : Dim t2 As DateTime
    Dim td As TimeSpan
    Dim pp As Point
    Dim p1 As Point : Dim p2 As Point
    Dim gs As Class_GridSpace

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gameTimer.Stop()
        'make game fullscreen
        drawBox.Dock = DockStyle.Right
        ' Initialize the game loop and set state to STOPPED
        game.numSpaces = game.grid.Calculate_Grid()
        drawBox.Width = game.grid.boardWidth
        'gameGraphics = drawBox.CreateGraphics
        game.Load_Deck()
        game.Load_Spaces()

    End Sub

    Private Sub FormMain_Click(sender As Object, e As EventArgs) Handles MyBase.Click
        'game.GameState = Class_Game.State.Running
        gameTimer.Start()
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub drawBox_Click(sender As Object, e As EventArgs) Handles drawBox.Click
        ' get mouse position



        'find grid space to highlight


    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick

        Get_Space(pp)
        'Draw_Grid()
        drawBox.Invalidate()


    End Sub
    Public Sub Draw_Space()
        For Each index As Class_GridSpace In game.gridSpaces
            If index.selected = True Then
                gameGraphics.DrawRectangle(index.hlPen, index.gridRect)
            ElseIf index.selected = False Then
                gameGraphics.DrawRectangle(Pens.Black, index.gridRect)
            End If

        Next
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

    Public Sub Get_Space(_point As Point)

        For Each i As Class_GridSpace In game.gridSpaces
            gs = i
            If i.gridRect.Contains(_point) = True Then
                i.selected = True
                i.highlight = Color.Yellow
            Else
                gs.selected = False
            End If
        Next
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint

        For Each index As Class_GridSpace In game.gridSpaces
            If index.selected = True Then
                e.Graphics.DrawRectangle(Pens.Yellow, index.gridRect)
                e.Graphics.FillRectangle(Brushes.Yellow, index.gridRect)
            ElseIf index.selected = False Then
                e.Graphics.DrawRectangle(Pens.Black, index.gridRect)
                e.Graphics.FillRectangle(Brushes.Black, index.gridRect)
            End If

        Next
    End Sub

    Private Sub drawBox_MouseMove(sender As Object, e As MouseEventArgs) Handles drawBox.MouseMove
        pp = drawBox.PointToClient(MousePosition)
    End Sub
End Class
