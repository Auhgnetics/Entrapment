Public Class Class_Grid
    Friend gridSpaces As New List(Of Class_GridSpace)
    Public gridSpan As Integer
    Public verticalFit As Integer
    Public horizontalFit As Integer = 20
    Public clientSize As Size
    Public boardWidth As Integer
    Public boardHeight As Integer
    Public verticalStop As Short
    Public horizontalStop As Short
    Private numSpaces As Integer
    Public Property NumberOfSpaces As Integer
        Get
            Return numSpaces
        End Get
        Set(value As Integer)
            numSpaces = value
        End Set
    End Property

    Public Sub Draw_Grid(e As Graphics)
        Dim p1 As Point
        Dim p2 As Point
        For i = 0 To boardWidth Step gridSpan
            p1.X = i : p1.Y = 0
            p2.X = i : p2.Y = verticalStop
            e.DrawLine(New Pen(Brushes.Black(), 1), p1, p2)
        Next i
        For i = 0 To verticalStop Step gridSpan
            'If (i * gridSpan) > horizontalStop Then Exit For
            p1.X = 0 : p1.Y = i
            p2.X = boardWidth : p2.Y = i
            e.DrawLine(Pens.Black, p1, p2)
        Next i
    End Sub

    Public Sub Draw_Spaces(e As PaintEventArgs)
        For Each space As Class_GridSpace In gridSpaces
            If space.IsDrawable Then
                space.Draw_Space(e)
                space.IsDrawable = False
            End If
        Next
    End Sub

    Public Sub Load_Spaces()
        Dim p As Point
        For y = 0 To (verticalFit - 1)
            For x = 0 To (horizontalFit - 1)
                p.X = x * gridSpan
                p.Y = y * gridSpan
                gridSpaces.Add(New Class_GridSpace(p, gridSpan))
            Next x
        Next y
    End Sub

    Public Sub Highlight_Spaces(_point As Point)
        For Each space As Class_GridSpace In gridSpaces
            If space.rectangle.Contains(_point) Then
                'FIX image handling
                'i.image = i.highlightImage
                space.Highlight_Space()
            Else
                'DeSelect Space
                space.Highlight_Space()
            End If
        Next
    End Sub

    Public Sub Select_Spaces(_point As Point)
        For Each space As Class_GridSpace In gridSpaces
            If space.rectangle.Contains(_point) = True Then
                'select space
                'add space to temp list for drawing
                space.Select_Space()
            End If
        Next
    End Sub

    Public Sub Clear_Selected()
        For Each i As Class_GridSpace In gridSpaces
            i.selected = False
        Next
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
