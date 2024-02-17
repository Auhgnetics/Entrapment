

Public Class FormMain
    Public gameActions As New Class_Game
    Public decks As New Class_Deck
    Public boardGrid As New Class_Grid
    Public imageData As New Class_ImageData
    Public gridSpaces As New List(Of Class_Space)
    Dim clickPoint As Point
    Public currentMouse As Point

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Stop timmers / Set Game State
        gameActions.GameState = Class_Game.State.Stopped
        gameTimer.Stop()
        boardGrid.CalculateGrid() 'init Grid.numSpaces
        drawBox.Width = boardGrid.boardWidth
        gridSpaces = boardGrid.LoadSpaces()
        imageData.Load_Bitmaps()
        decks.PLAY_DECK = decks.Load_Deck()
        decks.Shuffle_Deck(decks.PLAY_DECK)
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                End
        End Select
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        ' 16ms for ~60 FPS
        currentMouse = drawBox.PointToClient(MousePosition)
        drawBox.Invalidate()
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint

        If gameActions.GameState = Class_Game.State.Running Then

            'Draw board and grid spaces
            boardGrid.DrawGrid(e.Graphics)

            'Draw spaces under mouse
            'If mouse is on board
            If drawBox.DisplayRectangle.Contains(currentMouse) Then
                For Each Space As Class_Space In gridSpaces
                    If Space.rectangleValue.Contains(currentMouse) Then
                        Space.DrawHighlighted(e)
                    End If
                Next
            End If


        End If
    End Sub

    Private Sub FormMain_MouseClick(sender As Object, e As MouseEventArgs) Handles MyBase.MouseClick
        If e.Button = MouseButtons.Left Then
            gameTimer.Start()
            gameActions.GameState = Class_Game.State.Running
        ElseIf e.Button = MouseButtons.Right Then
            ' clear all spaces
            'on Right Click
        End If
    End Sub

    Private Sub drawBox_MouseClick(sender As Object, e As MouseEventArgs) Handles drawBox.MouseClick
        If e.Button = MouseButtons.Left Then
            clickPoint = drawBox.PointToClient(MousePosition)

        ElseIf e.Button = MouseButtons.Right Then
            ' Right click
        End If
    End Sub
End Class
