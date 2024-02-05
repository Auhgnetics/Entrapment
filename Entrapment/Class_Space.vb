Imports Entrapment.Class_Tile
Public Class Class_Space
    Public Property IsDrawable
        Get
            Return drawable
        End Get
        Set(value)
            drawable = value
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
    Public Property highlight As Boolean
        Get
            Return highlightValue
        End Get
        Set(value As Boolean)
            highlightValue = value
        End Set
    End Property
    Public Property Tile As Class_Tile
        Get
            Return tileValue
        End Get
        Set(value As Class_Tile)
            tileValue = value
        End Set
    End Property
    Private gridPoint As Point
    Private rectangleValue As RectangleF
    Private selectedValue As Boolean
    Private highlightValue As Boolean
    Private backcolor As Color
    Private hlColor As Color
    Private hlWidth As Integer
    Private hlPen As Pen
    ' do not hold images - 
    ' refer to ones loaded in resources
    Private backgroundImage As Bitmap
    Private drawable As Boolean = False
    'assign on populate
    Private tileValue As Class_Tile

    Public Sub New(ByVal _point As Point, ByVal span As Integer, ByRef _image As Bitmap)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        rectangleValue = New RectangleF(_point, New Size(span, span))
        hlColor = Color.Yellow
        hlWidth = 3
        hlPen = New Pen(hlColor, hlWidth)
        backgroundImage = _image
    End Sub

    Public Function Check_Grid(mousePosition As Point) As Boolean
        If rectangleValue.Contains(mousePosition) Then
            highlightValue = True
            Return True
        Else
            highlightValue = False
            Return False
        End If
    End Function

    Public Sub Draw_Highlighted(ByRef e As PaintEventArgs)
        'no overloads draw with black or fill?
        e.Graphics.DrawRectangle(hlPen, rectangleValue)
    End Sub
    Public Sub Draw_Selected(ByRef e As PaintEventArgs)
        e.Graphics.FillRectangle(Brushes.SpringGreen, rectangleValue)
    End Sub
    Public Sub Draw_Space(ByRef e As PaintEventArgs)
        e.Graphics.DrawImage(backgroundImage, rectangleValue)
    End Sub
    Public Function is_Selected()
        Return selectedValue
    End Function
    Public Function is_Highlighted()
        If highlightValue = False Then
            Return highlightValue
        Else
            Return True
        End If
    End Function
    Public Sub Display_Tile(ByRef Tile As Class_Tile)
        tileValue = Tile
    End Sub

    Public Sub Select_Space()
        If selectedValue = False Then
            selectedValue = True
        ElseIf selectedValue = True Then
            selectedValue = False
        End If
    End Sub


    ' Deconstructor???
End Class
