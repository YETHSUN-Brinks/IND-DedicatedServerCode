<%@ WebHandler Language="VB" Class="_52" %>
Imports System
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Web.UI
Public Class _52 : Implements IHttpHandler
    
    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If context.Request.QueryString("flmcallid") <> "" Then
            Dim ds As New DataSet("TahaSchema")
            Dim str, str1 As String
            Dim SrtDt, Notstr, RemStr As New StringBuilder
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim StrTec = "Select * from V_CDPStopView where cdpid =" & context.Request.QueryString("flmcallid")
            Dim Obj As New SqlCommand(StrTec, con)
            Obj.Connection.Open()
            Dim Objreader As SqlDataReader = Obj.ExecuteReader()
            '============Flm all Notify Details================
            
            SrtDt.Append("Select branchname as 'Branch Name', customername as 'Customer Name',stopname as ' StopId',pickupdate as 'Pickup Date',depslipno as 'Deposite Slip No', sealno  as 'Seal No',")
            SrtDt.Append("'1'as '1',dsn1000,pcn1000,dsn500,pcn500,dsn100,pcn100,dsn50,pcn50,dsn20,pcn20,dsn10,pcn10,dsn5,pcn5,dsn2,pcn2,dsn1,pcn1,dsc5,pcc5,dsc2,pcc2,dsc1,pcc1,dsc50,pcc50,dsc25,pcc25,TotalAmtDS,TotalAmtPC,TotalNoteDS,TotalNoteAmtDS,TotalNotePC,TotalNoteAmtPC,TotalCoinDS,TotalCoinAmtDS,TotalCoinPC,TotalCoinAmtPC,dsc010,pcc010,dsc05,pcc05,dsc01,pcc01,dsc020,pcc020")
            Objreader.Close()
            Obj.Connection.Close()
            Obj.Dispose()
            SrtDt.Append(" from V_CDPStopView where cdpid =" & context.Request.QueryString("flmcallid"))
            Dim da As New SqlDataAdapter(SrtDt.ToString, con)
            '============END================
            '============Flm all Notify Problem================
            da.Fill(ds, "TahaTable")
            
            str1 = "<?xml version=""1.0"" encoding=""utf-16""?>"
            str = "<?xml version=""1.0"" encoding=""utf-8""?>" & Environment.NewLine & "<DataSet xmlns=""http://localhost:1226/MyAjaxDG/"">"
            str = ds.GetXmlSchema().Replace(str1, str)
            str = str & ds.GetXml()
            str = str & "</DataSet>"
            context.Response.ContentType = "text/xml"
            context.Response.Write(str)
            context.Response.OutputStream.Flush()
            context.Response.OutputStream.Dispose()
            context.Response.OutputStream.Close()
            da.Dispose()
        ElseIf context.Request.QueryString("sqlUpdate") <> "" Then
            Dim i As Integer = -1
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("conn"))
            Dim cmd As New SqlCommand(context.Request.QueryString("sqlUpdate"), con)
            Try
                con.Open()
                i = cmd.ExecuteNonQuery()
                con.Close()
            Catch ex As Exception

            Finally
                If con.State.Equals(ConnectionState.Open) Then con.Close()
            End Try
            context.Response.ContentType = "text/xml"
            Dim str As String
            str = "<?xml version=\'1.0\' encoding=\'utf-8\' ?>\n"
            str = str & "<int xmlns=\'http://tahapc/GenricAjaxHH/\'>" + i + "</int>"
            context.Response.Write(str)
        End If
    End Sub
End Class