Public Class Class_ImageData
    Private gameBitmap As Bitmap
    ' Need to be public?
    Public bitmapList As New SortedList(Of Integer, Bitmap)
    Public Enum ImageName As Integer
        One
        Two
        Three
        Four
        Five
        Six
        Seven
        Eight
        Nine
        Ten
    End Enum

    Public Sub Load_Bitmaps()
        Dim IMGNAME As ImageName
        Dim dir As String
        Dir = My.Resources.dirString
        Dim myFile As String
        Dim tempImage As Bitmap
        Dim tempFile As New IO.StreamReader(Dir)
        For thisFile As Integer = 1 To 10
            myFile = tempFile.ReadLine()
            tempImage = Image.FromFile(myFile.ToString)
            bitmapList.Add(thisFile, tempImage.Clone())
            tempImage.Dispose()
        Next thisFile
    End Sub
    Public Function Get_Image(i As Integer)
        Return bitmapList(i)
    End Function
End Class
