Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class stopinfo
        Inherits System.Web.UI.Page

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
            lbltitle.Text = "Stop Information"
            BindStopInfo()
        End Sub
        Sub BindStopInfo()
            Dim o As New BrinksArya.BusinessLogicLayer.StopDetail
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim sql As String
            Dim userid As String
            Dim ds As New DataSet
            Dim dr() As DataRow
            Try

            
                o.WhereClause = "where stopid=" & Request.QueryString("id")
                itm = o.GetStopDetail(False)
                userid = itm(0).TOaddedby & "," & itm(0).TOapprovedby & "," & itm(0).HOaddedby & "," & itm(0).HOapprovedby
                sql = "select userid,fname from t_usermst inner join V_employee on t_usermst.empid=v_employee.employeeid where userid in (" & userid & ")"
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)

                lblbranchname.Text = itm(0).branchname
                lblbranchcode.Text = itm(0).branchcode
                lblservicecustomer.Text = itm(0).customername
                lblbilltocustomer.Text = itm(0).billtocustomer
                lblstopid.Text = itm(0).stopname
                lblstopname.Text = itm(0).stopdesc
                lbllocationname.Text = itm(0).locationname
                lbladdress.Text = itm(0).locationaddres
                lbllandmark.Text = itm(0).landmarkname
                lblcity.Text = itm(0).cityname
                lblstate.Text = itm(0).statename
                lblpincode.Text = itm(0).pincode
                lbltele.Text = itm(0).phone
                lblmobile.Text = itm(0).mobile
                lblrouteno.Text = itm(0).routeno
                lbldistkm.Text = itm(0).distencekm
                lblstatus.Text = itm(0).statusname
                lblservicetype.Text = itm(0).servicetype
                lblservicegrp.Text = itm(0).servicegroup
                lblservicesubgrp.Text = itm(0).servicesubgroup

                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).takeoverdate)

                If Not itm(0).handoverdate = "1/1/1900" Then
                    lblhodate.Text = objcommon.getBritishFormatDate(itm(0).handoverdate)
                Else
                    lblhodate.Text = "--"
                End If



                dr = ds.Tables(0).Select(" userid=" & itm(0).toaddedby)
                If dr.Length = 1 Then
                    lbltoaddedbyname.Text = dr(0).Item("fname")
                    lbltoaddedondate.Text = objcommon.getBritishFormatDate(itm(0).TOaddedon)
                Else
                    lbltoaddedbyname.Text = "--"
                    lbltoaddedondate.Text = "--"
                End If
                dr = Nothing


                dr = ds.Tables(0).Select(" userid=" & itm(0).toapprovedby)
                If dr.Length = 1 Then
                    lbltoapprovedbyname.Text = dr(0).Item("fname")
                    lbltoapprovedondate.Text = objcommon.getBritishFormatDate(itm(0).TOapprovedon)
                Else
                    lbltoapprovedbyname.Text = "--"
                    lbltoapprovedondate.Text = "--"
                End If
                dr = Nothing


                dr = ds.Tables(0).Select(" userid=" & itm(0).hoaddedby)
                If dr.Length = 1 Then
                    lblhoaddedbyname.Text = dr(0).Item("fname")
                    lblhoaddedondate.Text = objcommon.getBritishFormatDate(itm(0).HOaddedon)
                Else
                    lblhoaddedbyname.Text = "--"
                    lblhoaddedondate.Text = "--"
                End If

                dr = Nothing


                dr = ds.Tables(0).Select(" userid=" & itm(0).HOapprovedby)
                If dr.Length = 1 Then
                    lblhoapprovedbyname.Text = dr(0).Item("fname")
                    lblhoapprovedondate.Text = objcommon.getBritishFormatDate(itm(0).HOapprovedon)
                Else
                    lblhoapprovedbyname.Text = "--"
                    lblhoapprovedondate.Text = "--"
                End If

                dr = Nothing


            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.Dispose()
                o.Dispose()
            End Try

            
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

    End Class
End Namespace
