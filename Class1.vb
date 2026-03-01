Imports System.Data
Imports System.Data.OleDb
Public Class Class1
    Dim cn As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\projects\School Management System(vb.net)\School Management Project.mdb"
    Dim q As String
    Public Function sele(ByVal s As String) As DataTable
        Dim adp As New OleDbDataAdapter(s, cn)
        Dim dt As New DataTable
        adp.Fill(dt)
        sele = dt

    End Function

    Public Function ins(ByVal s As String)
        Dim adp As New OleDbDataAdapter(s, cn)
        Dim dt As New DataTable
        adp.Fill(dt)


    End Function


    Public Function upd(ByVal s As String)
        Dim adp As New OleDbDataAdapter(s, cn)
        Dim dt As New DataTable
        adp.Fill(dt)

    End Function

    Public Function combo(ByVal s As String) As DataTable
        Dim adp As New OleDbDataAdapter(s, cn)
        Dim dt As New DataTable
        adp.Fill(dt)
        combo = dt

    End Function

    Public Function del(ByVal s As String)
        Dim adp As New OleDbDataAdapter(s, cn)
        Dim dt As New DataTable
        adp.Fill(dt)

    End Function
End Class
