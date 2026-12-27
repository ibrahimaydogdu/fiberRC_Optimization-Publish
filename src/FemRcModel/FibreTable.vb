Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq

'Steel-fibre post-cracking residual flexural tensile strengths fR1 / fR3 (MPa, EN 14651 CMOD1 / CMOD3) as a function of
'fibre type, concrete class and dose.
'
'PUBLISHED TEMPLATE: the measured fR1/fR3 table used in the study comes from confidential manufacturer test data and is NOT part of
'this repository. The interface below is unchanged, but the table is EMPTY. Consequences:
'  * Plain (fibre-free) scenarios (dose = 0) run normally; no table access happens.
'  * Fibre scenarios (dose > 0) throw an InvalidOperationException until you supply your OWN EN 14651 data, either
'      - by calling FibreTable.LoadFromCsv(path) once at start-up, or
'      - by setting the environment variable FIBRE_TABLE_CSV to the path of a CSV file.
'    CSV format (UTF-8, '.' decimal separator, header optional):   type,fck,dose_kg_m3,fR1_MPa,fR3_MPa
'    e.g.                                                          TypeA,30,20,<fR1>,<fR3>
'    Rows with the same (type, fck) must be listed in increasing dose; between doses fR1 and fR3 are linearly interpolated,
'    doses outside the supplied range are infeasible (no extrapolation). Fibre type names are free labels ("TypeA", "TypeB").
'Results obtained with your data will differ from the published paper figures; see README.md (reproducibility limits).
Public Module FibreTable
    Public Structure FibreGrid
        Public Doses() As Double
        Public FR1() As Double
        Public FR3() As Double
    End Structure

    Private ReadOnly Grids As New Dictionary(Of String, FibreGrid)
    Private envChecked As Boolean = False

    'True once a user-supplied table has been loaded.
    Public ReadOnly Property IsPopulated As Boolean
        Get
            EnsureLoaded()
            Return Grids.Count > 0
        End Get
    End Property

    Private Sub EnsureLoaded()
        If envChecked Then Return
        envChecked = True
        Dim p As String = Environment.GetEnvironmentVariable("FIBRE_TABLE_CSV")
        If Not String.IsNullOrEmpty(p) AndAlso File.Exists(p) Then LoadFromCsv(p)
    End Sub

    'Load a user-supplied table (replaces any previous content). Columns: type,fck,dose_kg_m3,fR1_MPa,fR3_MPa
    Public Sub LoadFromCsv(path As String)
        envChecked = True
        Dim tmp As New Dictionary(Of String, List(Of Double())) 'key -> rows (dose, fR1, fR3)
        Dim ci = CultureInfo.InvariantCulture
        For Each raw In File.ReadAllLines(path)
            Dim line = raw.Trim()
            If line.Length = 0 OrElse line.StartsWith("#") Then Continue For
            Dim c = line.Split(","c)
            If c.Length < 5 Then Continue For
            Dim fck, dose, r1, r3 As Double
            If Not Double.TryParse(c(1).Trim(), NumberStyles.Float, ci, fck) Then Continue For 'header row
            dose = Double.Parse(c(2).Trim(), ci) : r1 = Double.Parse(c(3).Trim(), ci) : r3 = Double.Parse(c(4).Trim(), ci)
            Dim key As String = c(0).Trim() & "_C" & CInt(Math.Round(fck)).ToString()
            If Not tmp.ContainsKey(key) Then tmp(key) = New List(Of Double())
            tmp(key).Add({dose, r1, r3})
        Next
        Grids.Clear()
        For Each kv In tmp
            Dim rows = kv.Value.OrderBy(Function(r) r(0)).ToList()
            Grids(kv.Key) = Make(rows.Select(Function(r) r(0)).ToArray(), rows.Select(Function(r) r(1)).ToArray(), rows.Select(Function(r) r(2)).ToArray())
        Next
    End Sub

    Private Function Make(d() As Double, r1() As Double, r3() As Double) As FibreGrid
        Return New FibreGrid With {.Doses = d, .FR1 = r1, .FR3 = r3}
    End Function

    Private Sub RequireTable()
        If Not IsPopulated Then
            Throw New InvalidOperationException("Fibre fR1/fR3 table is not available in this published build. " &
                "Supply your own EN 14651 data via FibreTable.LoadFromCsv(path) or the FIBRE_TABLE_CSV environment variable (see README.md), " &
                "or run the plain (fibre-free) scenario.")
        End If
    End Sub

    'type: free label (e.g. "TypeA"); fck: concrete class in MPa. ok = False when the class/dose is not covered by the supplied grid.
    Public Function Lookup(fibreType As String, fck As Double, dose As Double, ByRef fr1 As Double, ByRef fr3 As Double) As Boolean
        RequireTable()
        fr1 = 0.0 : fr3 = 0.0
        Dim key As String = fibreType & "_C" & CInt(Math.Round(fck)).ToString()
        If Not Grids.ContainsKey(key) Then Return False
        Dim g = Grids(key)
        Dim n As Integer = g.Doses.Length
        If dose < g.Doses(0) - 1.0E-9 OrElse dose > g.Doses(n - 1) + 1.0E-9 Then Return False
        If n = 1 Then
            fr1 = g.FR1(0) : fr3 = g.FR3(0) : Return True
        End If
        For i As Integer = 0 To n - 2
            If dose <= g.Doses(i + 1) + 1.0E-9 Then
                Dim t As Double = (dose - g.Doses(i)) / (g.Doses(i + 1) - g.Doses(i))
                fr1 = g.FR1(i) + t * (g.FR1(i + 1) - g.FR1(i))
                fr3 = g.FR3(i) + t * (g.FR3(i + 1) - g.FR3(i))
                Return True
            End If
        Next
        Return False
    End Function

    Public Function DoseRange(fibreType As String, fck As Double, ByRef lo As Double, ByRef hi As Double) As Boolean
        RequireTable()
        Dim key As String = fibreType & "_C" & CInt(Math.Round(fck)).ToString()
        If Not Grids.ContainsKey(key) Then Return False
        lo = Grids(key).Doses(0) : hi = Grids(key).Doses(Grids(key).Doses.Length - 1)
        Return True
    End Function

    'BeamFibre for the evaluator; Nothing for dose 0 (plain RC). ok = False if outside the grid.
    'fRScale multiplies the tabulated fR1 and fR3 (sensitivity factor, 1.0 = as supplied).
    Public Function MakeBeamFibre(fibreType As String, fck As Double, dose As Double, ByRef ok As Boolean, Optional fRScale As Double = 1.0) As BeamFibre
        ok = True
        If dose <= 0.0 Then Return Nothing
        Dim a As Double, b As Double
        ok = Lookup(fibreType, fck, dose, a, b)
        If Not ok Then Return Nothing
        Return New BeamFibre With {.Params = New RcCore.SfrcParams With {.FR1 = a * fRScale, .FR3 = b * fRScale}, .DoseKgM3 = dose}
    End Function
End Module
