Imports Entrapment.Class_Tile

Public Class Class_GridSpace
    Public gridPoint As Point
    Public gridRect As Rectangle
    Public selected As Boolean
    Public backcolor As Color
    Public highlight As Color
    Public hlWidth As Integer
    Public hlPen As Pen

    Public Sub New(ByVal _point As Point, ByVal span As Integer)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        gridRect = New Rectangle(_point, New Size(span, span))
        highlight = Color.Yellow
        hlWidth = 3
        hlPen = New Pen(highlight, hlWidth)
    End Sub

    Public Sub Select_Space(_point As Point)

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
