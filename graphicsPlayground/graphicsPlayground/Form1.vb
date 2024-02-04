Imports System.ComponentModel

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .Text = "David's Graphics Engine"
            .DoubleBuffered = True
        End With
    End Sub

    Private Sub g_Close_MouseUp(sender As Object, e As MouseEventArgs) Handles g_Close.MouseUp
        If e.Button = MouseButtons.Left Then
            Close_to_System()
        Else
            Exit Sub
        End If
    End Sub
    Private Sub Close_to_System()
        If MsgBox("Close to System?", MsgBoxStyle.YesNo, "Exit Prompt") = MsgBoxResult.Yes Then
            End
        Else
            Exit Sub
        End If
    End Sub

    Private Sub Form1_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Close_to_System()
    End Sub

    Private Sub g_Fullscreen_CheckedChanged(sender As Object, e As EventArgs) Handles g_Fullscreen.CheckedChanged
        If g_Fullscreen.Checked Then
            Me.WindowState = FormWindowState.Maximized
        Else
            Me.WindowState = FormWindowState.Normal
        End If
    End Sub
End Class
