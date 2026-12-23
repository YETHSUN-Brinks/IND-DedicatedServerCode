Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class mrupdateatm
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Public atmids As String = ""
        Public ChkdItems As String = ""
        Public SortField As String = ""
        Public runtypeid As String = ""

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
            Try
                If Not Page.IsPostBack Then
                    Session("dval") = Nothing
                    btnsubmit.Visible = Session("IsAddAtmAllowed")
                    btnsubmitstops.Visible = Session("IsAddStopAllowed")

                    Master.Page.Title = "Update Master Run Atm"
                    lbltitle.Text = "You are assinging ATM  to Master Run"
                    Dim mrid As Integer = Request.QueryString("mid")
                    GetMasterRunInfo(mrid)
                    BindAtmForMasterRun("arrivaltime", False, Nothing)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub
        Private Function ForMatTime(ByVal time As DateTime) As String

            Return Format(time, "HH:mm")

        End Function
        Sub GetMasterRunInfo(ByVal mrid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun

            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            obj.WhereClause = " where masterrunid=" & mrid
            itm = obj.GetMasterRun


            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            lblatmoff1.Text = itm(0).atmofficer1empname
            lblatmoff2.Text = itm(0).atmofficer2empname
            lblshiftid.Text = itm(0).shiftid
            lblst.Text = itm(0).starttime
            lblet.Text = itm(0).endtime
            runtypeid = itm(0).runtypeid
            lblruntypenew.Text = itm(0).runtypeid
            lblDayno.Text = itm(0).dayno

            If itm(0).runtypeid = 4 Then
                ViewState("FLMRoute") = "Y"
            Else
                ViewState("FLMRoute") = "N"
            End If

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
            If lblatmoff2.Text = "" Then
                CBMH2.Visible = False
                CBSNG2.Visible = False
                CBMANUAL2.Visible = False
            End If
            obj.Dispose()
        End Sub

        Public Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName, False, Nothing)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Public Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName, False, Nothing)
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
        Private Overloads Sub BindAtmForMasterRun(ByVal ComandName As String, ByVal UpdateFlag As Boolean, ByVal MRAtmIds As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
            If Request.QueryString("flg") = 1 Then
                If UpdateFlag = True Then
                    Obj.WhereClause = "where atmid in (" & Request.QueryString("atmids") & ")  and atmid not in (select atmid  from t_masterrunatm where  masterrunid='" & Request.QueryString("mid") & "' and updated=1 and masterrunatmid in (" & MRAtmIds & "))"
                Else
                    Obj.WhereClause = "where atmid in (" & Request.QueryString("atmids") & ")  "
                End If
            ElseIf Request.QueryString("flg") = 2 Then
                Obj.WhereClause = "where masterrunid='" & Request.QueryString("mid") & "' and updated=1"
            Else
                Obj.WhereClause = "where masterrunid='" & Request.QueryString("mid") & "' and updated=1 and masterrunatmid='" & Request.QueryString("mraid") & "'"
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
            If Request.QueryString("flg") = 1 Then
                dgatm.DataSource = Obj.GetMRAtm
            Else
                dgatm.DataSource = Obj.GetMasterRunAtmRemoveN
            End If

            dgatm.DataBind()
            Obj.Dispose()
        End Sub 'BindAtmForMasterRun
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindAtmForMasterRun(Nothing, False, Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim ibsort As ImageButton
            Dim at As TextBox
            Dim ddl As DropDownList

            Dim servicearray As ArrayList
            Dim serviceid, lblgrpid As Label
            Dim btnupdate As Button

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


                    If lblruntypenew.Text = "7" Then
                        If Request.QueryString("flg") = 1 Then
                            If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("srviceid")) Is Nothing Then
                                ddl.Items.FindByValue(ConfigurationManager.AppSettings("srviceid")).Selected = True
                                ddl.Enabled = False
                            End If
                        Else
                            If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                                ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                            End If
                        End If
                    Else
                        If Request.QueryString("flg") = 1 Then
                            If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                                ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True

                            End If
                        Else
                            If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                                ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                            End If
                        End If
                    End If

                   




                    at = CType(e.Item.FindControl("txtat"), TextBox)

                    If Not at.Text = "" Then
                        at.Text = (ForMatTime(at.Text))
                    End If

                    ' at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)

                    If (runtypeid <> "4") Then
                        btnupdate.Attributes.Add("OnClick", "return checklist('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")
                    Else

                        btnupdate.Attributes.Add("OnClick", "return checklistrun('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")

                    End If


                Case (ListItemType.AlternatingItem)

                    lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim
                    servicearray = obj.Getservicetype
                    obj.Dispose()

                    servicearray = obj.Getservicetype
                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()

                    serviceid = CType(e.Item.FindControl("lblserviceid"), Label)

                    If lblruntypenew.Text = "7" Then
                        If Request.QueryString("flg") = 1 Then
                            If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("srviceid")) Is Nothing Then
                                ddl.Items.FindByValue(ConfigurationManager.AppSettings("srviceid")).Selected = True
                                ddl.Enabled = False
                            End If
                        Else
                            If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                                ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                            End If
                        End If
                    Else
                        If Request.QueryString("flg") = 1 Then
                            If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                                ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                            End If
                        Else
                            If Not ddl.Items.FindByValue(serviceid.Text.Trim) Is Nothing Then
                                ddl.Items.FindByValue(serviceid.Text.Trim).Selected = True
                            End If
                        End If

                    End If

                    at = CType(e.Item.FindControl("txtat"), TextBox)

                    If Not at.Text = "" Then
                        at.Text = (ForMatTime(at.Text))
                    End If

                    'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    If (runtypeid <> "4") Then
                        btnupdate.Attributes.Add("OnClick", "return checklist('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")
                    Else

                        btnupdate.Attributes.Add("OnClick", "return checklistrun('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")

                    End If


            End Select
        End Sub 'dgatm_ItemDataBound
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
            Dim mratmid As Integer
            Dim dVal As Integer
            ' Me.lbapex.Attributes.Add("OnClick", DATE_CHECK & "('txtstatusdate','Handed Over');")
            'Me.txtstatusdate.Attributes.Add("OnKeyPress", DATE_NUMBER)
            ' Me.txtstatusdate.Attributes.Add("OnBlur", DATE_CHECK & "('txtstatusdate','Handed Over');")

            Try



                mratmid = dgatm.DataKeys(e.Item.ItemIndex)
                ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                serviceid = CType(e.Item.FindControl("lblserviceid"), Label)
                at = CType(e.Item.FindControl("txtat"), TextBox)
                Dim stoptypeid As Integer = 0
                stoptypeid = CType(e.Item.FindControl("lblstoptypeid"), Label).Text
                Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                obj.masterrunatmid = mratmid 'Request.QueryString("mraid")
                obj.masterrunid = Request.QueryString("mid")
                obj.atmid = mratmid
                obj.servicetypeid = ddl.SelectedItem.Value.Trim
                obj.arrivaltime = at.Text.Trim
                obj.AddedBy = Session("UserId")

                If ViewState("FLMRoute") = "N" Then
                    Dim masterunatmid As Integer

                    Dim dataroute As New DataSet()
                    Hdnrouteno.Value = ""


                    If lblruntypenew.Text = "7" Then
                        masterunatmid = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select masterrunatmid from V_GetMasterRunAtm where runtypeid=7 and branchid=" + lblbranchid.Text + " and atmid=" + obj.atmid.ToString() + " and dayno=" + lblDayno.Text)
                        dataroute = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select distinct t_route.routeno from V_GetMasterRunAtm inner join t_route on V_GetMasterRunAtm.routeid=t_route.routeid where runtypeid=7 and branchid=" + lblbranchid.Text + " and atmid=" + obj.atmid.ToString() + " and dayno=" + lblDayno.Text)
                    Else
                        masterunatmid = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select masterrunatmid from V_GetMasterRunAtm where runtypeid=2 and branchid=" + lblbranchid.Text + " and atmid=" + obj.atmid.ToString() + " and dayno=" + lblDayno.Text)
                        dataroute = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select distinct t_route.routeno from V_GetMasterRunAtm inner join t_route on V_GetMasterRunAtm.routeid=t_route.routeid where runtypeid not in (4,7) and branchid=" + lblbranchid.Text + " and atmid=" + obj.atmid.ToString() + " and dayno=" + lblDayno.Text)
                    End If

                   


                    If dataroute.Tables(0).Rows.Count > 0 Then
                        Dim i As Integer = 0
                        Dim sb As New StringBuilder()
                        While dataroute.Tables(0).Rows.Count > i
                            sb.Append(dataroute.Tables(0).Rows(i)("routeno").ToString())
                            sb.Append(",")
                            i += 1

                        End While
                        sb.Remove(sb.Length - 1, 1)
                        Hdnrouteno.Value = sb.ToString()


                    End If


                    If masterunatmid > 0 And (stoptypeid <> 5 And stoptypeid <> 6) Then
                        lblmessage.Text = "<b><i><font color=red size=2>Atm already exists in master route " + Hdnrouteno.Value + " for the same day.</font></i></b>"
                        Return
                    End If
                End If


                If Request.QueryString("flg") = 1 Then
                    dVal = obj.MRAtmSave
                Else
                    dVal = obj.UpdateMRATM
                End If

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
                dgatm.EditItemIndex = -1
                BindAtmForMasterRun(Nothing, True, Session("dval"))

            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub

        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Server.Transfer("mraddatm.aspx?mid=" & Request.QueryString("mid"))
        End Sub

        Private Sub btnsubmitstops_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitstops.Click
            Server.Transfer("mraddstop.aspx?msid=" & Request.QueryString("mid"))
        End Sub
    End Class

End Namespace
