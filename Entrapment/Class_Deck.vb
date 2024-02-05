Imports Entrapment.Class_Tile

Public Class Class_Deck

    Public Sub Shuffle_Deck(ByRef TEMPDECK As List(Of Class_Tile))
        Dim RANDOMVALUE As Integer
        Dim Iter As Integer = 0
        Dim SORTMAX As Integer = TEMPDECK.Count
        'copy the deck
        Dim SORTDECK As New SortedList(Of Integer, Class_Tile)
        Dim CLONEDECK As New List(Of Class_Tile)
        Dim TEMPTILE As Class_Tile
        'Create random numbers and store in a list
        Randomize()
        RANDOMVALUE = Random.Shared.Next
        For S = 0 To 3
            For I = TEMPDECK.Count - 1 To 1 Step -1
                RANDOMVALUE = Random.Shared.Next(1, SORTMAX)
                TEMPTILE = TEMPDECK(RANDOMVALUE)
                TEMPDECK(RANDOMVALUE) = TEMPDECK(I)
                TEMPDECK(I) = TEMPTILE
            Next I
        Next S
    End Sub

    Public Function Load_Deck() As List(Of Class_Tile)
        Dim tempDeck As New List(Of Class_Tile)
        Dim fileDeck As IO.StreamReader
        Dim deckSize As Short
        Dim typeAmount As Short
        Dim deckPointF As PointF
        Dim tempBitmap As Bitmap
        'load descriptor file and initialize tiles 
        fileDeck = New IO.StreamReader("Deck.txt")
        typeAmount = fileDeck.ReadLine
        deckSize = fileDeck.ReadLine '// read for deck size and number of types
        For typeNumber = 0 To typeAmount - 1
            'switch types and image for that type
            'get image from image pool
            For imageNumber = 0 To 8    '// 9 tile images
                'set deckPoint to start location
                tempBitmap = FormMain.imageData.bitmapList(imageNumber + 1).Clone
                tempDeck.Add(New Class_Tile(typeNumber, New Size(FormMain.grid.gridSpan, FormMain.grid.gridSpan), Class_Tile.locations.Deck, deckPointF, False, Color.Aqua, Color.Cornsilk, FormMain.imageData.bitmapList(imageNumber + 1).Clone))
            Next imageNumber
        Next typeNumber
        tempBitmap.Dispose()
        ' close any files
        fileDeck.Close()
        fileDeck.Dispose()
        Return tempDeck
        tempDeck.Clear()
    End Function

    Public Function Top_Card(ByRef DECK As List(Of Class_Tile))
        Return DECK(0).copyTile
        DECK.RemoveAt(0)
    End Function
End Class
