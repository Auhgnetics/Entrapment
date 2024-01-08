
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
    Public gridPoint As Point
    Private rectangleValue As Rectangle
    Public selected As Boolean
    Public highlighted As Boolean
    Public backcolor As Color
    Public highlight As Color
    Public hlWidth As Integer
    Public hlPen As Pen
    ' do not hold images - 
    ' refer to ones loaded in resources
    Public backgroundImage As Bitmap
    Public forgroundImage As Bitmap
    Public highlightImage As Bitmap
    Public image As Bitmap
    Private drawable As Boolean = True

    Public Sub New(ByVal _point As Point, ByVal span As Integer)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        rectangleValue = New Rectangle(_point, New Size(span, span))
        highlight = Color.Yellow
        hlWidth = 3
        hlPen = New Pen(highlight, hlWidth)
        backgroundImage = Bitmap.FromFile("graphics\test.png")
        forgroundImage = Bitmap.FromFile("graphics\test_Card.png")
        highlightImage = forgroundImage
        image = backgroundImage
    End Sub

    Public Sub Draw_Space(e As PaintEventArgs)
        'no overloads draw with black or fill?
        e.Graphics.DrawRectangle(Pens.Black, rectangleValue)
    End Sub

    Public Sub Select_Space()
        If selected = True Then
            selected = False
            image = forgroundImage
        ElseIf selected = False Then
            selected = True
            image = backgroundImage
        End If
    End Sub
    Public Sub Highlight_Space()
        If selected = True Then
            highlighted = False
        ElseIf selected = False Then
            highlighted = True
        End If
    End Sub

    Public Function Is_Selected()
        If selected = True Then
            Return True
        Else
            Return False
        End If
    End Function

    ' Deconstructor???
End Class
