Public Class Class_Deck
    'refer to this
    Private sourceDeck As New List(Of Class_Tile)
    Public Property Deck As List(Of Class_Tile)
        Get
            Return sourceDeck
        End Get
        Set(value As List(Of Class_Tile))
            sourceDeck = value
        End Set
    End Property

    Public Function Load_Deck()
        Dim fileDeck As IO.StreamReader
        Dim deckSize As Short
        Dim deckPointF As PointF
        Dim imageName As String
        Dim imageLoader As Bitmap
        'load descriptor file and initialize tiles 
        fileDeck = New IO.StreamReader("Deck.txt")
        deckSize = fileDeck.ReadLine
        imageName = fileDeck.ReadLine()
        'image loader for Deck
        For I = 0 To deckSize - 1
            imageLoader = Image.FromFile(imageName)
            'set deckPoint to start location
            sourceDeck.Add(New Class_Tile(Class_Tile.locations.Deck, deckPointF, False, Color.Aqua, Color.Cornsilk, imageLoader))
        Next
        imageLoader.Dispose()
        ' close any files
        fileDeck.Close()
        fileDeck.Dispose()
        Return sourceDeck
        sourceDeck.Clear()
    End Function
End Class
