Imports System.Data
Imports System.Data.SqlClient
'Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Web.UI.WebControls
Imports System.Text
Imports System
Namespace BASS
    Partial Class CheckOutMultiple
        Inherits System.Web.UI.Page
        Public cn As New SqlConnection
        Public cmd As New SqlCommand
        Public da As New SqlDataAdapter
        Public ds As New DataSet
        Public value As String
        Public Flag As String
        Private ViewFlag As Boolean
        Public ReadOnly IMAGE_DOWN As String = "~/Images/down.gif"
        Public ReadOnly IMAGE_UP As String = "~/Images/up.gif"
        Public ReadOnly ERROR_PAGE As String = "../../../ErrMessage.aspx"
        Public ReadOnly PAGE_SIZE As Integer = 20
        Private Image As String
        Private Image_Name As String
        Private bSearch As Boolean
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                Dim RetValue As Integer
                Master.Page.Title = "Checkout Users"
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("CheckOutMultiple.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        SortOrder = "fname"
                        If Session("IsCheckOut") = 1 Then
                            lblsearch.Text = "where employeeid=0"
                        Else
                            lblsearch.Text = "where employeeid = (select employeeid  from V_User where userid = " & Session("UserId") & ")"
                        End If
                        'SortOrder = "fname"
                        'lblsearch.Text = "where 1=2 and ischeck = 5"
                        BindStatus(Nothing)
                        bindbranch()
                        bindrole()
                    End If
                End If
                LblLogOutUser.Text = ""
                LblLoginUser.Text = ""
                LblLogOut.Visible = False
                LblLogOutUser.Visible = False

                'Me.BtnLoginUser.Attributes.Add("OnClick", "return isValidDate();")
                'Me.BtnLoginExitUser.Attributes.Add("OnClick", "return isValidDate();")
                'Me.BtnLoginUser.Attributes.Add("OnClick", "return isValidTime();")
                'Me.BtnLoginExitUser.Attributes.Add("OnClick", "return isValidTime();")
                    Me.BtnLoginUser.Attributes.Add("onclick", " return getconfirmLogin(this.checked,this.id,'Chklogin');")
                    Me.BtnLoginExitUser.Attributes.Add("onclick", " return getconfirmLogin(this.checked,this.id,'Chklogin');")

            Catch ex As Exception
                'ex.Message.ToString()
            End Try
        End Sub

        Protected Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound

            Dim ibsort As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
            End Select
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim imagebtndate1 As String
            Dim chksub As CheckBox
            Dim chkall As CheckBox
            Dim textbx1 As TextBox
            Dim textbxstrdate As String
            Dim textbxstrtime As String
            Dim textbx2 As TextBox
            Dim logindatetime As String
            Dim logindate As String
            Dim logintime As String
            Dim ONLY_TIME As String = "javascript:if((event.keyCode < 48) ||(event.keyCode > 58)){alert('Only Enter Time');event.returnValue = false;}"
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    chkall = CType(e.Item.FindControl("CHK1"), CheckBox)
                    chkall.Attributes.Add("OnClick", "SelectAll(this.checked,this.id,'Chklogin');")
                Case ListItemType.Item
                    imagebtndate1 = CType(e.Item.FindControl("lbllogindatetime"), Label).Text
                    'logindatetime = imagebtndate1 'imagebtndate1.ToString
                    'logindate = logindatetime.ToString
                    ''logindate = FormatDateTime(logindatetime.ToString, DateFormat.ShortDate)
                    'logintime = FormatDateTime(logindatetime.ToString, DateFormat.LongTime)
                    chksub = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    textbx1 = CType(e.Item.FindControl("currdate"), TextBox)
                    textbxstrdate = Convert.ToString(textbx1.Text)
                    textbx2 = CType(e.Item.FindControl("currtime"), TextBox)
                    textbxstrtime = textbx2.Text
                    'textbx1.Attributes.Add("onblur", "return isValidDate('" & textbx1.ClientID & "')")
                    'textbx1.Attributes.Add("onblur", "return isValidDate('" & textbx1.ClientID & "')")
                    'textbx2.Attributes.Add("OnKeyPress", ONLY_TIME)
                    'currtime.Attributes.Add("onblur", "return isValidTime('" & currtime.ClientID & "')")
                    'textbx2.Attributes.Add("onblur", "return isValidTime('" & textbx2.ClientID & "')")


                    Dim firstdate As String = objcommon.getBritishFormatDate(imagebtndate1)
                    Dim firsttime As String = objcommon.gettime(imagebtndate1)
                    Dim secondtime As String = objcommon.gettime(textbxstrtime)
                    Dim seconddate As String = textbx1.Text 'Convert.ToDateTime(textbxstrdate).ToString  ' Format(CDate(textbxstrdate), "MM/dd/yyyy")
                    chksub.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")
                    textbx2.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")
                    textbx1.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")

                    'chksub.Attributes.Add("onclick", "return getDateTimeValidation('11','11','11','11','rahul','thorat');")
                Case ListItemType.AlternatingItem
                    imagebtndate1 = CType(e.Item.FindControl("lbllogindatetime"), Label).Text
                    logindatetime = imagebtndate1 'imagebtndate1.ToString
                    logindate = FormatDateTime(logindatetime.ToString, DateFormat.ShortDate)
                    logintime = FormatDateTime(logindatetime.ToString, DateFormat.LongTime)
                    chksub = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    textbx1 = CType(e.Item.FindControl("currdate"), TextBox)
                    textbxstrdate = textbx1.Text
                    textbx2 = CType(e.Item.FindControl("currtime"), TextBox)
                    textbxstrtime = textbx2.Text
                    'textbx1.Attributes.Add("onblur", "return isValidDate('" & textbx1.ClientID & "')")
                    Dim firstdate As String = objcommon.getBritishFormatDate(Format(imagebtndate1))
                    Dim firsttime As String = objcommon.gettime(imagebtndate1)
                    Dim secondtime As String = objcommon.gettime(textbxstrtime)
                    Dim seconddate As String = textbx1.Text
                    chksub.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")
                    'textbx2.Attributes.Add("OnKeyPress", ONLY_TIME)
                    'textbx2.Attributes.Add("onblur", "return isValidTime('" & textbx2.ClientID & "')")
                    textbx2.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")
                    textbx1.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check out','Check In');")

            End Select
        End Sub
        Public Function getdate1(ByVal str As String) As String
            Dim dt As String
            Dim tm As String
            Dim dtandtm As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            dt = objcommon.getBritishFormatDate(CDate(str))
            tm = objcommon.gettime(str)
            dtandtm = dt & " " & tm
            Return dtandtm
        End Function
        Public Function gettime(ByVal str2 As String) As String
            Dim curdate As String
            curdate = Format(str2, "HH:mm")
            Return curdate
        End Function
        Public Function getdate() As String
            Dim tm As String
            tm = Format(System.DateTime.Now, "dd/MM/yyyy")
            Return tm
        End Function
        Public Function gettime() As String
            Dim curdate As String
            curdate = Format(System.DateTime.Now, "HH:mm")
            Return curdate
        End Function
        Private Sub bindrole()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Try
                'obj.WhereClause = " where employeetypeid in (2,14,15,16,13)"
                obj.OrderBy = " order by employeetype"
                drrole.DataSource = obj.Getdesignation(True)
                drrole.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Protected Sub BtnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnHome.Click
            Response.Redirect("~/default.aspx")
        End Sub
        Protected Sub BtnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLogin.Click
            Response.Redirect("CheckInMutiple.aspx")
        End Sub
        Protected Sub BtnLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLogout.Click
            Response.Redirect("CheckOutMultiple.aspx")
        End Sub
        Protected Sub BtnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnCancel.Click
            Response.Redirect("CheckList.aspx")
        End Sub
        Private Sub bindbranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Try
                drbranch.DataSource = obj.Getbranch(True)
                obj.WhereClause = Session("BRANCH_IDS")
                drbranch.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindStatus(ByVal ComandName As String)
            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.LoginUsers
            Dim objPds As New PagedDataSource
            objStatus.WhereClause = lblsearch.Text.ToString
            Dim currpage As Integer
            If Not ComandName Is Nothing Then SortOrder = ComandName
            If Not SortAscending Then
                objStatus.OrderBy = " Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objStatus.OrderBy = " Order by " & SortOrder
                Image = IMAGE_UP
            End If
            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If
            objStatus.WhereClause = lblsearch.Text
            objPds.DataSource = objStatus.GetCheckIn()
            objPds.AllowPaging = True
            objPds.PageSize = PAGE_SIZE
            objPds.CurrentPageIndex = currpage - 1
            If (objPds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objPds.CurrentPageIndex = currpage - 1
            End If
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;&nbsp;Of&nbsp;&nbsp;" & objPds.PageCount
            dlbc.DataSource = objPds 'obj.GetRegister(False)
            Me.dlbc.DataBind()
            ViewState("pagecount") = objPds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objPds.PageCount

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



        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click


            'Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                Dim strQuery As New StringBuilder

                If Convert.ToInt32(Me.drbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & drbranch.SelectedValue) Else strQuery.Append(" and branchid =" & drbranch.SelectedValue)
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(Session("BRANCH_IDS"))
                End If


                If Not Textfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fullname like  '%" & Textfname.Text.Trim & "%'") Else strQuery.Append(" and fullname like '%" & Textfname.Text.Trim & "%'")
                End If
                'If Not Textmname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE mname like  '" & Textmname.Text.Trim & "%'") Else strQuery.Append(" or mname like  '" & Textmname.Text.Trim & "%'")
                'End If
                'If Not Textlname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like  '" & Textlname.Text.Trim & "%'") Else strQuery.Append(" or lname like  '" & Textlname.Text.Trim & "%'")
                'End If



                If Convert.ToInt32(Me.drrole.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where employeetypeid =" & drrole.SelectedValue) Else strQuery.Append(" and employeetypeid =" & drrole.SelectedValue)
                End If

                ' If strQuery.Length = 0 Then strQuery.Append(" where employeetypeid in (2,14,15,16,13)") Else strQuery.Append(" and employeetypeid in (2,14,15,16,13)")
                'lblsearch.Text = strQuery.ToString
                ' BindStatus(lblsearch.Text.ToString)

                lblsearch.Text = strQuery.ToString
                If Session("IsCheckOut") = 1 Then
                    lblsearch.Text = strQuery.ToString
                Else
                    lblsearch.Text = "where employeeid = (select employeeid  from V_User where userid = " & Session("UserId") & ")"
                End If
                BindStatus(Nothing)
                FillPages()
            Catch ex As Exception
                Call TrapError(ex)

            End Try
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStatus(imgbtn.CommandName)
        End Sub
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
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            BindStatus(Nothing)
        End Sub
        Private Sub FillPages()
            Dim i As Integer
            ddlpages.Items.Clear()
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../ErrMessage.aspx")
            traperror.Dispose()

        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub


        Public Sub SubmitValue(ByVal VReturn As Boolean)
            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.LoginUsers
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try

                If Page.IsValid Then

                    Dim Chklogin As CheckBox
                    Dim LblCheckid, lblfullname As Label
                    Dim currdate, currtime As TextBox
                    Dim userid As Integer
                    Dim users As String
                    users = ""
                    Dim Retunrvalue As Integer
                    Dim inusers As String
                    inusers = ""
                    Dim allusers As String
                    allusers = ""
                    For Each itm As DataListItem In Me.dlbc.Items
                        userid = Session("userid")
                        currdate = CType(itm.FindControl("currdate"), TextBox)
                        LblCheckid = CType(itm.FindControl("LblCheckid"), Label)
                        lblfullname = CType(itm.FindControl("lblfullname"), Label)
                        currtime = CType(itm.FindControl("currtime"), TextBox)
                        'strlogouttime = currdate.Text & " " & currtime.Text
                        Chklogin = CType(itm.FindControl("chklogin"), CheckBox)
                        If Chklogin.Checked = True Then
                            objStatus.logoutdatetime = objcommon.GetUSFormatDate(currdate.Text) & " " & currtime.Text
                            objStatus.checkid = Val(LblCheckid.Text)
                            objStatus.userid = userid
                            Retunrvalue = objStatus.UpdateCheckIn()
                            If Retunrvalue = 0 Then
                                inusers = lblfullname.Text + "," + inusers.ToString
                            End If
                            If Len(inusers) > 0 Then
                                LblLoginUser.Text = Left(inusers.ToString, Len(inusers.ToString) - 1)
                            End If
                            If Retunrvalue = -1 Then
                                allusers = lblfullname.Text + "," + allusers.ToString
                                VReturn = True
                                LblLogOut.Visible = True
                                LblLogOutUser.Visible = True
                            End If
                            If Len(allusers) > 0 Then
                                LblLogOutUser.Text = Left(allusers.ToString, Len(allusers.ToString) - 1)
                            End If
                        End If
                    Next
                End If
                If VReturn = False Then
                    objcommon.Dispose()
                    objStatus.Dispose()
                    Response.Redirect("CheckList.aspx")
                Else
                    BindStatus(Nothing)
                    objcommon.Dispose()
                    objStatus.Dispose()
                End If
                ' BindStatus(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Protected Sub BtnLoginUser_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoginUser.ServerClick
            SubmitValue(True)
        End Sub
#Region "code for submit button  that uses datatable for data update this will execute p only once"

        'Private Function GetDataGridDataSet() As DataTable
        '    Dim t_stop As New DataTable
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim dgr As DataGridItem
        '    t_stop.TableName = "T_TimeSheet"
        '    Dim checkid As New DataColumn("checkid", System.Type.GetType("System.Int64"))
        '    Dim employeeid As New DataColumn("employeeid", System.Type.GetType("System.Int64"))
        '    Dim checkindatetime As New DataColumn("checkindatetime", System.Type.GetType("System.String"))
        '    Dim checkinempid As New DataColumn("checkinempid", System.Type.GetType("System.Int64"))
        '    Dim checkoutdatetime As New DataColumn("checkoutdatetime", System.Type.GetType("System.String"))
        '    Dim checkoutempid As New DataColumn("checkoutempid", System.Type.GetType("System.Int64"))
        '    Dim isCheck As New DataColumn("isCheck", System.Type.GetType("System.Int64"))
        '    'Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
        '    'Dim StopDesc As New DataColumn("StopDesc", System.Type.GetType("System.String"))
        '    'Dim Message As New DataColumn("Message", System.Type.GetType("System.String"))
        '    t_stop.Columns.Add(checkid)
        '    t_stop.Columns.Add(employeeid)
        '    t_stop.Columns.Add(checkindatetime)
        '    t_stop.Columns.Add(checkinempid)
        '    t_stop.Columns.Add(checkoutdatetime)
        '    t_stop.Columns.Add(checkoutempid)
        '    t_stop.Columns.Add(isCheck)
        '    'currdate()
        '    'currtime()
        '    'lbllogindatetime()
        '    'lbllogindatetimedisplay()
        '    'lblcheckinempid()
        '    Dim dr As DataRow
        '    For Each dgr In Me.dlbc.Items
        '        Dim chk As CheckBox
        '        chk = CType(dgr.FindControl("Chklogin"), CheckBox)
        '        If chk.Checked = True Then
        '            Dim lbllogindatetime, lbllogindatetimedisplay, lblcheckinempid As Label
        '            lbllogindatetime = CType(dgr.FindControl("lbllogindatetime"), Label)
        '            lbllogindatetimedisplay = CType(dgr.FindControl("lbllogindatetimedisplay"), Label)
        '            lblcheckinempid = CType(dgr.FindControl("lblcheckinempid"), Label)
        '            currdate()
        '            currtime()
        '            dr = t_stop.NewRow()
        '            dr("stopid") = Me.dlbc.DataKeys(dgr.ItemIndex)
        '            dr("statusid") = ConfigurationManager.AppSettings("StopTO")
        '            dr("newstatusid") = ConfigurationManager.AppSettings("StopActive")
        '            dr("TOapprovedby") = Session("userid")
        '            dr("StopName") = lblstopname.Text
        '            dr("StopDesc") = lblstopdesc.Text
        '            t_stop.Rows.Add(dr)
        '        End If
        '    Next
        '    objcommon.Dispose()
        '    Return t_stop
        'End Function
        'Private Sub SubmitValues(ByVal VReturn As Boolean)
        '    Dim ds As New DataSet
        '    Dim dt As New DataTable
        '    Dim RetVal As Integer
        '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim jscript As String
        '    Dim MessageFlag As Boolean = False
        '    Try
        '        dt = GetDataGridDataSet()
        '        If dt.Rows.Count >= 1 Then
        '            For Each itm As DataRow In dt.Rows
        '                obj.stopid = itm("stopid")
        '                obj.NewStatusID = itm("newstatusid")
        '                obj.statusid = itm("statusid")
        '                obj.TOapprovedby = itm("TOapprovedby")
        '                RetVal = obj.ApproveTO()
        '                itm("retval") = RetVal
        '                itm("message") = GetMessage(RetVal)
        '            Next
        '            ds.Tables.Add(dt)
        '            Session("stopds") = ds
        '            MessageFlag = True

        '        Else
        '            ' Me.lblmessage.Text = "Please select atleast one stop."
        '        End If

        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '        If MessageFlag = True Then
        '            objcommon.UpdateStopXml()
        '            objcommon.Dispose()
        '            If VReturn = True Then
        '                jscript = "<script language=JavaScript>window.opener.location.reload(true); window.close(); <" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '            Else
        '                Server.Transfer("Message.aspx?flg=TOA")
        '            End If
        '        Else
        '            ' Me.lblmessage.Text = "Please contact to System Administrator"
        '        End If

        '    End Try

        'End Sub
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        'Private Sub SubmitValues(ByVal VReturn As Boolean)
        '    Dim ds As New DataSet
        '    Dim dt As New DataTable
        '    Dim RetVal As Integer
        '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim jscript As String
        '    Dim MessageFlag As Boolean = False
        '    Try
        '        If dt.Rows.Count >= 1 Then
        '            For Each itm As DataRow In dt.Rows
        '                obj.stopid = itm("stopid")
        '                obj.NewStatusID = itm("newstatusid")
        '                obj.statusid = itm("statusid")
        '                obj.TOapprovedby = itm("TOapprovedby")
        '                RetVal = obj.ApproveTO()
        '                itm("retval") = RetVal
        '                itm("message") = GetMessage(RetVal)
        '            Next
        '            ds.Tables.Add(dt)
        '            Session("stopds") = ds
        '            MessageFlag = True
        '        Else
        '            ' Me.lblmessage.Text = "Please select atleast one stop."
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '        If MessageFlag = True Then
        '            objcommon.UpdateStopXml()
        '            objcommon.Dispose()
        '            If VReturn = True Then
        '                jscript = "<script language=JavaScript>window.opener.location.reload(true); window.close(); <" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '            Else
        '                Server.Transfer("Message.aspx?flg=TOA")
        '            End If
        '        Else
        '            ' Me.lblmessage.Text = "Please contact to System Administrator"
        '        End If
        '    End Try
        'End Sub

        'Private Function GetMessage(ByVal RetVal As Integer) As String
        '    Dim msg As String = Nothing
        '    Select Case RetVal
        '        Case 0
        '            msg = "Success"
        '        Case -1
        '            msg = "Stop status is changed."
        '        Case -2
        '            msg = "Contact to system administrator."
        '    End Select
        '    Return msg
        'End Function


#End Region


        Protected Sub BtnLoginExitUser_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoginExitUser.ServerClick
            SubmitValue(False)
        End Sub
    End Class
End Namespace