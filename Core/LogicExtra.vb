
Imports System
Imports System.Collections.Generic
Imports System.Linq

Namespace BousaiBichikuLedger.Core
    Public Module LogicExtra
        Public Function ValidateExtra(e As LedgerEntry) As String
            If e.GetVal("expiry").Trim() = "" Then Return "賞味・使用期限を入力してください。"
            Return ""
        End Function
        Public Function DaysUntilExpiry(e As LedgerEntry, today As DateTime) As Integer
            Dim dt As DateTime
            If Not Util.TryParseDate(e.GetVal("expiry"), dt) Then Return Integer.MaxValue
            Return CInt((dt.Date - today.Date).TotalDays)
        End Function
        Public Function ExpiryStatus(e As LedgerEntry, today As DateTime) As String
            Dim d = DaysUntilExpiry(e, today)
            If d = Integer.MaxValue Then Return "期限未設定"
            If d < 0 Then Return "期限切れ"
            If d <= 30 Then Return "30日以内"
            If d <= 90 Then Return "90日以内"
            Return "余裕あり"
        End Function
        Public Function Summary(entries As List(Of LedgerEntry)) As String
            Dim today = DateTime.Today
            Dim expired = entries.Where(Function(e) ExpiryStatus(e, today) = "期限切れ").Count()
            Dim soon30 = entries.Where(Function(e) ExpiryStatus(e, today) = "30日以内").Count()
            Dim soon90 = entries.Where(Function(e) ExpiryStatus(e, today) = "90日以内").Count()
            Return "全" & entries.Count & "品目 / 期限切れ" & expired & "件 / 30日以内" & soon30 & "件 / 90日以内" & soon90 & "件(買い替えは期限切れと30日以内から)"
        End Function
    End Module
End Namespace
