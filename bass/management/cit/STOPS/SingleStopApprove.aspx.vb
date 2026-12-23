Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Partial Class management_cit_STOPS_SingleStopApprove
    Inherits System.Web.UI.Page
    Private ds As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Try
            'If Not Session("userid") Is Nothing Then
            'isSessionTimeout = False
            If Page.IsPostBack = False Then



                bindrejectedreason()
                If Request.QueryString("approvestatus") Is Nothing Then

                    ddlreject.Visible = False
                    lblreject.Visible = False
                    btnreexit.Visible = False

                Else

                    If Request.QueryString("approvestatus") = 0 Then
                        Btnreject.Visible = False
                        btnreexit.Visible = False
                        ddlreject.Visible = False
                        lblreject.Visible = False

                    Else
                        btnapprove.Visible = False
                        btnapexit.Visible = False
                        ddlreject.Visible = True
                        lblreject.Visible = True
                    End If


                End If
                BindStopApprove()
            End If

        Catch ex As Exception

        Finally

        End Try
    End Sub
    Private Sub bindrejectedreason()

        Dim ds As DataSet = Rejectedreason()

        ddlreject.DataSource = ds
        ddlreject.DataBind()
        ddlreject.Items.Insert(0, "---Select---")


    End Sub

    Private Overloads Sub BindStopApprove()

        Dim Objcit As New BrinksArya.BusinessLogicLayer.StopDetail
        Dim obj As New BrinksArya.BusinessLogicLayer.Common
        Objcit.stopname = Request.QueryString("newstopname")
        Objcit.statusid = Request.QueryString("statusid")
        Objcit.takeoverdate = Request.QueryString("takeoverdate")
        ds = Objcit.Stopshandover()
        If ds.Tables(0).Rows.Count > 0 Then
            lblbranchname.Text = ds.Tables(0).Rows(0)("branchname").ToString()
            lblbilltocustomer.Text = ds.Tables(0).Rows(0)("billtocustomer").ToString()

            lblstopid.Text = ds.Tables(0).Rows(0)("stopid").ToString()
            lblstopname.Text = ds.Tables(0).Rows(0)("stopname").ToString()
            lbllocationaddress.Text = ds.Tables(0).Rows(0)("locationaddres").ToString()
            lblcityname.Text = ds.Tables(0).Rows(0)("cityname").ToString()
            lblStatusname.Text = ds.Tables(0).Rows(0)("statusname").ToString()
            lblstopdesc.Text = ds.Tables(0).Rows(0)("stopdesc").ToString()

            Dim drdate1 As Date = ds.Tables(0).Rows(0)("takeoverdate").ToString()
            Dim drdate As Date = drdate1.ToShortDateString()
            lbltakeoverdate.Text = obj.getBritishFormatDate(drdate)
            lblbillingstopname.Text = ds.Tables(0).Rows(0)("billingstopname").ToString()
            lbllservicetype.Text = ds.Tables(0).Rows(0)("servicetype").ToString()
            lbldistencekm.Text = ds.Tables(0).Rows(0)("distencekm").ToString()
            lblcustomername.Text = ds.Tables(0).Rows(0)("customername").ToString()
            lblCashLimit.Text = ds.Tables(0).Rows(0)("CashLimit").ToString()
            lblremarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()

            lblcustsubcode.Text = ds.Tables(0).Rows(0)("custsubcode").ToString()
            lblaccountno.Text = ds.Tables(0).Rows(0)("accountno").ToString()
            lblHierarchy.Text = ds.Tables(0).Rows(0)("hierarchycode").ToString()
            lbldealercode.Text = ds.Tables(0).Rows(0)("dealercode").ToString()
            If ds.Tables(0).Rows(0)("merging").ToString() = "True" Then
                lblmerge.Text = "Yes"
            Else
                lblmerge.Text = "No"
            End If

            lbldepdivision.Text = ds.Tables(0).Rows(0)("depdivisioncode").ToString()

            lblcustomercode.Text = ds.Tables(0).Rows(0)("customerunid").ToString()


            Objcit.Dispose()
        Else
            Dim stopstatus As DataSet = getstopstatus()
            Dim stopid = stopstatus.Tables(0).Rows(0)("statusid").ToString()
            If stopid = 46 Then
                lblstatus.Text = "This " & Request.QueryString("newstopname") & " Stop is Already  Approved "

            ElseIf stopid = 101 Then
                lblstatus.Text = "This " & Request.QueryString("newstopname") & " Stop is Already  Rejected "

            End If
            Dim norecords As String = "<b><i><font color=black size=2>No Data Found</i></b>"

            btnapprove.Visible = False
            Btnreject.Visible = False
            btncancel.Visible = True
            btnapexit.Visible = False
            lblmessage.Text = norecords
        End If



    End Sub 'Bind DG TO Stop

    Private Function approve() As Integer
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
        Dim RetVal As Integer
        obj.stopid = lblstopid.Text
        obj.statusid = ConfigurationManager.AppSettings("stopapprovemail")
        obj.takeoverdate = Request.QueryString("takeoverdate")
        obj.remarks = lblremarks.Text
        obj.ModifiedBy = Request.QueryString("userid")
        obj.isRejected = 0
        RetVal = obj.UpdtaeStopshandover()
        If RetVal = 1 Then
            Dim approved As String = "<b><i><font color=red size=4>Stop Approved successfully</i></b>"
            btnapprove.Enabled = False
            btnapexit.Enabled = False
            'Btnreject.Enabled = True
            'btnreexit.Enabled = True
            lblmessage.Text = approved
        ElseIf RetVal = 2 Then
            Dim approved As String = "<b><i><font color=red size=4>PLEASE CONTACT ADMIN</i></b>"
            lblmessage.Text = approved
        ElseIf RetVal = 3 Then
            Dim approved As String = "<b><i><font color=red size=4>you can't Approve this Stop,stop status already changed</i></b>"
            lblmessage.Text = approved
        End If
        Return RetVal
    End Function
    Private Function rejectstop() As Integer
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
        Dim RetVal As Integer
        obj.stopid = lblstopid.Text
        obj.statusid = ConfigurationManager.AppSettings("stoprejectemail")
        obj.takeoverdate = Request.QueryString("takeoverdate")
        obj.remarks = lblremarks.Text
        obj.ModifiedBy = Request.QueryString("userid")

        If ddlreject.SelectedIndex > 0 Then
            obj.isRejected = ddlreject.SelectedItem.Value
            RetVal = obj.UpdtaeStopshandover()
            If RetVal = 1 Then
                Dim approved As String = "<b><i><font color=red size=4>Stop Rejected successfully</i></b>"
                Btnreject.Enabled = False
                btnreexit.Enabled = False
                'btnapprove.Enabled = True
                'btnapprove.Enabled = True
                lblmessage.Text = approved

            ElseIf RetVal = 2 Then
                Dim approved As String = "<b><i><font color=red size=4>PLEASE CONTACT ADMIN</i></b>"
                'Btnreject.Enabled = True
                'btnreexit.Enabled = True
                lblmessage.Text = approved
            ElseIf RetVal = 3 Then
                Dim approved As String = "<b><i><font color=red size=4>you can't Reject this Stop,stop status already changed</i></b>"

                lblmessage.Text = approved
            End If

        Else
            Dim approved As String = "<b><i><font color=red size=4>Please select Rejected Reason</i></b>"
            lblmessage.Text = approved
        End If
        Return RetVal
    End Function

    Protected Sub btnapprove_Click(sender As Object, e As System.EventArgs) Handles btnapprove.Click
        Btnreject.Enabled = False
        btnreexit.Enabled = False
        Dim retval As Integer = approve()
    End Sub

    Protected Sub Btnreject_Click(sender As Object, e As System.EventArgs) Handles Btnreject.Click
        ddlreject.Visible = True
        lblreject.Visible = True
        btnapprove.Enabled = False
        btnapexit.Enabled = False
        btnreexit.Visible = True
        Dim retval = rejectstop()

    End Sub

    Private Function Rejectedreason() As DataSet
        Dim SqlQuery As String = "Select * from T_RejectedReason where parentid=93"
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

    End Function

    Protected Sub btncancel_Click(sender As Object, e As System.EventArgs) Handles btncancel.Click
        Response.Redirect("StopApproverMulti.aspx")
    End Sub

    Protected Sub btnapexit_Click(sender As Object, e As System.EventArgs) Handles btnapexit.Click

        Dim retval As Integer = approve()
        If retval = 1 Then
            Response.Redirect("StopApproverMulti.aspx")
        End If
    End Sub

    Protected Sub btnreexit_Click(sender As Object, e As System.EventArgs) Handles btnreexit.Click
        ddlreject.Visible = True
        lblreject.Visible = True
        Dim retval As Integer = rejectstop()
        If retval = 1 Then
            Response.Redirect("StopApproverMulti.aspx")
        End If

    End Sub
    Private Function getstopstatus() As DataSet

        Dim SqlQuery As String = "Select * from T_stop where stopname='" & Request.QueryString("newstopname") & "'"

        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

    End Function
End Class
