
Public Class Class_GridSpace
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
    'Public Property selected As Boolean
    '    Get
    '        Return selectedValue
    '    End Get
    '    Set(value As Boolean)
    '        selectedValue = value
    '    End Set
    'End Property
    Private gridPoint As Point
    Private rectangleValue As Rectangle
    Private selectedValue As Boolean
    Private highlightValue As Boolean
    Private backcolor As Color
    Private hlColor As Color
    Private hlWidth As Integer
    Private hlPen As Pen
    ' do not hold images - 
    ' refer to ones loaded in resources
    Private backgroundImage As Bitmap
    Private forgroundImage As Bitmap
    Private highlightImage As Bitmap
    Private image As Bitmap
    Private drawable As Boolean = False

    Public Sub New(ByVal _point As Point, ByVal span As Integer)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        rectangleValue = New Rectangle(_point, New Size(span, span))
        hlColor = Color.Yellow
        hlWidth = 3
        hlPen = New Pen(hlColor, hlWidth)
        backgroundImage = Bitmap.FromFile("graphics\test.png")
        forgroundImage = Bitmap.FromFile("graphics\test_Card.png")
        highlightImage = forgroundImage
        image = backgroundImage
    End Sub

    Public Sub Draw_Highlighted(e As PaintEventArgs)
        'no overloads draw with black or fill?
        e.Graphics.DrawRectangle(hlPen, rectangleValue)
    End Sub
    Public Sub Draw_Selected(e As PaintEventArgs)
        e.Graphics.DrawImage(image, rectangleValue)
    End Sub
    Public Sub Draw_Space(e As PaintEventArgs)
        e.Graphics.DrawImage(image, rectangleValue)
    End Sub
    Public Function is_Selected()
        If selectedValue = False Then
            image = forgroundImage
            Return selectedValue
        Else
            Return True
            image = backgroundImage
        End If
    End Function
    Public Function is_Highlighted()
        If highlightValue = False Then
            Return highlightValue
        Else
            Return True
        End If
    End Function

    Public Sub Select_Space()
        If selectedValue = False Then
            selectedValue = True
        ElseIf selectedValue = True Then
            selectedValue = False
        End If
    End Sub


    ' Deconstructor???
End Class
