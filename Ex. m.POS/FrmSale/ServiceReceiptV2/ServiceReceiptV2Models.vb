Imports System
Imports System.Collections.Generic
Imports Newtonsoft.Json

Public Class ServiceReceiptV2PostRequest
    <JsonProperty("tenantKey")>
    Public Property TenantKey As String

    <JsonProperty("receiptNo")>
    Public Property ReceiptNo As String

    <JsonProperty("clientRequestId")>
    Public Property ClientRequestId As Guid

    <JsonProperty("receiptDate")>
    Public Property ReceiptDate As DateTime

    <JsonProperty("storeName")>
    Public Property StoreName As String

    <JsonProperty("customerId")>
    Public Property CustomerId As Integer?

    <JsonProperty("customerName")>
    Public Property CustomerName As String

    <JsonProperty("customerPhone")>
    Public Property CustomerPhone As String

    <JsonProperty("customerAddress")>
    Public Property CustomerAddress As String

    <JsonProperty("expectedDate")>
    Public Property ExpectedDate As DateTime?

    <JsonProperty("receivedBy")>
    Public Property ReceivedBy As String

    <JsonProperty("assignedStaff")>
    Public Property AssignedStaff As String

    <JsonProperty("remark")>
    Public Property Remark As String

    <JsonProperty("parentServiceReceiptId")>
    Public Property ParentServiceReceiptId As Long?

    <JsonProperty("reworkReason")>
    Public Property ReworkReason As String

    <JsonProperty("createdBy")>
    Public Property CreatedBy As String

    <JsonProperty("device")>
    Public Property Device As String

    <JsonProperty("items")>
    Public Property Items As List(Of ServiceReceiptV2ItemRequest)
End Class

Public Class ServiceReceiptV2ItemRequest
    <JsonProperty("lineNumber")>
    Public Property LineNumber As Integer

    <JsonProperty("itemName")>
    Public Property ItemName As String

    <JsonProperty("deviceType")>
    Public Property DeviceType As String

    <JsonProperty("brand")>
    Public Property Brand As String

    <JsonProperty("model")>
    Public Property Model As String

    <JsonProperty("color")>
    Public Property Color As String

    <JsonProperty("serialNo")>
    Public Property SerialNo As String

    <JsonProperty("imei1")>
    Public Property IMEI1 As String

    <JsonProperty("imei2")>
    Public Property IMEI2 As String

    <JsonProperty("quantity")>
    Public Property Quantity As Decimal

    <JsonProperty("problemDescription")>
    Public Property ProblemDescription As String

    <JsonProperty("accessories")>
    Public Property Accessories As String

    <JsonProperty("physicalCondition")>
    Public Property PhysicalCondition As String

    <JsonProperty("customerRemark")>
    Public Property CustomerRemark As String
End Class

Public Class ServiceReceiptV2PostResponse
    <JsonProperty("serviceReceiptId")>
    Public Property ServiceReceiptId As Long

    <JsonProperty("receiptNo")>
    Public Property ReceiptNo As String

    <JsonProperty("serviceStatus")>
    Public Property ServiceStatus As String

    <JsonProperty("financialStatus")>
    Public Property FinancialStatus As String

    <JsonProperty("alreadyPosted")>
    Public Property AlreadyPosted As Boolean
End Class

Public Class ServiceReceiptV2ApiError
    <JsonProperty("code")>
    Public Property Code As String

    <JsonProperty("message")>
    Public Property Message As String

    <JsonProperty("sqlNumber")>
    Public Property SqlNumber As Integer?
End Class


' ============================
' Phase 2 - List / Status DTOs
' ============================

Public Class ServiceReceiptV2ListRow
    <JsonProperty("serviceReceiptId")>
    Public Property ServiceReceiptId As Long

    <JsonProperty("receiptNo")>
    Public Property ReceiptNo As String

    <JsonProperty("receiptDate")>
    Public Property ReceiptDate As DateTime

    <JsonProperty("storeName")>
    Public Property StoreName As String

    <JsonProperty("customerId")>
    Public Property CustomerId As Integer?

    <JsonProperty("customerNameSnapshot")>
    Public Property CustomerNameSnapshot As String

    <JsonProperty("customerPhoneSnapshot")>
    Public Property CustomerPhoneSnapshot As String

    <JsonProperty("serviceStatus")>
    Public Property ServiceStatus As String

    <JsonProperty("financialStatus")>
    Public Property FinancialStatus As String

    <JsonProperty("expectedDate")>
    Public Property ExpectedDate As DateTime?

    <JsonProperty("completedDate")>
    Public Property CompletedDate As DateTime?

    <JsonProperty("deliveredDate")>
    Public Property DeliveredDate As DateTime?

    <JsonProperty("receivedBy")>
    Public Property ReceivedBy As String

    <JsonProperty("assignedStaff")>
    Public Property AssignedStaff As String

    <JsonProperty("deliveredBy")>
    Public Property DeliveredBy As String

    <JsonProperty("remark")>
    Public Property Remark As String

    <JsonProperty("itemCount")>
    Public Property ItemCount As Integer

    <JsonProperty("itemSummary")>
    Public Property ItemSummary As String

    <JsonProperty("linkedSaleCount")>
    Public Property LinkedSaleCount As Integer

    <JsonProperty("latestSaleNo")>
    Public Property LatestSaleNo As String
End Class

Public Class ServiceReceiptV2ChangeStatusRequest
    <JsonProperty("tenantKey")>
    Public Property TenantKey As String

    <JsonProperty("newStatus")>
    Public Property NewStatus As String

    <JsonProperty("changedBy")>
    Public Property ChangedBy As String

    <JsonProperty("remark")>
    Public Property Remark As String
End Class

Public Class ServiceReceiptV2StatusResponse
    <JsonProperty("serviceReceiptId")>
    Public Property ServiceReceiptId As Long

    <JsonProperty("receiptNo")>
    Public Property ReceiptNo As String

    <JsonProperty("serviceStatus")>
    Public Property ServiceStatus As String

    <JsonProperty("financialStatus")>
    Public Property FinancialStatus As String

    <JsonProperty("expectedDate")>
    Public Property ExpectedDate As DateTime?

    <JsonProperty("completedDate")>
    Public Property CompletedDate As DateTime?

    <JsonProperty("deliveredDate")>
    Public Property DeliveredDate As DateTime?

    <JsonProperty("cancelledDate")>
    Public Property CancelledDate As DateTime?

    <JsonProperty("receivedBy")>
    Public Property ReceivedBy As String

    <JsonProperty("assignedStaff")>
    Public Property AssignedStaff As String

    <JsonProperty("deliveredBy")>
    Public Property DeliveredBy As String
End Class
