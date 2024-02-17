
Public Class FormMain
    Enum State As Short
        Stopped
        Running
        Paused
    End Enum
    Public Property GameState() As State
        Get
            Return currentState
        End Get
        Set(value As State)
            currentState = value
        End Set
    End Property
    Public deck As New Class_Deck
    Public boardGrid As New Class_Grid
    Public imageData As New Class_ImageData
    Public currentMouse As Point
    Private currentState As State

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PauseGame()
        boardGrid.CalculateGrid() 'init Grid.numberofspaces
        drawBox.Width = boardGrid.boardWidth
        boardGrid.LoadSpaces()
        imageData.Load_Bitmaps()
        deck.Load_Deck()
        deck.Shuffle_Deck()
        If MsgBox("Press 'Esc' to close demo", MsgBoxStyle.OkOnly, "DEMO") = MsgBoxResult.Ok Then
            StartGame()
        End If
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                StopGame()
                End
        End Select
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        ' 16ms for ~60 FPS
        currentMouse = drawBox.PointToClient(MousePosition)
        'force redraw
        drawBox.Invalidate()
    End Sub

    Private Sub drawBox_Paint(sender As Object, e As PaintEventArgs) Handles drawBox.Paint

        If GameState = State.Running Then

            'Draw board and grid spaces
            boardGrid.DrawGrid(e)

            'Draw tiles on the board
            deck.DrawTiles(e)

            'Draw highlighted spaces
            boardGrid.DrawSpaces(currentMouse, e)

            'Draw spaces in deck
            'boardGrid.DrawSpaces(currentMouse, e)

        End If
    End Sub

    Private Sub FormMain_MouseClick(sender As Object, e As MouseEventArgs) Handles MyBase.MouseClick
        If e.Button = MouseButtons.Left Then
            'left
        ElseIf e.Button = MouseButtons.Right Then
            'right click code
        End If
    End Sub

    Private Sub drawBox_MouseClick(sender As Object, e As MouseEventArgs) Handles drawBox.MouseClick
        If GameState = State.Running Then

            If e.Button = MouseButtons.Left Then
                'clickPoint = drawBox.PointToClient(MousePosition)
                deck.DealTile()
                UpdateCardsCountText()

            ElseIf e.Button = MouseButtons.Right Then
                ' Right click
            End If

        End If
    End Sub
    Private Sub UpdateCardsCountText()
        LCardsRemaining.Text = deck.playDeck.Count
    End Sub

    Public Sub StartGame()
        gameTimer.Start()
        currentState = State.Running
    End Sub
    Public Sub PauseGame()
        gameTimer.Stop()
        currentState = State.Paused
    End Sub
    Public Sub StopGame()
        gameTimer.Stop()
        currentState = State.Paused
    End Sub
End Class
