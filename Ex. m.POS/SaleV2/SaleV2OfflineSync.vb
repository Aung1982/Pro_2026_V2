Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Module SaleV2OfflineSync

    Public Sub SyncPending()

        SaleV2OfflineQueue.EnsureSchema()

        Do
            Dim row As PendingSaleRow = GetNextPending()
            If row Is Nothing Then Exit Do

            Dim payload As JObject

            Try
                payload = JObject.Parse(row.Payload)
            Catch ex As Exception
                MarkFailed(
                    row.AID,
                    "Invalid V2Payload: " & ex.Message)

                Continue Do
            End Try

            Dim validationError As String = ""

            If Not SaleV2PayloadValidator.Validate(
                payload,
                validationError) Then

                MarkFailed(
                    row.AID,
                    "QUEUE_VALIDATION: " & validationError)

                Continue Do
            End If

            payload("originMode") = "OFFLINE"

            Dim result As SaleV2SubmitResult =
                SaleV2ApiClient.PostSale(payload)

            Select Case result.State

                Case SaleV2SubmitState.Success

                    DeletePending(row.AID)

                Case SaleV2SubmitState.BusinessError

                    MarkFailed(
                        row.AID,
                        result.Message)

                    Exit Do

                Case SaleV2SubmitState.NetworkFailure

                    MarkRetry(
                        row.AID,
                        result.Message)

                    Exit Do

            End Select
        Loop

    End Sub


    Private Function GetNextPending() As PendingSaleRow

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()

            Const sql As String =
                "SELECT AID,V2ClientRequestId,V2Payload " &
                "FROM TblOffSale " &
                "WHERE V2Payload IS NOT NULL " &
                "AND IFNULL(V2QueueStatus,'PENDING') IN ('PENDING','RETRY') " &
                "ORDER BY AID ASC LIMIT 1;"

            Using cmd As New SQLiteCommand(sql, con)

                Using rd As SQLiteDataReader = cmd.ExecuteReader()

                    If Not rd.Read() Then
                        Return Nothing
                    End If

                    Return New PendingSaleRow With {
                        .AID = Convert.ToInt64(rd("AID")),
                        .ClientRequestId =
                            Convert.ToString(rd("V2ClientRequestId")),
                        .Payload =
                            Convert.ToString(rd("V2Payload"))
                    }

                End Using

            End Using

        End Using

    End Function


    Private Sub DeletePending(ByVal aid As Long)

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()

            Using cmd As New SQLiteCommand(
                "DELETE FROM TblOffSale WHERE AID=@AID;",
                con)

                cmd.Parameters.AddWithValue("@AID", aid)
                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub


    Private Sub MarkFailed(
        ByVal aid As Long,
        ByVal message As String)

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()

            Const sql As String =
                "UPDATE TblOffSale SET " &
                "V2QueueStatus='FAILED'," &
                "V2LastAttemptAt=@AttemptAt," &
                "V2RetryCount=IFNULL(V2RetryCount,0)+1," &
                "V2LastError=@Err " &
                "WHERE AID=@AID;"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue(
                    "@AttemptAt",
                    DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss"))

                cmd.Parameters.AddWithValue(
                    "@Err",
                    message)

                cmd.Parameters.AddWithValue(
                    "@AID",
                    aid)

                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub


    Private Sub MarkRetry(
        ByVal aid As Long,
        ByVal message As String)

        Using con As New SQLiteConnection(SqLiteconnString)
            con.Open()

            Const sql As String =
                "UPDATE TblOffSale SET " &
                "V2QueueStatus='RETRY'," &
                "V2LastAttemptAt=@AttemptAt," &
                "V2RetryCount=IFNULL(V2RetryCount,0)+1," &
                "V2LastError=@Err " &
                "WHERE AID=@AID;"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue(
                    "@AttemptAt",
                    DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss"))

                cmd.Parameters.AddWithValue(
                    "@Err",
                    message)

                cmd.Parameters.AddWithValue(
                    "@AID",
                    aid)

                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub


    Private Class PendingSaleRow
        Public Property AID As Long
        Public Property ClientRequestId As String
        Public Property Payload As String
    End Class

End Module