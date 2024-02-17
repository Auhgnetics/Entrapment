Public Class Class_Tile
    Public Enum locations As Short
        Deck '1
        Booard '2
        Animate '3
    End Enum
    Public Property location As locations
        Get
            Return locationValue
        End Get
        Set(value As locations)
            locationValue = value
        End Set
    End Property
    Public Property point As PointF
        Get
            Return pointValue
        End Get
        Set(value As PointF)
            pointValue = value
        End Set
    End Property
    Public Property rectangleF As RectangleF
        Get
            Return rectValue
        End Get
        Set(value As RectangleF)
            rectValue = value
        End Set
    End Property
    Public Property selected As Boolean
        Get
            Return selectedValue
        End Get
        Set(value As Boolean)
            selectedValue = value
        End Set
    End Property
    Public Property size As Size
        Get
            Return sizeValue
        End Get
        Set(value As Size)
            sizeValue = value
        End Set
    End Property
    Public Property color As Color
        Get
            Return colorValue
        End Get
        Set(value As Color)
            colorValue = value
        End Set
    End Property
    Public Property borderColor As Color
        Get
            Return borderColorValue
        End Get
        Set(value As Color)
            borderColorValue = value
        End Set
    End Property
    Public Property image As Bitmap
        Get
            Return imageValue
        End Get
        Set(value As Bitmap)
            imageValue = value
        End Set
    End Property
    Public Property value As Integer
        Get
            Return tileValue
        End Get
        Set(value As Integer)
            tileValue = value
        End Set
    End Property
    Public ReadOnly Property copyTile As Class_Tile
        Get
            Return Me
        End Get
    End Property
    Private locationValue As locations
    Private pointValue As PointF
    Private rectValue As RectangleF
    Private selectedValue As Boolean
    Private colorValue As Color
    Private borderColorValue As Color
    Private imageValue As Image
    Private tileValue As Integer
    Private sizeValue As Size
    Public Sub New(ByVal _tileValue As Integer, _size As Size, ByVal _location As locations, ByVal _point As PointF, ByVal _select As Boolean, ByVal _color As Color, ByVal _backColor As Color, ByRef _image As Bitmap)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        tileValue = _tileValue
        point = _point
        location = _location
        selected = _select
        color = _color
        borderColor = _backColor
        image = _image
        sizeValue = _size
    End Sub
    Public Overloads Sub PlaceTile(pointF As PointF)
        pointValue = point
        rectValue = New RectangleF(pointF, sizeValue)
    End Sub
    Public Overloads Sub PlaceTile(rectangleF As RectangleF)
        rectValue = rectangleF
        pointValue = rectangleF.Location
    End Sub
    Public Overloads Sub DrawTile(ByRef e As PaintEventArgs)
        e.Graphics.DrawImage(image, rectValue)
    End Sub
    Public Overloads Sub DrawTile(ByRef e As PaintEventArgs, rect As RectangleF)
        e.Graphics.DrawImage(image, rect)
    End Sub
    Public Function CheckTile(mousePosition As Point) As Boolean
        If rectValue.Contains(mousePosition) Then
            selected = True
            Return True
        Else
            Return False
        End If
    End Function

    ' Deconstructor???

End Class
