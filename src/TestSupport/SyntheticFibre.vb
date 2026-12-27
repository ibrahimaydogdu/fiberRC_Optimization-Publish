Imports System
Imports System.IO
Imports System.Text

'SYNTHETIC fR1/fR3 table for the unit tests ONLY. The values are linear in dose (fR1 = 0.08 dose, fR3 = 0.10 dose, MPa) and are NOT
'measured data and NOT representative of any fibre product. They only let the code paths of the fibre branch run in the tests.
'Numerical results of the fibre tests therefore differ from those obtained with real EN 14651 data.
Public Module SyntheticFibre
    Public ReadOnly Property Fr1PerDose As Double = 0.08
    Public ReadOnly Property Fr3PerDose As Double = 0.1

    Public Sub Install()
        Dim sb As New StringBuilder()
        sb.AppendLine("type,fck,dose_kg_m3,fR1_MPa,fR3_MPa")
        Dim grid = New Object() {
            New Object() {"TypeA", 30, New Double() {20, 25, 30, 35, 40}},
            New Object() {"TypeA", 40, New Double() {20, 25, 30, 35}},
            New Object() {"TypeB", 30, New Double() {25, 30, 35}},
            New Object() {"TypeB", 40, New Double() {25, 30, 35}}}
        For Each g As Object() In grid
            For Each d As Double In CType(g(2), Double())
                sb.AppendLine(String.Format(Globalization.CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4}", g(0), g(1), d, Fr1PerDose * d, Fr3PerDose * d))
            Next
        Next
        Dim p As String = Path.Combine(Path.GetTempPath(), "synthetic_fibre_table.csv")
        File.WriteAllText(p, sb.ToString())
        FemRcModel.FibreTable.LoadFromCsv(p)
    End Sub
End Module
