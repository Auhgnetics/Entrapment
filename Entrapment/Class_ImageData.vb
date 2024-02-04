Public Class Class_ImageData
    Private gameBitmap As Bitmap
    Public bitmapList As New List(Of Bitmap)

    Public Sub Load_Bitmaps()
        Dim dir As String
        dir = My.Resources.dirString
        Dim myFile As String
        Dim tempImage As Bitmap
        Dim tempFile As New IO.StreamReader(dir)
        For thisFile As Integer = 1 To 10
            myFile = tempFile.ReadLine()
            tempImage = Image.FromFile(myFile.ToString)
            bitmapList.Add(tempImage.Clone())
            tempImage.Dispose()
        Next thisFile
    End Sub
    Public Function Get_Image(i As Integer)
        Return bitmapList(i)
    End Function
End Class
