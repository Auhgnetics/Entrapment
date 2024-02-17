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
        'TO DO:
        'change to load images with pallet
        'change to load images for memory copy use
        Dim imageName As ImageName
        Dim imageDirectory As String
        imageDirectory = My.Resources.dirString
        Dim imageDataFileName As String
        Dim tempImage As Bitmap
        Dim tempImageFile As New IO.StreamReader(imageDirectory)
        For thisImageNumber As Integer = 1 To 10
            imageDataFileName = tempImageFile.ReadLine()
            tempImage = Image.FromFile(imageDataFileName.ToString)
            bitmapList.Add(thisImageNumber, tempImage.Clone())
            tempImage.Dispose()
        Next thisImageNumber
    End Sub
    Public Function Get_Image(i As Integer)
        Return bitmapList(i)
    End Function
End Class
