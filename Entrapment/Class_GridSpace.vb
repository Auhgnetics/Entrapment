Imports Entrapment.Class_Tile

Public Class Class_GridSpace
    Public gridPoint As Point
    Public gridRect As Rectangle
    Public selected As Boolean
    Public backcolor As Color
    Public highlight As Color

    Public Sub New(ByVal _point As Point, ByVal span As Integer)
        MyBase.New()
        ' Initailize each Tile object using an iterator
        gridRect = New Rectangle(_point, New Size(span, span))
        highlight = Drawing.Color.LimeGreen
    End Sub

    Public Sub DrawSpace(g As Graphics)

    End Sub

    ' Deconstructor???
End Class
