Imports System

' One-shot context used only when Sale is started from a READY Service Receipt.
' It is deliberately NOT persisted as a separate local service job queue.
' The ServiceReceiptId is copied into the normal Sale V2 payload and therefore
' survives the existing SaleV2OfflineQueue when connectivity drops mid-save.
Public Module ServiceReceiptSaleV2Context

    Public Property ServiceReceiptId As Long = 0
    Public Property ReceiptNo As String = ""
    Public Property CustomerId As Integer = 0
    Public Property CustomerName As String = ""
    Public Property ItemSummary As String = ""
    Public Property StartedAt As DateTime? = Nothing

    Public ReadOnly Property HasPendingReceipt As Boolean
        Get
            Return ServiceReceiptId > 0
        End Get
    End Property

    Public Sub BeginReceiptSale(receiptId As Long,
                                receiptNo As String,
                                customerId As Integer,
                                customerName As String,
                                itemSummary As String)
        If receiptId <= 0 Then
            Throw New ArgumentException("ServiceReceiptId မမှန်ပါ။")
        End If

        ServiceReceiptId = receiptId
        ServiceReceiptSaleV2Context.ReceiptNo = If(receiptNo, "").Trim()
        ServiceReceiptSaleV2Context.CustomerId = customerId
        ServiceReceiptSaleV2Context.CustomerName = If(customerName, "").Trim()
        ServiceReceiptSaleV2Context.ItemSummary = If(itemSummary, "").Trim()
        StartedAt = DateTime.Now
    End Sub

    Public Sub Clear()
        ServiceReceiptId = 0
        ReceiptNo = ""
        CustomerId = 0
        CustomerName = ""
        ItemSummary = ""
        StartedAt = Nothing
    End Sub

End Module

'Imports System

'' One-shot context used only when Sale is started from a READY Service Receipt.
'' It is deliberately NOT persisted as a separate local service job queue.
'' The ServiceReceiptId is copied into the normal Sale V2 payload and therefore
'' survives the existing SaleV2OfflineQueue when connectivity drops mid-save.
'Public Module ServiceReceiptSaleV2Context

'    Public Property ServiceReceiptId As Long = 0
'    Public Property ReceiptNo As String = ""
'    Public Property CustomerId As Integer = 0
'    Public Property CustomerName As String = ""
'    Public Property StartedAt As DateTime? = Nothing

'    Public ReadOnly Property HasPendingReceipt As Boolean
'        Get
'            Return ServiceReceiptId > 0
'        End Get
'    End Property

'    Public Sub BeginReceiptSale(receiptId As Long,
'                                receiptNo As String,
'                                customerId As Integer,
'                                customerName As String)
'        If receiptId <= 0 Then
'            Throw New ArgumentException("ServiceReceiptId မမှန်ပါ။")
'        End If

'        ServiceReceiptId = receiptId
'        ServiceReceiptSaleV2Context.ReceiptNo = If(receiptNo, "").Trim()
'        ServiceReceiptSaleV2Context.CustomerId = customerId
'        ServiceReceiptSaleV2Context.CustomerName = If(customerName, "").Trim()
'        StartedAt = DateTime.Now
'    End Sub

'    Public Sub Clear()
'        ServiceReceiptId = 0
'        ReceiptNo = ""
'        CustomerId = 0
'        CustomerName = ""
'        StartedAt = Nothing
'    End Sub

'End Module
