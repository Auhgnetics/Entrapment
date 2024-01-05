Public Class Class_Tile
    Public Enum locations As Short
        Deck
        Booard
        Animate
    End Enum
    Public location As locations
    Public point As PointF
    Public rect As RectangleF
    Public selected As Boolean
    Public color As Color
    Public borderColor As Color
    Public image As Image
    Public Sub New(ByVal _location As locations, ByVal _point As Point, ByVal _select As Boolean, ByVal _color As Color, ByVal _backColor As Color, ByRef _image As Bitmap)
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
