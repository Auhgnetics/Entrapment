Public Class FormMain
    Friend game As New Class_Game
    Friend GAME_DECK As New List(Of Class_Tile)
    Friend deck As New Class_Deck
    Friend grid As New Class_Grid
    Public imageData As New Class_ImageData
    Public imagePool As New Class_ImageData
    Dim out As IO.StreamWriter
    Friend gameGraphics As Graphics
    Dim imagePointer As IntPtr
    Friend gridSpaces As New List(Of Class_Space)
    Dim timeDelta_1 As DateTime
    Dim timeDelta_2 As DateTime
    Dim tempClickPoint As Point
    Dim GameTimeSpan As TimeSpan
    Dim prevPoint As Point
    Friend drawTime As Boolean = True

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        game.GameState = Class_Game.State.Stopped
        gameTimer.Stop()
        ' Fix This.  Make CLIP REGIOINS
        drawBox.Dock = DockStyle.Right
        grid.Calculate_Grid() 'init Grid.numSpaces
        drawBox.Width = grid.boardWidth
        imageData.Load_Bitmaps()
        GAME_DECK = deck.Load_Deck()
        deck.Shuffle_Deck(GAME_DECK)
        gridSpaces = grid.Load_Spaces()

    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        'drawTime = True
        drawBox.Invalidate()
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint

        If game.GameState = Class_Game.State.Running Then
            grid.Draw_Grid(e.Graphics)
            For i = 0 To gridSpaces.Count - 1
                If gridSpaces(i).Check_Grid(prevPoint) = True Then
                    gridSpaces(i).Draw_Highlighted(e)
                End If
            Next i
        End If
        ' drawTime = False
    End Sub

    Private Sub drawBox_MouseMove(sender As Object, e As MouseEventArgs) Handles drawBox.MouseMove
        prevPoint = drawBox.PointToClient(MousePosition)
    End Sub

    Private Sub drawBox_MouseEnter(sender As Object, e As EventArgs) Handles drawBox.MouseEnter
        'Cursor.Hide()
    End Sub

    Private Sub drawBox_MouseLeave(sender As Object, e As EventArgs) Handles drawBox.MouseLeave
        'Cursor.Show()
    End Sub

    Private Sub FormMain_MouseClick(sender As Object, e As MouseEventArgs) Handles MyBase.MouseClick
        If e.Button = MouseButtons.Left Then
            gameTimer.Start()
            game.GameState = Class_Game.State.Running
        ElseIf e.Button = MouseButtons.Right Then
            ' clear all spaces
            'on Right Click
        End If
    End Sub

    Private Sub drawBox_MouseClick(sender As Object, e As MouseEventArgs) Handles drawBox.MouseClick
        If e.Button = MouseButtons.Left Then
            tempClickPoint = drawBox.PointToClient(MousePosition)
            'get which grid is clicked
            ' game.Select_Spaces(tempClickPoint)
        ElseIf e.Button = MouseButtons.Right Then
            ' Right click
        End If
    End Sub
End Class
