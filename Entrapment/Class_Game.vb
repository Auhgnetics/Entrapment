Public Class Class_Game
    Enum State As Short
        Stopped
        Running
        Paused
    End Enum
    Private currentState As State
    Public Property GameState() As State
        Get
            Return currentState
        End Get
        Set(value As State)
            currentState = value
        End Set
    End Property

    Public Sub Start_Game()
        currentState = State.Running
    End Sub
    Public Sub Pause_Game()
        currentState = State.Paused
    End Sub
    Public Sub Stop_Game()
        currentState = State.Paused
    End Sub

End Class
