Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    Public Class trupdateatm
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Public atmids As String = ""
        Public ChkdItems As String = ""
        Public SortField As String = ""
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lblmodifiedby As System.Web.UI.WebControls.Label
        Protected WithEvents txtmodifiedby As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblmodifiedon As System.Web.UI.WebControls.Label
        Protected WithEvents txtmodifiedon As System.Web.UI.WebControls.TextBox
        Protected WithEvents vsholdcode As System.Web.UI.WebControls.ValidationSummary
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents lbsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeecode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeename As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal1 As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcomboaccess As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtmasterrunid As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlrun As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddltimezone As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtstarttime As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtstoptime As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlescalationgroup As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtremakrs As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblvendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblinvno As System.Web.UI.WebControls.Label
        Protected WithEvents lblinvdate As System.Web.UI.WebControls.Label
        Protected WithEvents lbltot As System.Web.UI.WebControls.Label
        Protected WithEvents lblaoc As System.Web.UI.WebControls.Label
        Protected WithEvents lblgrand As System.Web.UI.WebControls.Label


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Not Page.IsPostBack Then
                Session("dval") = Nothing
                btnsubmit.Visible = Session("IsAddAtmAllowed")
                btnsumbitstops.Visible = Session("IsAddStopAllowed")

                lbltitle.Text = "You are assinging Adhoc Run"
                Dim mrid As String = Request.QueryString("mid")
                GetMasterRunInfo(mrid)
                If Request.QueryString("flg") = 1 Then
                    Dim str As String = "where atmid in (" & Request.QueryString("atmids") & ")"
                    BindAtmForMasterRun("arrivaltime", str)
                Else
                    BindAtmForMasterRun("arrivaltime", Nothing)
                End If
            End If
        End Sub
        Sub GetMasterRunInfo(ByVal mrid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim str, st As New Date
            obj.WhereClause = " where dailyrunid='" & mrid & "'"
            itm = obj.GetDailyRun
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            lblatmoff1.Text = itm(0).fname
            lblatmoff2.Text = itm(0).atmoff2fname
            lblshiftid.Text = itm(0).shiftid
            str = itm(0).starttime
            lblst.Text = GetTime(str)
            lblsd.Text = GetDate(str)
            st = itm(0).endtime
            lbled.Text = IIf(GetDate(st) = "01/01/1900", "", GetDate(st))
            lblet.Text = IIf(GetTime(st) = "00:00", "", GetTime(st))
            If itm(0).ismhlock1 = True Then
                CBMH1.Checked = True
            Else
                CBMH1.Checked = False
            End If
            If itm(0).ismhlock2 = True Then
                CBMH2.Checked = True
            Else
                CBMH2.Checked = False
            End If
            If itm(0).issnglock1 = True Then
                CBSNG1.Checked = True
            Else
                CBSNG1.Checked = False
            End If
            If itm(0).issnglock2 = True Then
                CBSNG2.Checked = True
            Else
                CBSNG2.Checked = False
            End If
            If itm(0).manual1 = True Then
                CBMANUAL1.Checked = True
            Else
                CBMANUAL1.Checked = False
            End If
            If itm(0).manual2 = True Then
                CBMANUAL2.Checked = True
            Else
                CBMANUAL2.Checked = False
            End If
            If itm(0).pertolock1 = True Then
                CBPERTO1.Checked = True
            Else
                CBPERTO1.Checked = False
            End If
            If itm(0).pertolock2 = True Then
                CBPERTO2.Checked = True
            Else
                CBPERTO2.Checked = False
            End If
            obj.Dispose()
            Dim objhhh As New BrinksArya.BusinessLogicLayer.Common

        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName, Nothing)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName, Nothing)
        End Sub

        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property

        '*********************************************************************
        '
        ' SortAscending property is tracked in ViewState
        '
        '*********************************************************************
        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set
        End Property
        Private Overloads Sub BindAtmForMasterRun(ByVal ComandName As String, ByVal query As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            If Request.QueryString("flg") = 1 Then
                ' Obj.WhereClause = "where dailyrunid='" & Request.QueryString("mid") & "' and updated=0"
                ' Obj.WhereClause = "where atmid in (" & Request.QueryString("atmids") & ")  and atmid not in (select atmid  from t_dailyrunatm where  dailyrunid='" & Request.QueryString("mid") & "' and updated=1 )"
                Obj.WhereClause = query

            ElseIf Request.QueryString("flg") = 2 Then
                Obj.WhereClause = "where dailyrunid='" & Request.QueryString("mid") & "' and updated=1"
            Else
                Obj.WhereClause = "where dailyrunid='" & Request.QueryString("mid") & "' and updated=1 and dailyrunatmid='" & Request.QueryString("mraid") & "'"
            End If

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            dgatm.DataSource = Obj.GetDailyRunAtm
            dgatm.DataBind()
            Obj.Dispose()

        End Sub 'BindAtmForMasterRun
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindAtmForMasterRun(Nothing, Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim ibsort As ImageButton
            Dim at As TextBox
            Dim ddl As DropDownList
            Dim servicearray As ArrayList
            Dim serviceid, lblgrpid As Label
            Dim btnupdate As Button
            Dim qu As String

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item

                    lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim
                    servicearray = obj.Getservicetype
                    obj.Dispose()

                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()

                    serviceid = CType(e.Item.FindControl("lblserviceid"), Label)

                    If Request.QueryString("flg") = 1 Then
                        If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                            ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                        End If
                    Else
                        If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                            ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                        End If
                    End If
                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    ' at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    ' qu = "return DateTimeBetween(" & lblsd.Text.Trim & "," & at.Text.Trim & ");"
                    btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")



                Case (ListItemType.AlternatingItem)
                    lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim
                    servicearray = obj.Getservicetype
                    obj.Dispose()

                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()

                    serviceid = CType(e.Item.FindControl("lblserviceid"), Label)
                    If Request.QueryString("flg") = 1 Then

                        If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                            ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                        End If
                    Else
                        If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                            ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                        End If
                    End If
                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    qu = "return DateTimeBetween(" & lblsd.Text.Trim & "," & at.Text.Trim & ");"
                    btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")

            End Select
        End Sub 'dgatm_ItemDataBound
        Function FormateTime(ByVal time As String) As String
            Dim tt(1) As String
            tt = Split(time, ":")
            If tt(1) = "" Then
                Return tt(0) & ":00"
            Else
                Return time
            End If
        End Function

        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError
        Private Sub dgatm_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.UpdateCommand
            Dim ddl As DropDownList
            Dim serviceid As Label
            Dim at As TextBox
            Dim dratmid As Integer
            Dim objDR As New DailyRun
            Dim dVal As Integer
            Dim retval As Integer = 0

            Try
                If Page.IsValid = True Then

                    Dim stoptypeid As Integer = 0
                    Dim servicetypename As String
                    Dim routeno As Integer
                    stoptypeid = CType(e.Item.FindControl("lblstoptypeid"), Label).Text

                    If stoptypeid = 1 Then
                        objDR.AtmId = CType(e.Item.FindControl("lblatmid1"), Label).Text
                        objDR.rundate = lblsd.Text
                        objDR.branchid = Me.lblbranchid.Text
                        objDR.servicetypeid = CType(e.Item.FindControl("ddlservice"), DropDownList).SelectedValue
                        retval = objDR.checkDupAtminRun()
                        routeno = objDR.routenumber
                        servicetypename = objDR.servicetypename
                    End If


                    If retval = 0 Then
                        dratmid = dgatm.DataKeys(e.Item.ItemIndex)
                        ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                        serviceid = CType(e.Item.FindControl("lblserviceid"), Label)
                        at = CType(e.Item.FindControl("txtat"), TextBox)



                        Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunList

                        obj.dailyrunid = Request.QueryString("mid")
                        obj.dailyrunatmid = dratmid
                        obj.servicetypeid = ddl.SelectedItem.Value.Trim
                        obj.arrivaltime = FormateTime(at.Text.Trim)


                        obj.AddedBy = Session("UserId")
                        dVal = obj.DRAtmSave


                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            If Session("dval") Is Nothing Then
                                Session("dval") = dVal
                            Else
                                Session("dval") = Session("dval") & "," & dVal
                            End If

                        ElseIf dVal = -2 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If

                        Dim str As String = "where atmid in (" & Request.QueryString("atmids") & ")  and atmid not in (select atmid  from t_dailyrunatm where  dailyrunatmid in (" & Session("dval") & "))"
                        dgatm.EditItemIndex = -1
                        BindAtmForMasterRun(Nothing, str)
                        Dim dt As New DateTime

                    ElseIf retval = -2 Or retval = -4 Then

                        ConfirmationMessageBox.Show()
                        lblConfirmationMsg.Text = "Confirmation"
                        Label1.Text = "This ATM already exist in route number " & routeno & " with service type " & servicetypename & ".<br/>Do you want to add it again?"
                        dratmid = dgatm.DataKeys(e.Item.ItemIndex)
                        ViewState("dratmid") = dratmid
                        ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                        ViewState("ddl") = ddl.SelectedValue
                        serviceid = CType(e.Item.FindControl("lblserviceid"), Label)
                        ViewState("serviceid") = serviceid.Text
                        at = CType(e.Item.FindControl("txtat"), TextBox)
                        ViewState("at") = at.Text

                    ElseIf retval = -1 Then
                        ConfirmationMessageBox.Show()
                        lblConfirmationMsg.Text = "Alert"
                        Label1.Text = "This ATM is Already Exist in Route " & routeno & " with " & servicetypename & ". If you want to service this atm more than once, please add with different service type other than eod service"
                        btnYes.Visible = False
                        btnNo.Text = "OK"
                        'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "alert(' This atm is already exist with route number " & routeno & " and service type " & servicetypename & ". You can not add this atm. Please change the service type');", True)

                    ElseIf retval = -3 Then
                        ConfirmationMessageBox.Show()
                        lblConfirmationMsg.Text = "Alert"
                        Label1.Text = "This ATM Already Exist in Route " & routeno & " with " & servicetypename & ". If you want to service this atm more than once, please add with different service type other than eod service"
                        btnYes.Visible = False
                        btnNo.Text = "OK"




                        'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "alert('DO NOT ALLOW TO ADD ATM PLEASE SELECT ADDITIONAL REPLENISHMENT SERVICETYPE');", True)
                    End If
                End If

            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub
        Protected Sub btnYes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnYes.Click
            Dim ddl1 As String
            Dim serviceid As String
            Dim at As String
            Dim dratmid As Integer
            Dim dVal As Integer

            Try
                If Page.IsValid = True Then

                    dratmid = ViewState("dratmid")
                    ddl1 = ViewState("ddl")
                    serviceid = ViewState("serviceid")
                    at = ViewState("at")
                    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunList

                    obj.dailyrunid = Request.QueryString("mid")
                    obj.dailyrunatmid = dratmid
                    obj.servicetypeid = ddl1.Trim
                    obj.arrivaltime = FormateTime(at.Trim)

                    obj.AddedBy = Session("UserId")
                    dVal = obj.DRAtmSave

                    If dVal >= 0 Then
                        lblmessage.Text = REC_ADDED
                        If Session("dval") Is Nothing Then
                            Session("dval") = dVal
                        Else
                            Session("dval") = Session("dval") & "," & dVal
                        End If

                    ElseIf dVal = -2 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If

                    Dim str As String = "where atmid in (" & Request.QueryString("atmids") & ")  and atmid not in (select atmid  from t_dailyrunatm where  dailyrunatmid in (" & Session("dval") & "))"
                    dgatm.EditItemIndex = -1
                    BindAtmForMasterRun(Nothing, str)
                    Dim dt As New DateTime
                End If
            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Public Sub AddAllAtm()
            Dim sql As String = "select * from t_dra where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_dra")


            Dim gridrow As DataGridItem
            Dim ddl As DropDownList
            Dim serviceid As Label
            Dim at As TextBox
            Dim dratmid As Integer

            For Each gridrow In dgatm.Items
                dratmid = dgatm.DataKeys(gridrow.ItemIndex)
                ddl = CType(gridrow.FindControl("ddlservice"), DropDownList)
                serviceid = CType(gridrow.FindControl("lblserviceid"), Label)
                at = CType(gridrow.FindControl("txtat"), TextBox)
                rownew = ds.Tables(0).NewRow
                rownew("dailyrunid") = 1
                rownew("atmid") = dratmid
                rownew("servicetypeid") = ddl.SelectedItem.Value.Trim
                rownew("arrivaltime") = at.Text.Trim
                rownew("statusid") = "16"
                ds.Tables(0).Rows.Add(rownew)
            Next

            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_dra")
            con.Close()

        End Sub
        Private Sub btnaddallatm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddallatm.Click
            AddAllAtm()
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Server.Transfer("traddatm.aspx?drid=" & Request.QueryString("mid"))
        End Sub
        Private Sub btnsumbitstops_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsumbitstops.Click
            Server.Transfer("traddstop.aspx?drid=" & Request.QueryString("mid"))
        End Sub
    End Class
End Namespace
