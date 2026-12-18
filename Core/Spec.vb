
Imports System.Collections.Generic

Namespace BousaiBichikuLedger.Core
    Public Module Spec
        Public Const AppName As String = "BousaiBichikuLedger"
        Public Const Title As String = "防災備蓄・賞味期限台帳"
        Public Const HasInventoryPanel As Boolean = False
        Public ReadOnly Fields As FieldSpec() = New FieldSpec() {
                New FieldSpec("item", "品目", "text", New String() {}),
                New FieldSpec("category", "区分", "combo", New String() {"水", "食料", "衛生用品", "電池・電源", "医薬品", "その他"}),
                New FieldSpec("qty", "数量", "number", New String() {}),
                New FieldSpec("unit", "単位", "text", New String() {}),
                New FieldSpec("expiry", "賞味・使用期限", "date", New String() {}),
                New FieldSpec("location", "保管場所", "text", New String() {}),
                New FieldSpec("memo", "メモ", "text", New String() {})}
        Public Function DemoEntries() As List(Of LedgerEntry)
            Dim result As New List(Of LedgerEntry)()
            Dim e As LedgerEntry
            e = New LedgerEntry() : e.SetVal("item", "保存水 2L") : e.SetVal("category", "水") : e.SetVal("qty", "12") : e.SetVal("unit", "本") : e.SetVal("expiry", "2027-06-30") : e.SetVal("location", "玄関収納") : e.SetVal("memo", "家族分") : result.Add(e)
            e = New LedgerEntry() : e.SetVal("item", "アルファ米(五目)") : e.SetVal("category", "食料") : e.SetVal("qty", "20") : e.SetVal("unit", "食") : e.SetVal("expiry", "2027-03-31") : e.SetVal("location", "押入れ") : e.SetVal("memo", "") : result.Add(e)
            e = New LedgerEntry() : e.SetVal("item", "レトルトカレー") : e.SetVal("category", "食料") : e.SetVal("qty", "10") : e.SetVal("unit", "個") : e.SetVal("expiry", "2026-12-28") : e.SetVal("location", "キッチン棚") : e.SetVal("memo", "期限が近い") : result.Add(e)
            e = New LedgerEntry() : e.SetVal("item", "乾電池 単3") : e.SetVal("category", "電池・電源") : e.SetVal("qty", "24") : e.SetVal("unit", "本") : e.SetVal("expiry", "2028-01-31") : e.SetVal("location", "防災バッグ") : e.SetVal("memo", "") : result.Add(e)
            e = New LedgerEntry() : e.SetVal("item", "ウェットティッシュ") : e.SetVal("category", "衛生用品") : e.SetVal("qty", "6") : e.SetVal("unit", "個") : e.SetVal("expiry", "2026-11-30") : e.SetVal("location", "防災バッグ") : e.SetVal("memo", "期限切れ例") : result.Add(e)
            e = New LedgerEntry() : e.SetVal("item", "カセットボンベ") : e.SetVal("category", "その他") : e.SetVal("qty", "6") : e.SetVal("unit", "本") : e.SetVal("expiry", "2029-05-31") : e.SetVal("location", "物置") : e.SetVal("memo", "火気注意") : result.Add(e)
            Return result
        End Function
    End Module
End Namespace
