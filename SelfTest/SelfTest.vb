
Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports BousaiBichikuLedger.Core

Namespace BousaiBichikuLedger.SelfTest
    Public Module SelfTestRunner
        Private passed As Integer
        Private failed As Integer
        Private Sub Check(name As String, condition As Boolean)
            If condition Then
                passed += 1 : Console.WriteLine("[PASS] " & name)
            Else
                failed += 1 : Console.WriteLine("[FAIL] " & name)
            End If
        End Sub
        Public Function Run() As Integer
            passed = 0 : failed = 0
            Dim demo = Spec.DemoEntries()
            Check("demo entries exist", demo.Count >= 4)
            Check("demo entries valid", demo.All(Function(e) Logic.Validate(e) = ""))
            Dim empty As New LedgerEntry()
            Check("empty entry invalid", Logic.Validate(empty) <> "")
            Dim json = LedgerStore.SerializeEntries(demo)
            Dim restored = LedgerStore.DeserializeEntries(json)
            Check("json roundtrip count", restored.Count = demo.Count)
            Check("json roundtrip value", restored(0).GetVal(Spec.Fields(0).Key) = demo(0).GetVal(Spec.Fields(0).Key))
            Dim csv = CsvUtil.ToCsv(demo)
            Dim rows = CsvUtil.ParseCsv(csv)
            Check("csv rows", rows.Count = demo.Count + 1)
            Check("csv header", rows(0)(0) = Spec.Fields(0).Label)
            Dim quoted = CsvUtil.ParseCsv("a,""b,c""" & vbLf & "1,2")
            Check("csv quoted comma", quoted(0)(1) = "b,c")
            Check("filter hit", Logic.FilterEntries(demo, demo(0).GetVal(Spec.Fields(0).Key)).Count >= 1)
            Check("filter miss", Logic.FilterEntries(demo, "存在しないキーワードxyz").Count = 0)
            Check("summary non-empty", LogicExtra.Summary(demo).Length > 5)
            Dim tmpDir = Path.Combine(Path.GetTempPath(), Spec.AppName & "-selftest-" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tmpDir)
            Dim dataFile = Path.Combine(tmpDir, "ledger.json")
            LedgerStore.SaveTo(dataFile, demo)
            Check("store save/load", LedgerStore.LoadFrom(dataFile).Count = demo.Count)
            File.WriteAllText(Path.Combine(tmpDir, "report.csv"), "x")
            Check("unique path no overwrite", Util.UniquePath(Path.Combine(tmpDir, "report.csv")).EndsWith("report_2.csv"))
            Check("parse decimal", Util.ParseDecimal("12.5") = 12.5D)
            Check("split semi dedup", Util.SplitSemi("a;b;a").Count = 2)
            
            Dim today = New DateTime(2026, 12, 18)
            Dim expired As New LedgerEntry() : expired.SetVal("item", "x") : expired.SetVal("expiry", "2026-12-01")
            Check("expired status", LogicExtra.ExpiryStatus(expired, today) = "期限切れ")
            Dim soon As New LedgerEntry() : soon.SetVal("item", "y") : soon.SetVal("expiry", "2027-01-10")
            Check("30day status", LogicExtra.ExpiryStatus(soon, today) = "30日以内")
            Dim far As New LedgerEntry() : far.SetVal("item", "z") : far.SetVal("expiry", "2028-01-01")
            Check("far status", LogicExtra.ExpiryStatus(far, today) = "余裕あり")
            Check("days calc", LogicExtra.DaysUntilExpiry(soon, today) = 23)
            Dim noExpiry As New LedgerEntry() : noExpiry.SetVal("item", "w")
            Check("expiry required", Logic.Validate(noExpiry) <> "")

            Console.WriteLine("SELFTEST " & passed & "/" & (passed + failed) & " passed")
            Return If(failed = 0, 0, 1)
        End Function
    End Module
End Namespace
