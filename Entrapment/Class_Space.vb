Imports Entrapment.Class_Tile
Public Class Class_Space
    Public Property isDrawable
        Get
            Return isDrawableValue
        End Get
        Set(value)
            isDrawableValue = value
        End Set
    End Property
    Public Property rectangle
        Get
            Return rectangleValue
        End Get
        Set(value)
            rectangleValue = value
        End Set
    End Property
    Public Property selected As Boolean
        Get
            Return isSelectedValue
        End Get
        Set(value As Boolean)
            isSelectedValue = value
        End Set
    End Property
    Public Property highlighted As Boolean
        Get
            Return isHighlightedValue
        End Get
        Set(value As Boolean)
            isHighlightedValue = value
        End Set
    End Property
    Public Property tile As Class_Tile
        Get
            Return tileValue
        End Get
        Set(value As Class_Tile)
            tileValue = value
        End Set
    End Property
    Public rectangleValue As RectangleF
    Private isSelectedValue As Boolean
    Private isHighlightedValue As Boolean
    Private isDrawableValue As Boolean = False
    Private backcolor As Color
    Private highlightColor As Color
    Private highlightWidth As Integer
    Private highlightPen As Pen
    ' do not hold images - 
    ' refer to ones loaded in resources
    Private backgroundImage As Bitmap
    Private forgroundImage As Bitmap
    'assign on populate
    Private tileValue As Class_Tile
    Public Sub HighlightTile()
        If highlighted = False Then
            highlighted = True
        ElseIf highlighted = True Then
            highlighted = False
        End If
    End Sub

    Public Sub New(ByVal _point As Point, ByVal span As Integer)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        rectangleValue = New RectangleF(_point, New Size(span, span))
        highlightColor = Color.Yellow
        highlightWidth = 3
        highlightPen = New Pen(highlightColor, highlightWidth)
    End Sub

    Public Function CheckGrid(mousePosition As Point) As Boolean
        If rectangleValue.Contains(mousePosition) Then
            isHighlightedValue = True
            Return True
        Else
            isHighlightedValue = False
            Return False
        End If
    End Function

    Public Sub DrawHighlighted(ByRef e As PaintEventArgs)
        'no overloads draw with black or fill?
        e.Graphics.DrawRectangle(highlightPen, rectangleValue)
    End Sub
    Public Sub DrawSelected(ByRef e As PaintEventArgs)
        e.Graphics.FillRectangle(Brushes.SpringGreen, rectangleValue)
    End Sub
    Public Sub DrawSpace(ByRef e As PaintEventArgs)
        e.Graphics.DrawImage(backgroundImage, rectangleValue)
    End Sub

    Public Sub SelectSpace()
        selected = True
    End Sub

    ' Deconstructor???
End Class
