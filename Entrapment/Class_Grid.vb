Public Class Class_Grid
    Public gridSpan As Integer
    Public verticalFit As Integer
    Public horizontalFit As Integer = 20
    Public clientSize As Size
    Public boardWidth As Integer
    Public boardHeight As Integer
    Public verticalStop As Short
    Public horizontalStop As Short
    Private numberOfSpacesValue As Integer

    Public Property NumberOfSpaces As Integer
        Get
            Return numberOfSpacesValue
        End Get
        Set(value As Integer)
            numberOfSpacesValue = value
        End Set
    End Property

    Public Function LoadSpaces() As List(Of Class_Space)
        Dim spaces As New List(Of Class_Space)
        Dim p As Point
        For y = 0 To (verticalFit - 1)
            For x = 0 To (horizontalFit - 1)
                p.X = x * gridSpan
                p.Y = y * gridSpan
                spaces.Add(New Class_Space(p, gridSpan))
            Next x
        Next y
        Return spaces
    End Function

    Public Sub DrawGrid(e As Graphics)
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

    Public Sub DrawSpaces(ByRef Spaces As List(Of Class_Space), currentMouse As Point, e As PaintEventArgs)
        Dim TEMPGRIDINDEX As Integer
        For i = 0 To Spaces.Count - 1
            If Spaces(i).CheckGrid(currentMouse) = True Then
                TEMPGRIDINDEX = i
                Spaces(i).DrawHighlighted(e)
            End If
            If Spaces(i).isDrawable Then
                Spaces(i).DrawSpace(e)
            End If
        Next i
    End Sub

    Public Sub CalculateGrid()
        ' Grab current screen size
        clientSize = My.Forms.FormMain.ClientRectangle.Size
        'get 75% of width and set Spaces size
        boardWidth = (0.85 * clientSize.Width)
        gridSpan = boardWidth \ horizontalFit
        boardHeight = clientSize.Height
        verticalFit = boardHeight \ gridSpan
        verticalStop = gridSpan * (boardHeight \ gridSpan)
        horizontalStop = gridSpan * (boardWidth \ gridSpan)
        numberOfSpacesValue = horizontalFit * verticalFit
    End Sub

End Class
