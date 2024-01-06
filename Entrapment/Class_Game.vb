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

    Public Sub Load_Spaces()
        'Dim out As New IO.StreamWriter("out.txt")
        Dim p As Point
        'Dim x As Integer = 0
        'Dim y As Integer = 0
        For y = 0 To (grid.verticalFit - 1)
            For x = 0 To (grid.horizontalFit - 1)
                p.X = x * grid.gridSpan
                p.Y = y * grid.gridSpan
                gridSpaces.Add(New Class_GridSpace(p, grid.gridSpan))
            Next x
        Next y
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
