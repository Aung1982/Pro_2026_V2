Imports Newtonsoft.Json.Linq

Public Module SaleV2Submitter

    Public Function Submit(
        ByVal sale As SaleV2PostData
    ) As SaleV2SubmitResult

        If sale Is Nothing Then
            Throw New ArgumentNullException(NameOf(sale))
        End If

        'ClientRequestId must be generated once.
        If sale.ClientRequestId = Guid.Empty Then
            sale.ClientRequestId = Guid.NewGuid()
        End If

        Dim payload As JObject =
            SaleV2PayloadBuilder.BuildRequest(sale)

        'Already offline.
        If Intr_Condi = False Then
            payload("originMode") = "OFFLINE"

            SaleV2OfflineQueue.Queue(payload)

            Return New SaleV2SubmitResult With {
                .State = SaleV2SubmitState.Success,
                .HttpStatus = 0,
                .SaleNo = sale.SaleNo,
                .Message = "Offline Sale queue ထဲသိမ်းပြီးပါပြီ။"
            }
        End If

        'Normal online sale.
        payload("originMode") = "ONLINE"

        Dim result As SaleV2SubmitResult =
            SaleV2ApiClient.PostSale(payload)

        Select Case result.State

            Case SaleV2SubmitState.Success
                Return result

            Case SaleV2SubmitState.BusinessError
                'IMPORTANT:
                'Do NOT queue 400/409/500 HTTP responses.
                Return result

            Case SaleV2SubmitState.NetworkFailure

                'Cloud may actually have committed and response was lost.
                'Queue EXACT SAME ClientRequestId + payload.
                payload("originMode") = "OFFLINE"

                SaleV2OfflineQueue.Queue(payload)

                Return New SaleV2SubmitResult With {
                    .State = SaleV2SubmitState.Success,
                    .HttpStatus = 0,
                    .SaleNo = sale.SaleNo,
                    .Message =
                        "Network response မရသောကြောင့် " &
                        "Offline Sale queue ထဲသိမ်းထားပါသည်။"
                }

            Case Else
                Return result
        End Select
    End Function

End Module