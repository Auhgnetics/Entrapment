Public Class Class_Game
    Enum State As Short
        Stopped
        Running
        Paused
    End Enum
    Private currentState As State
    Private Deck As Class_Deck
    Public Property GameState() As State
        Get
            Return currentState
        End Get
        Set(value As State)
            currentState = value
        End Set
    End Property




End Class
