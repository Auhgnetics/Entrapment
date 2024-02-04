Public Class FormMain
    Friend game As New Class_Game
    Friend deckTiles As New List(Of Class_Tile)
    Friend deck As New Class_Deck
    Friend grid As New Class_Grid
    Dim out As IO.StreamWriter
    Public gameGraphics As Graphics
    Dim t1 As DateTime
    Dim t2 As DateTime
    Dim tempClickPoint As Point
    Dim td As TimeSpan
    Dim prevPoint As Point

    Dim gs As Class_GridSpace

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize the game loop and set state to STOPPED
        game.GameState = Class_Game.State.Stopped
        gameTimer.Stop()
        ' Fix This.  Make CLIP REGIOINS
        drawBox.Dock = DockStyle.Right
        'get total number of playable grid spaces
        'put this into Load_Spaces-Class_Grid
        grid.Calculate_Grid() 'init Grid.numSpaces
        drawBox.Width = grid.boardWidth
        deckTiles = deck.Load_Deck() 'Initialize the deck size
        ' and contents
        grid.Load_Spaces()
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        grid.Highlight_Spaces(prevPoint)

        'Draw_Grid()
        drawBox.Invalidate()
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint
        If game.GameState = Class_Game.State.Running Then
            'grid.Draw_Grid(e.Graphics)
            grid.Draw_Spaces(e)
            'grid.Draw_Highlighted(e)
            'grid.Draw_Selected(e)
            'e.Graphics.Flush(S)

            ' YOU MUST SEPARATE DRAWING FUNCTION SOMEHOW
            'REVISIT TEMP LIST OF DRAWABLES and or STATES
        End If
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

    Private Sub FormMain_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick
        If e.Button = MouseButtons.Left Then
            gameTimer.Start()
            game.GameState = Class_Game.State.Running
        ElseIf e.Button = MouseButtons.Right Then
            ' clear all spaces
            'on Right Click
            grid.Clear_Selected()
        End If
    End Sub

    Private Sub drawBox_MouseClick(sender As Object, e As MouseEventArgs) Handles drawBox.MouseClick
        If e.Button = MouseButtons.Left Then
            tempClickPoint = drawBox.PointToClient(MousePosition)
            'get which grid is clicked
            grid.Select_Spaces(tempClickPoint)
        ElseIf e.Button = MouseButtons.Right Then
            ' Right click
        End If
    End Sub
End Class
