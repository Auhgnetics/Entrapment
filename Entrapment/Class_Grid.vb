Public Class Class_Grid
    Public gridSpan As Integer
    Public verticalFit As Integer
    Public horizontalFit As Integer = 20
    Public clientSize As Size
    Public boardWidth As Integer
    Public boardHeight As Integer
    Public verticalStop As Short
    Public horizontalStop As Short

    Public Sub Draw_Space(g As Graphics, ByRef _spaces As List(Of Class_GridSpace))
        Dim _pen As New Pen(Brushes.CadetBlue, 2)
        For Each index As Class_GridSpace In _spaces
            g.DrawRectangle(_pen, index.gridRect)
        Next
    End Sub

    Public Sub Get_Space(g As Graphics, ByRef _spaces As List(Of Class_GridSpace), _point As Point)
        Dim _pen As New Pen(Brushes.Yellow, 3)
        For Each i As Class_GridSpace In _spaces
            If i.gridRect.Contains(_point) = True Then
                g.DrawRectangle(_pen, i.gridRect)
            End If
        Next
    End Sub

    Public Sub Draw_Grid(g As Graphics)
        Dim p1 As Point : Dim p2 As Point
        For i = 0 To boardWidth Step gridSpan
            p1.X = i : p1.Y = 0
            p2.X = i : p2.Y = verticalStop
            g.DrawLine(New Pen(Brushes.Black(), 1), p1, p2)
        Next i
        For i = 0 To verticalStop Step gridSpan
            'If (i * gridSpan) > horizontalStop Then Exit For
            p1.X = 0 : p1.Y = i
            p2.X = boardWidth : p2.Y = i
            g.DrawLine(Pens.Black, p1, p2)
        Next i
    End Sub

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
