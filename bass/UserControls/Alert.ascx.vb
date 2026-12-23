Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

Partial Class Alert
    Inherits System.Web.UI.UserControl
    Public str As String

#Region " Web Form Designer Generated Code "

    'This call is required by the Web Form Designer.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

    End Sub


    Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
        'CODEGEN: This method call is required by the Web Form Designer
        'Do not modify it using the code editor.
        InitializeComponent()
    End Sub

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Put user code to initialize the page here
            'str = getAlert()
    End Sub

    Function getAlert() As String
        Dim obj As New vehiclehistory
        Dim itm As VehicleHistoryCollection
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Dim reader As SqlDataReader
        Dim br, vno, oname, dt As String
        Try
            obj.WhereClause = " where branchid in(" & Session("branchids") & ") and isduedone =0"
            obj.OrderBy = " order by branchname"
            reader = obj.GetDefaultString()
            If reader.HasRows Then
                While reader.Read
                    br = reader.Item("branchname")
                    vno = reader.Item("vehicleno")
                    oname = reader.Item("optionname")
                    dt = objcommon.getBritishFormatDate(reader.Item("duedate"))
                    str &= "Branch : " & br & " " & "Vehicle No : " & vno & " " & "Name : " & oname & " " & "Due Date : " & dt & " "
                End While
            End If
            Return str
        Catch ex As Exception
        Finally
            objcommon.Dispose()
            obj.Dispose()
                If reader.IsClosed = False Then reader.Close()
                reader = Nothing
                itm = Nothing
            End Try
    End Function

End Class

End Namespace
