Public Class Class_Game
    Enum State As Short
        Stopped
        Running
        Paused
    End Enum
    Private currentState As State
    Public Property GameState() As State
        Get
            Return currentState
        End Get
        Set(value As State)
            currentState = value
        End Set
    End Property
    Dim deckFile As IO.StreamReader
    Public deckSize As Short
    Dim tileImage As Image
    Public numSpaces As Integer
    Dim imageName As String
    Dim deckPoint As New Point(0, 0)
    Public tiles As New List(Of Class_Tile)
    Public gridSpaces As New List(Of Class_GridSpace)
    Public grid As New Class_Grid
    Public tempSpaces As New List(Of Class_GridSpace)


    Public Sub Load_Spaces()
        Dim p As Point
        For y = 0 To (grid.verticalFit - 1)
            For x = 0 To (grid.horizontalFit - 1)
                p.X = x * grid.gridSpan
                p.Y = y * grid.gridSpan
                gridSpaces.Add(New Class_GridSpace(p, grid.gridSpan))
            Next x
        Next y
    End Sub

    Public Sub Clear_Selected()
        For Each i As Class_GridSpace In gridSpaces
            i.selected = False
        Next
    End Sub

    Public Sub Select_Space(_point As Point)
        For Each i As Class_GridSpace In gridSpaces
            If i.gridRect.Contains(_point) = True Then
                'select space
                'add space to temp list for drawing
                i.Select_Space()
            End If
        Next
    End Sub

    Public Sub Highlight_Space(_point As Point)
        For Each i As Class_GridSpace In gridSpaces
            If i.gridRect.Contains(_point) = True Then
                i.image = i.highlightImage
                i.Highlight_Space()
                'tempSpaces.Add(i)
            End If
        Next
    End Sub

    Public Sub Load_Deck()
        'load descriptor file and initialize tiles 
        deckFile = New IO.StreamReader("Deck.txt")
        deckSize = deckFile.ReadLine
        imageName = deckFile.ReadLine()
        For I = 0 To deckSize - 1
            tileImage = Image.FromFile(imageName)
            tiles.Add(New Class_Tile(Class_Tile.locations.Deck, deckPoint, False, Color.Aqua, Color.Cornsilk, tileImage))
        Next
        'test code

        ' close any files
        deckFile.Close()
        deckFile.Dispose()
    End Sub

End Class
