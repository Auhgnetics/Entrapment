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
    Private locationValue As locations
    Private pointValue As PointF
    Private rectValue As RectangleF
    Private selectedValue As Boolean
    Private colorValue As Color
    Private borderColorValue As Color
    Private imageValue As Image
    Public Sub New(ByVal _location As locations, ByVal _point As PointF, ByVal _select As Boolean, ByVal _color As Color, ByVal _backColor As Color, ByRef _image As Bitmap)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        point = _point
        location = _location
        selected = _select
        color = _color
        borderColor = _backColor
        image = _image
    End Sub

    ' Deconstructor???

End Class
