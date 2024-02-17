
Public Class Class_Deck
    Public playDeck As New List(Of Class_Tile)
    Public boardDeck As New List(Of Class_Tile)

    Public Sub DrawTiles(e As PaintEventArgs)
        For Each Tile As Class_Tile In boardDeck
            Tile.DrawTile(e)
        Next
    End Sub
    Public Sub DealTile()
        If playDeck.Count > 0 Then
            Dim tempTile As Class_Tile
            'Copy first Tile in deck to the board
            tempTile = playDeck(0)
            'Update tile with new attributes
            tempTile.rectangleF = FormMain.boardGrid.selectRectangle
            playDeck.RemoveAt(0)
            boardDeck.Add(tempTile)
        Else
            MsgBox("No More!", MsgBoxStyle.OkOnly, "DEMO")
        End If
    End Sub

    Public Sub Shuffle_Deck()
        Dim randomValue As Integer
        Dim sortMax As Integer = playDeck.Count
        'copy the deck
        Dim sortDeck As New SortedList(Of Integer, Class_Tile)
        Dim cloneDeck As New List(Of Class_Tile)
        Dim tempTile As Class_Tile
        'Create random numbers and store in a list
        Randomize()
        randomValue = Random.Shared.Next
        'TO DO:
        'Dosn't seem to random first locaton
        For S = 0 To 3
            For I = playDeck.Count - 1 To 1 Step -1
                randomValue = Random.Shared.Next(1, sortMax)
                tempTile = playDeck(randomValue)
                playDeck(randomValue) = playDeck(I)
                playDeck(I) = tempTile
            Next I
        Next S
    End Sub

    Public Sub Load_Deck()
        Dim fileDeck As IO.StreamReader
        Dim deckSize As Short
        Dim typeAmount As Short
        Dim deckPointF As PointF
        Dim tempBitmap As Bitmap
        'load descriptor file and initialize tiles 
        fileDeck = New IO.StreamReader("Deck.txt")
        typeAmount = fileDeck.ReadLine
        deckSize = fileDeck.ReadLine '// read for deck size and number of types

        ''FIX THIS
        For typeNumber = 0 To typeAmount - 1
            'switch types and image for that type
            'get image from image pool
            For imageNumber = 0 To 9    '// 10 tile images
                'set deckPoint to start location
                tempBitmap = FormMain.imageData.bitmapList(imageNumber + 1).Clone
                playDeck.Add(New Class_Tile(typeNumber, New Size(FormMain.boardGrid.gridSpan, FormMain.boardGrid.gridSpan), Class_Tile.locations.Deck, deckPointF, False, Color.Aqua, Color.Cornsilk, FormMain.imageData.bitmapList(imageNumber + 1).Clone))
            Next imageNumber
        Next typeNumber
        tempBitmap.Dispose()
        ' close any files
        fileDeck.Close()
        fileDeck.Dispose()
        FormMain.LCardsRemaining.Text = playDeck.Count
    End Sub
End Class
