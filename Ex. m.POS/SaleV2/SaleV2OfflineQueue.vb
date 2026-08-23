Imports System.Data.SQLite
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Module SaleV2OfflineQueue

    Private _schemaReady As Boolean = False
    Private ReadOnly _schemaLock As New Object()


    Public Sub EnsureSchema()
        SyncLock _schemaLock
            If _schemaReady Then Exit Sub

            Using con As New SQLiteConnection(SqLiteconnString)
                con.Open()

                EnsureColumn(con, "TblOffSale", "V2ClientRequestId", "TEXT")
                EnsureColumn(con, "TblOffSale", "V2Payload", "TEXT")
                EnsureColumn(con, "TblOffSale", "V2QueueStatus", "TEXT NOT NULL DEFAULT 'PENDING'")
                EnsureColumn(con, "TblOffSale", "V2CreatedAt", "TEXT")
                EnsureColumn(con, "TblOffSale", "V2LastAttemptAt", "TEXT")
                EnsureColumn(con, "TblOffSale", "V2RetryCount", "INTEGER NOT NULL DEFAULT 0")
                EnsureColumn(con, "TblOffSale", "V2LastError", "TEXT")
                EnsureColumn(con, "TblOffSale", "V2OriginMode", "TEXT NOT NULL DEFAULT 'OFFLINE'")
                Using cmd As New SQLiteCommand(
                    "CREATE UNIQUE INDEX IF NOT EXISTS " &
                    "UX_TblOffSale_V2ClientRequestId " &
                    "ON TblOffSale(V2ClientRequestId) " &
                    "WHERE V2ClientRequestId IS NOT NULL;", con)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            _schemaReady = True
        End SyncLock
    End Sub

    Private Sub EnsureColumn(
        ByVal con As SQLiteConnection,
        ByVal tableName As String,
        ByVal columnName As String,
        ByVal definition As String
    )

        Dim exists As Boolean = False

        Using cmd As New SQLiteCommand(
            "PRAGMA table_info(" & tableName & ");",
            con)

            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                While rd.Read()
                    If String.Equals(
                        Convert.ToString(rd("name")),
                        columnName,
                        StringComparison.OrdinalIgnoreCase) Then

                        exists = True
                        Exit While
                    End If
                End While
            End Using
        End Using

        If exists Then Exit Sub

        Using cmd As New SQLiteCommand(
            "ALTER TABLE " & tableName &
            " ADD COLUMN " & columnName &
            " " & definition & ";",
            con)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub Queue(ByVal payload As JObject)

        If payload Is Nothing Then
            Throw New ArgumentNullException(NameOf(payload))
        End If

        EnsureSchema()

        ' Queued Sale must always reach Cloud as OFFLINE-origin.
        payload("originMode") = "OFFLINE"

        ' --------------------------------------------------------
        ' Validate BEFORE writing anything to SQLite.
        ' --------------------------------------------------------
        Dim errMsg As String = ""

        If Not SaleV2PayloadValidator.Validate(
        payload,
        errMsg) Then

            Throw New InvalidOperationException(
            "Sale V2 offline queue rejected: " & errMsg)
        End If

        Dim clientRequestId As String =
        Convert.ToString(
            payload("clientRequestId")).Trim()

        Dim saleNo As String =
        Convert.ToString(
            payload("saleNo")).Trim()

        Dim json As String =
        payload.ToString(Formatting.None)

        Using con As New SQLiteConnection(SqLiteconnString)

            con.Open()

            Using tran As SQLiteTransaction =
            con.BeginTransaction()

                Try

                    ' ------------------------------------------------
                    ' Same ClientRequestId must never create
                    ' another offline queue row.
                    ' ------------------------------------------------
                    Dim existingAID As Long = 0

                    Using chk As New SQLiteCommand(
                    "SELECT IFNULL(AID,0) " &
                    "FROM TblOffSale " &
                    "WHERE V2ClientRequestId=@RequestId " &
                    "LIMIT 1;",
                    con,
                    tran)

                        chk.Parameters.AddWithValue(
                        "@RequestId",
                        clientRequestId)

                        Dim value As Object =
                        chk.ExecuteScalar()

                        If value IsNot Nothing AndAlso
                       value IsNot DBNull.Value Then

                            existingAID =
                            Convert.ToInt64(value)

                        End If

                    End Using

                    If existingAID > 0 Then

                        ' Keep original payload exactly as queued.
                        tran.Commit()
                        Exit Sub

                    End If

                    ' ------------------------------------------------
                    ' Insert new queue row.
                    ' ------------------------------------------------
                    Using cmd As New SQLiteCommand(
                    "INSERT INTO TblOffSale " &
                    "(VrNo,V2ClientRequestId,V2Payload," &
                    " V2QueueStatus,V2CreatedAt," &
                    " V2RetryCount,V2OriginMode) " &
                    "VALUES " &
                    "(@VrNo,@RequestId,@Payload," &
                    " 'PENDING',@CreatedAt,0,'OFFLINE');",
                    con,
                    tran)

                        cmd.Parameters.AddWithValue(
                        "@VrNo",
                        saleNo)

                        cmd.Parameters.AddWithValue(
                        "@RequestId",
                        clientRequestId)

                        cmd.Parameters.AddWithValue(
                        "@Payload",
                        json)

                        cmd.Parameters.AddWithValue(
                        "@CreatedAt",
                        DateTime.Now.ToString(
                            "yyyy-MM-dd HH:mm:ss"))

                        cmd.ExecuteNonQuery()

                    End Using

                    tran.Commit()

                Catch

                    Try
                        tran.Rollback()
                    Catch
                    End Try

                    Throw

                End Try

            End Using

        End Using

    End Sub

End Module