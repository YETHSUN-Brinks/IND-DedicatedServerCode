Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS
    Public Class ChangeRS
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Private drid As String
        Private currpage As Integer
        Dim isupdate As Boolean = True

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
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    GetPermission("RsChangeservice.aspx")
                    ibsubmit.Visible = False
                    Me.txtrundate.Text = objcommon.getBritishFormatDate(Now())
                    Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                    Call bindbranch()
                    Me.ddlbranch.ClearSelection()
                    Me.ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    Call bindrunno(Session("branchid"))
                    lblsearch.Text = "where branchid = -1 "
                    Call bindDrlist("runno")
                Else
                    ViewFlag = True
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.Dispose()
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindrunno(ByVal branchid As Integer)
            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim ScriptString As StringBuilder = New StringBuilder
            Dim i As Integer = 0
            If Not txtrundate.Text = "" Then
                objrunno.WhereClause = " where isclose=1 and rundate='" & objcommon.GetUSFormatDate(txtrundate.Text) & "' and branchid=" & branchid
            Else
                objrunno.WhereClause = " where isclose=1 and branchid=" & branchid
            End If
            objrunno.OrderBy = " order by runno"
            Me.ddlrouteno.DataSource = objrunno.GetDailyRun(True)
            Me.ddlrouteno.DataBind()
            objrunno.Dispose()
            objcommon.Dispose()

        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function

        Sub bindDrlist(ByVal ComandName As String)
            Dim objmr As New BrinksArya.BusinessLogicLayer.DailyRun

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            'If Not SortAscending Then
            '    objmr.OrderBy = "Order by " & SortOrder & " desc "
            '    Image = IMAGE_DOWN1
            'Else
            '    objmr.OrderBy = "Order by " & SortOrder
            '    Image = IMAGE_UP1
            'End If

            objmr.OrderBy = "Order by " & SortOrder

            Dim objpds As New PagedDataSource


            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            objmr.WhereClause = lblsearch.Text & " and isclose = 1 " '& " and iscompleted =1 and isclose in (0,2) "
            objpds.DataSource = objmr.GetDailyRun()

            objpds.AllowPaging = True

            objpds.PageSize = 100

            objpds.CurrentPageIndex = currpage - 1

            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1

            End If

            'lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount

            dlbc.DataSource = objpds
            dlbc.DataBind()

            ViewState("pagecount") = objpds.PageCount

            If (ViewState("currpage") = 1) Then
                ' ddlpages.Items.Clear()
                fillpages()
            End If
            objmr.Dispose()
            objpds = Nothing
            'Call bindrunno(Me.ddlbranch.SelectedValue)
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ' ddlpages.Items.Add(i)
            Next
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call bindDrlist(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call bindDrlist(imgbtn.CommandName)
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
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound

            Dim Objoff1 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            Dim Objoff2 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim Objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim hlreasign As HyperLink
            Dim hlplus As HyperLink
            Dim ibsort As ImageButton
            Dim ibedit As ImageButton
            Dim dailyrunid, dailyrunid1, atmoff1 As String
            Dim lblisclose As Label

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    Dim ImgBtnAdd As ImageButton = CType(e.Item.FindControl("ImgBtnAdd"), ImageButton)
                    Dim lbldailyrunid As Label = CType(e.Item.FindControl("lbldailyrunid"), Label)
                    Dim lblbranchid As Label = CType(e.Item.FindControl("lblbranchid"), Label)
                    ImgBtnAdd.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & lbldailyrunid.Text & "','" & lblbranchid.Text & "');")

                Case ListItemType.AlternatingItem
                    Dim ImgBtnAdd As ImageButton = CType(e.Item.FindControl("ImgBtnAdd"), ImageButton)
                    Dim lbldailyrunid As Label = CType(e.Item.FindControl("lbldailyrunid"), Label)
                    Dim lblbranchid As Label = CType(e.Item.FindControl("lblbranchid"), Label)
                    ImgBtnAdd.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & lbldailyrunid.Text & "','" & lblbranchid.Text & "');")

                Case ListItemType.SelectedItem
                    Dim ImgBtnAdd As ImageButton = CType(e.Item.FindControl("ImgBtnAdd"), ImageButton)
                    Dim lbldailyrunid As Label = CType(e.Item.FindControl("lbldailyrunid"), Label)
                    Dim lblbranchid As Label = CType(e.Item.FindControl("lblbranchid"), Label)

                    ImgBtnAdd.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & lbldailyrunid.Text & "','" & lblbranchid.Text & "');")

            End Select


        End Sub
        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Try
                Dim dailyrunid As String = dlbc.DataKeys(e.Item.ItemIndex)
                If TypeOf e.CommandSource Is LinkButton Then
                    pnlrpt.Visible = True
                    lblmessage.Text = ""
                    e.Item.BackColor = Color.Yellow
                    lblindex.Text = dailyrunid
                    obj.dailyrunid = dailyrunid
                    lbldid.Text = dailyrunid
                    lblstime.Text = CType(e.Item.FindControl("lblstime"), Label).Text
                    lbletime.Text = CType(e.Item.FindControl("lbletime"), Label).Text
                    repeter.DataSource = obj.GetDataReaderAtmsservice()
                    repeter.DataBind()
                    If repeter.Items.Count > 0 Then
                        ibsubmit.Visible = True
                    Else
                        ibsubmit.Visible = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                lblmessage.Text = ""
                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Not Me.txtrundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate= '" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'") Else strQuery.Append(" and rundate='" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'")
                End If
                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = " & Objcommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Not ddlrouteno.SelectedItem.Value.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runno='" & Objcommon.StringHandler(ddlrouteno.SelectedItem.Value) & "'") Else strQuery.Append(" and runno='" & Objcommon.StringHandler(ddlrouteno.SelectedItem.Value) & "'")
                End If
                lblsearch.Text = strQuery.ToString
                Call bindDrlist("runno")
                pnlrpt.Visible = False
                ibsubmit.Visible = False
                'bindrunno(ddlbranch.SelectedValue)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcommon.Dispose()
            End Try
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function


        Sub BindService(ByVal ddl As DropDownList, ByVal servicegroupid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            obj.WhereClause = "where servicegroupid = " & servicegroupid
            obj.OrderBy = " order by servicetype"
            ddl.DataSource = obj.Getservicetype(True)
            ddl.DataBind()
            obj.Dispose()
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindrunno(ddlbranch.SelectedValue)
        End Sub

        Public Sub homelink_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles homelink.Click
            Response.Redirect("../../default.aspx")
        End Sub





        Protected Sub repeter_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repeter.ItemDataBound
            Dim ddlservice, ddlcomodity As DropDownList
            Dim lbservice, lbservicegroupid, lblflg, lblcomodity, lbstime, lbetime, lblisamt As String
            'Dim isservicechange As CheckBox
            Dim txtliab, txtswap, txtpval, txtqty, txtrepl, txtatime, txtdtime As TextBox
            Dim rgvliab, rgvpval, rgvswap, rgvqty, rgvrepl As RangeValidator
            Dim hdniscbrexists, hdnisblankcbr, hdnoperator, hdncbrrequired, hdnstoptypeid, hdnCRMOperator, hdnstoptype As HiddenField
            Select Case e.Item.ItemType

                Case ListItemType.Header

                Case ListItemType.Item
                    ddlservice = CType(e.Item.FindControl("ddlservice"), DropDownList)

                    hdniscbrexists = CType(e.Item.FindControl("hdniscbrexists"), HiddenField)
                    hdnisblankcbr = CType(e.Item.FindControl("hdnisblankcbr"), HiddenField)
                    hdnoperator = CType(e.Item.FindControl("hdnoperator"), HiddenField)

                    hdncbrrequired = CType(e.Item.FindControl("hdncbrrequired"), HiddenField)
                    hdnstoptypeid = CType(e.Item.FindControl("hdnstoptypeid"), HiddenField)
                    hdnCRMOperator = CType(e.Item.FindControl("hdnCRMOperator"), HiddenField)
                    hdnstoptype = CType(e.Item.FindControl("hdnstoptype"), HiddenField)



                    lbservice = CType(e.Item.FindControl("lbservice"), Label).Text
                    lbservicegroupid = CType(e.Item.FindControl("lbservicegroupid"), Label).Text
                    BindService(ddlservice, lbservicegroupid)
                    If Not ddlservice.Items.FindByValue(lbservice) Is Nothing Then
                        ddlservice.Items.FindByValue(lbservice).Selected = True
                    End If

                    lblflg = CType(e.Item.FindControl("lblflg"), Label).Text

                    txtliab = CType(e.Item.FindControl("txtliab"), TextBox)
                    txtswap = CType(e.Item.FindControl("txtswap"), TextBox)
                    txtpval = CType(e.Item.FindControl("txtpval"), TextBox)
                    txtqty = CType(e.Item.FindControl("txtqty"), TextBox)
                    txtrepl = CType(e.Item.FindControl("txtrepl"), TextBox)

                    lblisamt = CType(e.Item.FindControl("lblisamt"), Label).Text
                    rgvliab = CType(e.Item.FindControl("rgvliab"), RangeValidator)
                    rgvpval = CType(e.Item.FindControl("rgvpval"), RangeValidator)
                    rgvswap = CType(e.Item.FindControl("rgvswap"), RangeValidator)
                    rgvqty = CType(e.Item.FindControl("rgvqty"), RangeValidator)
                    rgvrepl = CType(e.Item.FindControl("rgvrepl"), RangeValidator)

                    lblcomodity = CType(e.Item.FindControl("lblcomodity"), Label).Text
                    ddlcomodity = CType(e.Item.FindControl("ddlcomodity"), DropDownList)

                    If hdnstoptype.Value = "BGS" Then
                        BindBGSComodity(ddlcomodity)
                    Else
                        BindComodity(ddlcomodity)
                    End If

                    If lblflg = 1 Then
                        txtpval.Visible = False
                        rgvpval.Enabled = False
                        txtqty.Visible = False
                        rgvqty.Enabled = False
                        ddlcomodity.Visible = False
                        'If lblisamt = "True" Then
                        '    rgvrepl.MinimumValue = 1
                        'Else
                        '    rgvrepl.MinimumValue = 0
                        'End If
                    Else
                        'txtliab.Visible = False
                        'rgvliab.Enabled = False
                        txtswap.Visible = False
                        rgvswap.Enabled = False
                        txtrepl.Visible = False
                        rgvrepl.Enabled = False
                        'If lblisamt = "True" Then
                        '    rgvpval.MinimumValue = 1
                        'Else
                        '    rgvpval.MinimumValue = 0
                        'End If
                        If Not ddlcomodity.Items.FindByValue(lblcomodity) Is Nothing Then
                            ddlcomodity.Items.FindByValue(lblcomodity).Selected = True
                        End If
                    End If

                    txtatime = CType(e.Item.FindControl("txtatime"), TextBox)
                    txtdtime = CType(e.Item.FindControl("txtdtime"), TextBox)
                    lbstime = lblstime.Text
                    lbetime = lbletime.Text
                    txtatime.Attributes.Add("onchange", "return gettimevalidate('" & lbstime & "','" + lbetime & "','" & txtatime.ClientID & "','" & txtdtime.ClientID & "');")
                    txtdtime.Attributes.Add("onchange", "return gettimevalidate('" & lbstime & "','" + lbetime & "','" & txtatime.ClientID & "','" & txtdtime.ClientID & "');")

                    'for atm

                    If lblflg = 1 Then
                        If hdniscbrexists.Value = 1 Then


                            ddlservice.Enabled = False
                            txtrepl.Enabled = False
                            txtswap.Enabled = False

                        Else

                            ddlservice.Enabled = True
                            txtrepl.Enabled = True

                            ' shakti 
                            If hdnstoptypeid.Value = 1 Then ' for ATM

                                If hdncbrrequired.Value = True And lblisamt = True Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = False And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If

                            ElseIf hdnstoptypeid.Value = 5 Then ' for BNA

                                If hdncbrrequired.Value = True And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If


                            ElseIf hdnstoptypeid.Value = 6 Then ' for CRM

                                If hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If

                            End If


                            ' end

                        End If
                    End If

                    'for stop

                    If lblflg = 2 Then
                        If CType(e.Item.FindControl("hdnioclexists"), HiddenField).Value = "1" Then
                            ddlservice.Enabled = False
                            txtpval.Enabled = False
                        Else
                            ddlservice.Enabled = True
                            txtpval.Enabled = True
                        End If
                    End If


                   



                Case ListItemType.AlternatingItem



                    ddlservice = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    hdniscbrexists = CType(e.Item.FindControl("hdniscbrexists"), HiddenField)
                    hdnisblankcbr = CType(e.Item.FindControl("hdnisblankcbr"), HiddenField)
                    hdnoperator = CType(e.Item.FindControl("hdnoperator"), HiddenField)


                    hdncbrrequired = CType(e.Item.FindControl("hdncbrrequired"), HiddenField)
                    hdnstoptypeid = CType(e.Item.FindControl("hdnstoptypeid"), HiddenField)
                    hdnCRMOperator = CType(e.Item.FindControl("hdnCRMOperator"), HiddenField)
                    hdnstoptype = CType(e.Item.FindControl("hdnstoptype"), HiddenField)

                    lbservice = CType(e.Item.FindControl("lbservice"), Label).Text
                    lbservicegroupid = CType(e.Item.FindControl("lbservicegroupid"), Label).Text
                    BindService(ddlservice, lbservicegroupid)
                    If Not ddlservice.Items.FindByValue(lbservice) Is Nothing Then
                        ddlservice.Items.FindByValue(lbservice).Selected = True
                    End If
                    'isservicechange = CType(e.Item.FindControl("isservicechange"), CheckBox)
                    'isservicechange.Enabled = False
                    'ddlservice.Attributes.Add("onchange", "serviceupdate(" + ddlservice.ClientID + "," + lbservice + "," + isservicechange.ClientID + ")")

                    lblflg = CType(e.Item.FindControl("lblflg"), Label).Text

                    txtliab = CType(e.Item.FindControl("txtliab"), TextBox)
                    txtswap = CType(e.Item.FindControl("txtswap"), TextBox)
                    txtpval = CType(e.Item.FindControl("txtpval"), TextBox)
                    txtqty = CType(e.Item.FindControl("txtqty"), TextBox)
                    txtrepl = CType(e.Item.FindControl("txtrepl"), TextBox)

                    lblisamt = CType(e.Item.FindControl("lblisamt"), Label).Text
                    rgvliab = CType(e.Item.FindControl("rgvliab"), RangeValidator)
                    rgvpval = CType(e.Item.FindControl("rgvpval"), RangeValidator)
                    rgvswap = CType(e.Item.FindControl("rgvswap"), RangeValidator)
                    rgvqty = CType(e.Item.FindControl("rgvqty"), RangeValidator)
                    rgvrepl = CType(e.Item.FindControl("rgvrepl"), RangeValidator)

                    lblcomodity = CType(e.Item.FindControl("lblcomodity"), Label).Text
                    ddlcomodity = CType(e.Item.FindControl("ddlcomodity"), DropDownList)
                    If hdnstoptype.Value = "BGS" Then
                        BindBGSComodity(ddlcomodity)
                    Else
                        BindComodity(ddlcomodity)
                    End If
                    If lblflg = 1 Then
                        txtpval.Visible = False
                        rgvpval.Enabled = False
                        txtqty.Visible = False
                        rgvqty.Enabled = False
                        ddlcomodity.Visible = False
                        'If lblisamt = "True" Then
                        '    rgvrepl.MinimumValue = 1
                        'Else
                        '    rgvrepl.MinimumValue = 0
                        'End If
                    Else
                        'txtliab.Visible = False
                        'rgvliab.Enabled = False
                        txtswap.Visible = False
                        rgvswap.Enabled = False
                        txtrepl.Visible = False
                        rgvrepl.Enabled = False
                        'If lblisamt = "True" Then
                        '    rgvpval.MinimumValue = 1
                        'Else
                        '    rgvpval.MinimumValue = 0
                        'End If
                        If Not ddlcomodity.Items.FindByValue(lblcomodity) Is Nothing Then
                            ddlcomodity.Items.FindByValue(lblcomodity).Selected = True
                        End If
                    End If

                    txtatime = CType(e.Item.FindControl("txtatime"), TextBox)
                    txtdtime = CType(e.Item.FindControl("txtdtime"), TextBox)
                    lbstime = lblstime.Text
                    lbetime = lbletime.Text
                    txtatime.Attributes.Add("onchange", "return gettimevalidate('" & lbstime & "','" + lbetime & "','" & txtatime.ClientID & "','" & txtdtime.ClientID & "');")
                    txtdtime.Attributes.Add("onchange", "return gettimevalidate('" & lbstime & "','" + lbetime & "','" & txtatime.ClientID & "','" & txtdtime.ClientID & "');")

                    'for atm
                    If lblflg = 1 Then
                        If hdniscbrexists.Value = 1 Then
                            ddlservice.Enabled = False
                            txtrepl.Enabled = False
                            txtswap.Enabled = False
                        Else
                            ddlservice.Enabled = True
                            txtrepl.Enabled = True

                            ' shakti 
                            If hdnstoptypeid.Value = 1 Then ' for ATM

                                If hdncbrrequired.Value = True And lblisamt = True Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = False And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If

                            ElseIf hdnstoptypeid.Value = 5 Then ' for BNA

                                If hdncbrrequired.Value = True And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If


                            ElseIf hdnstoptypeid.Value = 6 Then ' for CRM


                                If hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "+" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = True And lblisamt = True And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = True
                                    txtswap.Enabled = True

                                ElseIf hdncbrrequired.Value = True And lblisamt = False And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = False And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                ElseIf hdncbrrequired.Value = False And lblisamt = True And hdnCRMOperator.Value = "+-" Then

                                    txtrepl.Enabled = False
                                    txtswap.Enabled = False

                                End If

                            End If


                            ' end



                        End If
                    End If

                    'for stop
                    If lblflg = 2 Then
                        If CType(e.Item.FindControl("hdnioclexists"), HiddenField).Value = "1" Then
                            ddlservice.Enabled = False
                            txtpval.Enabled = False
                        Else
                            ddlservice.Enabled = True
                            txtpval.Enabled = True
                        End If

                    End If
                    
            End Select
        End Sub

        Sub BindComodity(ByVal ddlcomodity As DropDownList)
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()

        End Sub

        Sub BindBGSComodity(ByVal ddlcomodity As DropDownList)

            Dim SqlQuery As String = "select commodityid comodityid,commodityname comodity from BGS_Commodity where parentid is null order by commodityname"

            Dim server_connection As String = ConfigurationManager.AppSettings("connectionString")
            Dim myConnection As New SqlConnection(server_connection)
            myConnection.Open()
            Dim da1 As New SqlDataAdapter
            Dim ds1 As New DataSet()
            Dim cmd As New SqlCommand(SqlQuery, myConnection)
            cmd.CommandType = CommandType.Text
            da1.SelectCommand = cmd
            da1.Fill(ds1)

            ddlcomodity.DataSource = ds1
            ddlcomodity.DataBind()

            myConnection.Close()

            ds1.Dispose()
            da1.Dispose()
            cmd.Dispose()

        End Sub





        Sub Submitvalue()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim val, res As Integer
            Try
                If Not pnlrpt.Visible = False Then
                    'Dim isservicechange As CheckBox
                    Dim iscounted As Label
                    Dim ddlservice, ddlcomodity As DropDownList
                    Dim dailyrunstopid As Label
                    Dim lbldailyrunid, lblano, lblatime, lbldtime, lblflg As Label
                    Dim txtatime, txtdtime, txtliab, txtswap, txtrepl, txtpval, txtkm, txtqty As TextBox
                    lblmessage.Text = ""
                    lblmessage1.Text = ""
                    For Each itm As RepeaterItem In Me.repeter.Items
                        'isservicechange = CType(itm.FindControl("isservicechange"), CheckBox)
                        dailyrunstopid = CType(itm.FindControl("dailyrunstopid"), Label)
                        ddlservice = CType(itm.FindControl("ddlservice"), DropDownList)
                        ddlcomodity = CType(itm.FindControl("ddlcomodity"), DropDownList)
                        iscounted = CType(itm.FindControl("lblcnt"), Label)
                        txtatime = CType(itm.FindControl("txtatime"), TextBox)
                        txtdtime = CType(itm.FindControl("txtdtime"), TextBox)

                        lblatime = CType(itm.FindControl("lblatime"), Label)
                        lbldtime = CType(itm.FindControl("lbldtime"), Label)

                        lblflg = CType(itm.FindControl("lblflg"), Label)

                        txtliab = CType(itm.FindControl("txtliab"), TextBox)

                        txtswap = CType(itm.FindControl("txtswap"), TextBox)
                        txtrepl = CType(itm.FindControl("txtrepl"), TextBox)
                        txtpval = CType(itm.FindControl("txtpval"), TextBox)
                        txtqty = CType(itm.FindControl("txtqty"), TextBox)
                        txtkm = CType(itm.FindControl("txtkm"), TextBox)
                        lblano = CType(itm.FindControl("lblano"), Label)
                        'If isservicechange.Checked = True Then
                        obj.dailyrunatmid = dailyrunstopid.Text
                        obj.servicetypeid = ddlservice.SelectedValue
                        obj.arrivaltime = objc.GetUSFormatDate(lblatime.Text & " " & txtatime.Text)
                        obj.departuretime = objc.GetUSFormatDate(lbldtime.Text & " " & txtdtime.Text)
                        obj.comodityid = ddlcomodity.SelectedItem.Value
                        obj.LiablityAmt = txtliab.Text
                        obj.parcelvalue = txtpval.Text
                        obj.swapAmt = txtswap.Text
                        obj.repelAmt = txtrepl.Text
                        obj.qty = txtqty.Text
                        obj.counted = iscounted.Text
                        obj.flg = lblflg.Text
                        obj.ModifiedBy = Session("userid")

                        obj.km = txtkm.Text
                        obj.dailyrunid = lblindex.Text

                        res = obj.CheckValidKmTimeforservice()
                       
                        If res = 0 Then
                            val = obj.Changeservice()
                            If val = 0 Then
                                lblmessage.Text = "Record modified Successfully...."
                            ElseIf val = -3 Then
                                lblmessage1.Text = lblmessage1.Text & lblano.Text & " Time allready exists  ...."
                                'Exit For
                            Else
                                lblmessage1.Text = lblmessage1.Text & lblano.Text & " Record Cannot be saved..."
                                'Exit For
                            End If
                        ElseIf res = 1 Then
                            lblmessage1.Text = lblmessage1.Text & lblano.Text & " Departure Date, KM error"
                            'Exit For
                        Else
                            lblmessage1.Text = lblmessage1.Text & lblano.Text & " Departure Date, KM error"
                            'Exit For
                        End If

                    Next

                    If lblmessage1.Text.Length > 0 Then
                        lblmessage.Text = lblmessage1.Text & " " & lblmessage.Text
                    Else
                        lblmessage.Text = lblmessage.Text
                    End If

                    For Each itm1 As DataListItem In Me.dlbc.Items
                        lbldailyrunid = CType(itm1.FindControl("lbldailyrunid"), Label)
                        If lbldailyrunid.Text = lblindex.Text Then
                            itm1.BackColor = Color.Yellow
                        End If
                    Next

                    obj.UpdateRouteLiabilityandtraveledtime(lbldid.Text)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Function ValidateData() As Boolean
            Try
                

                Dim ddlservice As DropDownList
                Dim lblano As Label
                Dim txtrepl, txtpval, txtswap As TextBox
                Dim i As Integer = 1
                Dim retval As Boolean = True
                Dim lblflg As String
                lblmessage.Text = ""
                Dim hdnstoptypeid As HiddenField

                For Each itm As RepeaterItem In Me.repeter.Items
                    ddlservice = CType(itm.FindControl("ddlservice"), DropDownList)
                    lblano = CType(itm.FindControl("lblano"), Label)
                    lblflg = CType(itm.FindControl("lblflg"), Label).Text
                    txtrepl = CType(itm.FindControl("txtrepl"), TextBox)
                    txtpval = CType(itm.FindControl("txtpval"), TextBox)
                    txtswap = CType(itm.FindControl("txtswap"), TextBox)
                    hdnstoptypeid = CType(itm.FindControl("hdnstoptypeid"), HiddenField)


                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    Dim itmST As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection

                    Dim replamount As Integer
                    Dim swapamount As Integer

                    If lblflg = 1 Then ' atm
                        If txtrepl.Text = "" Then
                            replamount = 0
                        Else
                            replamount = txtrepl.Text
                        End If


                        If txtswap.Text = "" Or txtswap.Text = 0 Then
                            swapamount = 0
                        Else
                            swapamount = txtswap.Text
                        End If



                    Else

                        If txtpval.Text = "" Then
                            replamount = 0
                        Else
                            replamount = txtpval.Text
                        End If
                    End If
                    
                    obj.WhereClause = "where servicetypeid = " & ddlservice.SelectedItem.Value
                    itmST = obj.Getservicetype(False)

                    If hdnstoptypeid.Value = 1 Then ' ATM


                        'If itmST(0).operator = "False" And itmST(0).isamtrequired = "True" And replamount = 0 Then
                        '    lblmessage.Text = lblmessage.Text & "Replenishment Amount required in row number " & i.ToString & ".<br>"
                        '    retval = False
                        'End If

                        If itmST(0).iscbrrequired = "True" And itmST(0).isamtrequired = "True" And replamount = 0 Then
                            lblmessage.Text = lblmessage.Text & "Replenishment Amount required in row number " & i.ToString & ".<br>"
                            retval = False
                        End If

                    ElseIf hdnstoptypeid.Value = 5 Then 'BNA

                        If itmST(0).iscbrrequired = "True" And itmST(0).isamtrequired = "True" And swapamount = 0 Then
                            lblmessage.Text = lblmessage.Text & "Swap Amount required in row number " & i.ToString & ".<br>"
                            retval = False
                        End If


                    ElseIf hdnstoptypeid.Value = 6 Then 'CRM


                        If itmST(0).iscbrrequired = "True" And itmST(0).isamtrequired = "True" And itmST(0).CRM_Operator = "-" And replamount = 0 Then

                            lblmessage.Text = lblmessage.Text & "Replenishment Amount required in row number " & i.ToString & ".<br>"
                            retval = False

                        ElseIf itmST(0).iscbrrequired = "True" And itmST(0).isamtrequired = "True" And itmST(0).CRM_Operator = "+" And swapamount = 0 Then

                            lblmessage.Text = lblmessage.Text & "Swap Amount required in row number " & i.ToString & ".<br>"
                            retval = False

                        ElseIf itmST(0).iscbrrequired = "True" And itmST(0).isamtrequired = "True" And itmST(0).CRM_Operator = "+-" And swapamount = 0 And replamount = 0 Then

                            lblmessage.Text = lblmessage.Text & "Replenishment and Swap Amount required in row number " & i.ToString & ".<br>"
                            retval = False

                        End If



                    End If

                    obj.Dispose()
                    itmST = Nothing
                    i = i + 1
                Next

                Return retval
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Function
        Sub Close()
            pnlrpt.Visible = False
        End Sub

        Protected Sub ibsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibsubmit.ServerClick
            If ValidateData() = True Then
                Submitvalue()
            End If
        End Sub

        'Protected Sub ibclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibclose.ServerClick
        '    Close()
        'End Sub
        Public Function GetPermission(ByVal pagename As String) As Long

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Long
            sqlParams(0) = New SqlParameter(("@PageName"), pagename)
            sqlParams(1) = New SqlParameter(("@groupid"), Session("GroupId"))
            sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
            sqlParams(2).Direction = ParameterDirection.Output
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
            RetValue = sqlParams(2).Value
            Session("IsAddAllowed") = (RetValue And 2) / 2
            Session("IsEditAllowed") = (RetValue And 4) / 4
            Session("IsDeleteAllowed") = (RetValue And 8) / 8
            Session("IsApproveAllowed") = (RetValue And 16) / 16
            Session("IsRejectAllowed") = (RetValue And 32) / 32
            Session("IsCopyAllowed") = (RetValue And 64) / 64
            Session("IsAddAtmAllowed") = (RetValue And 128) / 128
            Session("IsAddStopAllowed") = (RetValue And 256) / 256
            Session("IsCompleteAllowed") = (RetValue And 512) / 512
            Session("IsCloseRouteAllowed") = (RetValue And 1024) / 1024
            Session("IsBreakDown") = (RetValue And 4096) / 4096
            Session("IsCancelAtm") = (RetValue And 8192) / 8192
            Session("IsAssignAtmOffAllowed") = (RetValue And 32768) / 32768
            Session("IsAtmLockInformationAllowed") = (RetValue And 65536) / 65536
            Session("IsAtmAccessoriesAllowed") = (RetValue And 131072) / 131072
            Session("IsTransferTakeoverAllowed") = (RetValue And 262144) / 262144
            Session("IsAddAdhocATMAllowed") = (RetValue And 524288) / 524288
            Session("IsFinalizeAllow") = (RetValue And 1048576) / 1048576
            Session("IsAtmTransfer") = (RetValue And 2097152) / 2097152
            Session("IsReOpen") = (RetValue And 4194304) / 4194304
            ''' New Changes Start
            Session("IsCheckIn") = (RetValue And 536870912) / 536870912
            Session("IsCheckOut") = (RetValue And 1073741824) / 1073741824
            ''' New Changes End
            sqlParams = Nothing
            Return RetValue
        End Function


        '  Protected Sub repeter_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles repeter.ItemCommand

        'Dim ddlServicetype As DropDownList = e.Item.FindControl("ddlservice")
        'Dim txtliab As TextBox = e.Item.FindControl("txtliab")

        'If ddlServicetype.SelectedValue = 159 Then
        '    txtliab.Text = 0
        '    txtliab.Enabled = True

        'Else

        '    txtliab.Enabled = False

        'End If


        'End Sub

        Protected Sub ddlservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)

            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm

            Dim ddlservice As DropDownList = DirectCast(sender, DropDownList)
            Dim ri As RepeaterItem = DirectCast(ddlservice.Parent, RepeaterItem)

            Dim txtswap As TextBox = DirectCast(ri.FindControl("txtswap"), TextBox)
            Dim txtrepl As TextBox = DirectCast(ri.FindControl("txtrepl"), TextBox)

            Dim hdncbrrequired1 As Boolean    '= DirectCast(ri.FindControl("hdncbrrequired"), HiddenField)
            Dim hdnstoptypeid As HiddenField = DirectCast(ri.FindControl("hdnstoptypeid"), HiddenField)
            Dim hdnCRMOperator1 As String  '= DirectCast(ri.FindControl("hdnCRMOperator"), HiddenField)
            Dim lblisamt1 As Boolean ' = DirectCast(ri.FindControl("lblisamt"), Label)

            Dim servicetypeid As Integer
            Dim ds As DataSet


            servicetypeid = ddlservice.SelectedValue
            obj.servicetypeid = servicetypeid
            ds = obj.GetRoutesheetservices()

            If ds.Tables(0).Rows.Count > 0 Then


                hdncbrrequired1 = ds.Tables(0).Rows(0)("iscbrrequired")
                hdnCRMOperator1 = ds.Tables(0).Rows(0)("CRM_Operator")
                lblisamt1 = ds.Tables(0).Rows(0)("isamtrequired")


                If hdnstoptypeid.Value = 1 Then ' for ATM

                    If hdncbrrequired1 = True And lblisamt1 = True Then

                        txtrepl.Enabled = True
                        txtswap.Enabled = True

                    ElseIf hdncbrrequired1 = True And lblisamt1 = False Then

                        txtrepl.Text = 0

                        txtrepl.Enabled = False
                        txtswap.Enabled = True

                    ElseIf hdncbrrequired1 = False And lblisamt1 = True Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = False Then


                        txtrepl.Text = 0
                        txtswap.Text = 0

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    End If

                ElseIf hdnstoptypeid.Value = 5 Then ' for BNA

                    If hdncbrrequired1 = True And lblisamt1 = True Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = True

                    ElseIf hdncbrrequired1 = True And lblisamt1 = False Then

                        txtrepl.Text = 0
                        txtswap.Text = 0

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = True Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = False Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    End If


                ElseIf hdnstoptypeid.Value = 6 Then ' for CRM


                    If hdncbrrequired1 = True And lblisamt1 = True And hdnCRMOperator1 = "-" Then

                        txtrepl.Enabled = True
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = True And lblisamt1 = False And hdnCRMOperator1 = "-" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = False And hdnCRMOperator1 = "-" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = True And hdnCRMOperator1 = "-" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = True And lblisamt1 = True And hdnCRMOperator1 = "+" Then


                        txtrepl.Text = 0
                        txtrepl.Enabled = False
                        txtswap.Enabled = True

                    ElseIf hdncbrrequired1 = True And lblisamt1 = False And hdnCRMOperator1 = "+" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = False And hdnCRMOperator1 = "+" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = True And hdnCRMOperator1 = "+" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = True And lblisamt1 = True And hdnCRMOperator1 = "+-" Then

                        txtrepl.Enabled = True
                        txtswap.Enabled = True

                    ElseIf hdncbrrequired1 = True And lblisamt1 = False And hdnCRMOperator1 = "+-" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = False And hdnCRMOperator1 = "+-" Then


                        txtrepl.Text = 0
                        txtswap.Text = 0

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    ElseIf hdncbrrequired1 = False And lblisamt1 = True And hdnCRMOperator1 = "+-" Then

                        txtrepl.Enabled = False
                        txtswap.Enabled = False

                    End If

                End If


                ' end


            End If

        End Sub



    End Class

End Namespace
