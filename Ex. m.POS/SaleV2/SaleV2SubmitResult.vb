Public Enum SaleV2SubmitState
    Success = 1
    BusinessError = 2
    NetworkFailure = 3
End Enum

Public Class SaleV2SubmitResult
    Public Property State As SaleV2SubmitState
    Public Property HttpStatus As Integer
    Public Property Message As String
    Public Property ResponseBody As String

    Public Property SaleId As Long
    Public Property SaleNo As String
    Public Property AlreadyPosted As Boolean

    Public ReadOnly Property IsSuccess As Boolean
        Get
            Return State = SaleV2SubmitState.Success
        End Get
    End Property

    Public ReadOnly Property ShouldQueueOffline As Boolean
        Get
            Return State = SaleV2SubmitState.NetworkFailure
        End Get
    End Property
End Class