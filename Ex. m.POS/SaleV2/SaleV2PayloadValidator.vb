Imports Newtonsoft.Json.Linq

Public NotInheritable Class SaleV2PayloadValidator

    Private Sub New()
    End Sub

    Public Shared Function Validate(
        payload As JObject,
        ByRef errMsg As String
    ) As Boolean

        errMsg = ""

        If payload Is Nothing Then
            errMsg = "Payload is empty."
            Return False
        End If

        ' ------------------------------------------------------------
        ' Payload Version
        ' ------------------------------------------------------------
        Dim payloadVersion As Integer =
            GetInt(payload("payloadVersion"))

        If payloadVersion <> 2 Then
            errMsg =
                "Unsupported Sale V2 payload version: " &
                payloadVersion.ToString()
            Return False
        End If

        ' ------------------------------------------------------------
        ' Header
        ' ------------------------------------------------------------
        Dim tenantKey As String =
            GetText(payload("tenantKey"))

        Dim saleNo As String =
            GetText(payload("saleNo"))

        Dim clientRequestId As String =
            GetText(payload("clientRequestId"))

        Dim originMode As String =
            GetText(payload("originMode")).ToUpperInvariant()

        If tenantKey = "" Then
            errMsg = "tenantKey is required."
            Return False
        End If

        If saleNo = "" Then
            errMsg = "saleNo is required."
            Return False
        End If

        Dim requestId As Guid

        If Not Guid.TryParse(clientRequestId, requestId) Then
            errMsg = "clientRequestId is invalid."
            Return False
        End If

        If originMode <> "ONLINE" AndAlso
           originMode <> "OFFLINE" Then

            errMsg = "originMode must be ONLINE or OFFLINE."
            Return False
        End If

        ' ------------------------------------------------------------
        ' Legacy
        ' ------------------------------------------------------------
        Dim legacy As JObject =
            TryCast(payload("legacy"), JObject)

        If legacy Is Nothing Then
            errMsg = "legacy payload is required."
            Return False
        End If

        Dim saleItems As JArray =
            TryCast(legacy("saleItems"), JArray)

        If saleItems Is Nothing OrElse
           saleItems.Count = 0 Then

            errMsg = "legacy.saleItems is required."
            Return False
        End If

        ' ------------------------------------------------------------
        ' V2 Lines
        ' ------------------------------------------------------------
        Dim lines As JArray =
            TryCast(payload("lines"), JArray)

        If lines Is Nothing OrElse
           lines.Count = 0 Then

            errMsg = "lines is required."
            Return False
        End If

        ' Phase 1: one legacy row must map to one V2 line.
        If saleItems.Count <> lines.Count Then
            errMsg =
                "legacy.saleItems count does not match lines count."
            Return False
        End If

        ' ------------------------------------------------------------
        ' Validate Legacy Sale Items
        ' ------------------------------------------------------------
        For i As Integer = 0 To saleItems.Count - 1

            Dim item As JObject =
                TryCast(saleItems(i), JObject)

            If item Is Nothing Then
                errMsg =
                    "Invalid legacy.saleItems[" &
                    i.ToString() & "]."
                Return False
            End If

            Dim itemTenantKey As String =
                GetText(item("tenantKey"))

            Dim itemVNo As String =
                GetText(item("vNo"))

            Dim barcode As String =
                GetText(item("barcode"))

            Dim displayUnit As String =
                GetText(item("displayUnitPriceName"))

            If itemTenantKey = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].tenantKey is required."
                Return False
            End If

            If Not String.Equals(
                itemTenantKey,
                tenantKey,
                StringComparison.OrdinalIgnoreCase) Then

                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].tenantKey mismatch."
                Return False
            End If

            If itemVNo = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].vNo is required."
                Return False
            End If

            If Not String.Equals(
                itemVNo,
                saleNo,
                StringComparison.OrdinalIgnoreCase) Then

                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].vNo mismatch."
                Return False
            End If

            If barcode = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].barcode is required."
                Return False
            End If

            If displayUnit = "" Then
                errMsg =
                    "legacy.saleItems[" & i.ToString() &
                    "].displayUnitPriceName is required."
                Return False
            End If
        Next

        ' ------------------------------------------------------------
        ' Validate V2 Lines
        ' ------------------------------------------------------------
        For i As Integer = 0 To lines.Count - 1

            Dim line As JObject =
                TryCast(lines(i), JObject)

            If line Is Nothing Then
                errMsg =
                    "Invalid lines[" &
                    i.ToString() & "]."
                Return False
            End If

            Dim barcode As String =
                GetText(line("barcode"))

            Dim saleUnit As String =
                GetText(line("saleUnit"))

            If barcode = "" Then
                errMsg =
                    "lines[" & i.ToString() &
                    "].barcode is required."
                Return False
            End If

            If saleUnit = "" Then
                errMsg =
                    "lines[" & i.ToString() &
                    "].saleUnit is required."
                Return False
            End If

            ' --------------------------------------------------------
            ' Verify deterministic Legacy <-> V2 bridge
            ' Barcode + SaleUnit must exist in legacy saleItems.
            ' --------------------------------------------------------
            Dim matched As Boolean = False

            For j As Integer = 0 To saleItems.Count - 1

                Dim legacyItem As JObject =
                    TryCast(saleItems(j), JObject)

                If legacyItem Is Nothing Then Continue For

                Dim legacyBarcode As String =
                    GetText(legacyItem("barcode"))

                Dim legacyUnit As String =
                    GetText(
                        legacyItem("displayUnitPriceName"))

                If String.Equals(
                        barcode,
                        legacyBarcode,
                        StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(
                        saleUnit,
                        legacyUnit,
                        StringComparison.OrdinalIgnoreCase) Then

                    matched = True
                    Exit For
                End If

            Next

            If Not matched Then
                errMsg =
                    "lines[" & i.ToString() &
                    "] cannot match legacy.saleItems by " &
                    "Barcode + SaleUnit."
                Return False
            End If

        Next

        Return True
    End Function


    Private Shared Function GetText(
        token As JToken
    ) As String

        If token Is Nothing OrElse
           token.Type = JTokenType.Null Then

            Return ""
        End If

        Return Convert.ToString(token).Trim()

    End Function

    Private Shared Function GetInt(token As JToken) As Integer
        If token Is Nothing OrElse
           token.Type = JTokenType.Null Then
            Return 0
        End If

        Dim value As Integer

        Integer.TryParse(
            Convert.ToString(token),
            value)

        Return value

    End Function

End Class
'Imports Newtonsoft.Json.Linq

'Public NotInheritable Class SaleV2PayloadValidator

'    Private Sub New()
'    End Sub

'    Public Shared Function Validate(payload As JObject, ByRef errMsg As String) As Boolean
'        errMsg = ""

'        If payload Is Nothing Then
'            errMsg = "Payload is empty."
'            Return False
'        End If

'        Dim payloadVersion As Integer =
'            GetInt(payload("payloadVersion"))

'        If payloadVersion < 2 Then
'            errMsg = "Unsupported Sale V2 payload version."
'            Return False
'        End If

'        Dim tenantKey As String =
'            Convert.ToString(payload("tenantKey")).Trim()

'        Dim saleNo As String =
'            Convert.ToString(payload("saleNo")).Trim()

'        Dim clientRequestId As String =
'            Convert.ToString(payload("clientRequestId")).Trim()

'        If tenantKey = "" Then
'            errMsg = "tenantKey is required."
'            Return False
'        End If

'        If saleNo = "" Then
'            errMsg = "saleNo is required."
'            Return False
'        End If

'        Dim requestId As Guid

'        If Not Guid.TryParse(clientRequestId, requestId) Then
'            errMsg = "clientRequestId is invalid."
'            Return False
'        End If

'        Dim legacy As JObject =
'            TryCast(payload("legacy"), JObject)

'        If legacy Is Nothing Then
'            errMsg = "legacy payload is required."
'            Return False
'        End If

'        Dim saleItems As JArray =
'            TryCast(legacy("saleItems"), JArray)

'        If saleItems Is Nothing OrElse saleItems.Count = 0 Then
'            errMsg = "legacy.saleItems is required."
'            Return False
'        End If

'        For i As Integer = 0 To saleItems.Count - 1

'            Dim item As JObject =
'                TryCast(saleItems(i), JObject)

'            If item Is Nothing Then
'                errMsg = "Invalid legacy.saleItems row."
'                Return False
'            End If

'            If Convert.ToString(item("tenantKey")).Trim() <> tenantKey Then
'                errMsg =
'                    "legacy.saleItems[" & i &
'                    "].tenantKey mismatch."
'                Return False
'            End If

'            If Convert.ToString(item("vNo")).Trim() <> saleNo Then
'                errMsg =
'                    "legacy.saleItems[" & i &
'                    "].vNo mismatch."
'                Return False
'            End If

'            If Convert.ToString(item("barcode")).Trim() = "" Then
'                errMsg =
'                    "legacy.saleItems[" & i &
'                    "].barcode is required."
'                Return False
'            End If

'            If Convert.ToString(
'                item("displayUnitPriceName")).Trim() = "" Then

'                errMsg =
'                    "legacy.saleItems[" & i &
'                    "].displayUnitPriceName is required."

'                Return False
'            End If
'        Next

'        Dim lines As JArray =
'            TryCast(payload("lines"), JArray)

'        If lines Is Nothing OrElse lines.Count = 0 Then
'            errMsg = "lines is required."
'            Return False
'        End If

'        For i As Integer = 0 To lines.Count - 1

'            Dim line As JObject =
'                TryCast(lines(i), JObject)

'            If line Is Nothing Then
'                errMsg = "Invalid lines row."
'                Return False
'            End If

'            If Convert.ToString(line("barcode")).Trim() = "" Then
'                errMsg =
'                    "lines[" & i & "].barcode is required."
'                Return False
'            End If

'            If Convert.ToString(line("saleUnit")).Trim() = "" Then
'                errMsg =
'                    "lines[" & i & "].saleUnit is required."
'                Return False
'            End If
'        Next

'        Return True
'    End Function

'    Private Shared Function GetInt(token As JToken) As Integer
'        If token Is Nothing Then Return 0
'        Dim value As Integer
'        Integer.TryParse(Convert.ToString(token), value)
'        Return value
'    End Function

'End Class