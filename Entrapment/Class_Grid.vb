Public Class Class_Grid
    Public gridSpan As Integer
    Public verticalFit As Integer
    Public horizontalFit As Integer = 20
    Public clientSize As Size
    Public boardWidth As Integer
    Public boardHeight As Integer
    Public verticalStop As Short
    Public horizontalStop As Short

    Public Function Calculate_Grid()
        'FIX THIS
        ' Grab current screen size
        clientSize = My.Forms.FormMain.ClientRectangle.Size
        'get 75% of width and set Spaces size
        boardWidth = (0.85 * clientSize.Width)
        gridSpan = boardWidth \ horizontalFit
        boardHeight = clientSize.Height
        verticalFit = boardHeight \ gridSpan
        verticalStop = gridSpan * (boardHeight \ gridSpan)
        horizontalStop = gridSpan * (boardWidth \ gridSpan)
        Return (horizontalStop * (boardHeight \ gridSpan))
    End Function

End Class
