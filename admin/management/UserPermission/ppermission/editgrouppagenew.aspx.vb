Imports System.IO
Imports System
Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Public Class editgrouppagenew
        Inherits System.Web.UI.Page
        Protected WithEvents rfvGroup As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvPage As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lbsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents cblPermission As System.Web.UI.WebControls.CheckBoxList
        'Protected WithEvents rfvPermission As System.Web.UI.WebControls.RequiredFieldValidator
        Protected dgItem As DataGridItem
        Protected CheckBox As System.Web.UI.WebControls.CheckBox
        Private Editflg As String
        Private GroupId As Integer
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean = True
        Protected WithEvents atype As AccessTypeControl

        Public ChkdItems As String = ""
        Public SortField As String = ""
        Public ChkBxIndex As String = ""
        Public PageId As String = ""
        Public BxChkd As Boolean = False
        Public CheckedItems As ArrayList
        Private GroupPageId As Integer
        'Anil
        Private objStrScript, objStrAccessid As String
        Private strScript, StrAllScript As String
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
            Dim RetValue As Integer
            Dim ObjAuthorize As New Admin.BrinksArya.BusinessLogicLayer.Authorize
            Try
                'ddlGroup.Focus()
                Master.Page.Title = " Edit Group Page"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "grouppagenew.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    Session("isSave") = ""
                    'RetValue = 15
                    'chkAccess.Attributes.Add("onClick", "ViewCheck(1);")
                    If RetValue >= 0 Then
                        If Editflg = "1" Then
                            If (RetValue And 1) / 1 Then
                                Session("IsAddAllowed") = (RetValue And 2) / 2
                                Session("IsEditAllowed") = (RetValue And 4) / 4
                                Session("IsDeleteAllowed") = (RetValue And 8) / 8
                                Call BindGroup()
                                Call BindPageDDL(-1, -1)
                                Call BindInterface()
                                GroupId = Session("GroupId")
                                'ddlGroup.Items.FindByValue(GroupId).Selected = True
                                ' Populate Page list box
                                dgPage.CurrentPageIndex = 0
                                dgPage.PagerStyle.Mode = PagerMode.NumericPages
                                dgPage.PageSize = PAGE_SIZE
                                dgPage.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                                'Ading new record
                                lbltitle.Text = "You are adding new Group Permission"
                                Call BindPage(-1, "PageId")
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetValue And 4) / 4 Then
                                dgPage.CurrentPageIndex = 0
                                dgPage.PagerStyle.Mode = PagerMode.NumericPages
                                dgPage.PageSize = PAGE_SIZE
                                dgPage.PagerStyle.HorizontalAlign = HorizontalAlign.Right

                                Dim PageId As Integer = Request.QueryString("Pid")
                                GroupId = Request.QueryString("id")
                                Dim InterfaceId As Integer = Request.QueryString("Iid")
                                Me.RangeValidator1.Visible = True
                                'grouppageid = Request.QueryString("gpid")
                                'ddlGroup.Enabled = False
                                Call BindGroup()
                                Call BindInterface()
                                'Call BindPageDDL(-1, -1)
                                Call BindGroupPage(GroupId, InterfaceId)
                                Me.ddlpage.Items.FindByValue(PageId).Selected = True
                                Call GetGroupPage(GroupId, PageId)
                                Me.ddlinterface1.Items.FindByValue(InterfaceId).Selected = True
                                Call BindEditPage(PageId, GroupId, InterfaceId)
                                lbltitle.Text = "You are modifying Group Permission information"

                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                    Else
                        ViewFlag = False
                    End If
                    'ibsearch.Attributes.Add("onclick", "return getListSelectedValues();")
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindGroupPage(ByVal GroupId As Integer, ByVal InterfaceId As Integer)
            Dim obj As New Admin.BrinksArya.BusinessLogicLayer.GroupPages
            obj.WhereClause = " where groupid=" & GroupId & " and interfaceid=" & InterfaceId
            obj.OrderBy = " order by PageDesc"
            Me.ddlpage.DataSource = obj.GetGroupPageDtl(True)
            Me.ddlpage.DataBind()
            obj.Dispose()
        End Sub
        Private Sub BindPageDDL(ByVal groupid As Integer, ByVal interfaceid As Integer)
            Dim objpage As New Admin.BrinksArya.BusinessLogicLayer.Page
            objpage.OrderBy = " Order by pagedesc"
            ddlpage.DataSource = objpage.GetPageNew(groupid, interfaceid, True)
            ddlpage.DataBind()
        End Sub
        Private Sub BindInterface()
            Me.ddlinterface1.Items.Clear()
            Dim ObjInterface As New BrinksArya.BusinessLogicLayer.Interface1
            ' List Group page records
            Me.ddlinterface1.DataSource = ObjInterface.GetInterface()
            Me.ddlinterface1.DataBind()
        End Sub
        '*************************************************************
        'BindGroup() binds data to drop down box
        '*************************************************************
        Private Sub BindGroup()
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            Try
                ddlGroup.DataSource = ObjGroup.GetGroup(True)
                ddlGroup.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        '*************************************************************
        'BindPage() binds data to drop down box
        '*************************************************************
        Private Sub BindPage(ByVal nGId As Integer, ByVal ComandName As String)
            Dim ObjPage As New BrinksArya.BusinessLogicLayer.Page
            Dim InterfaceId As Integer

            If nGId = -1 Then
                InterfaceId = -1
            Else
                InterfaceId = Me.ddlinterface1.SelectedItem.Value
            End If

            Try
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle Sort Order
                If Not SortAscending Then
                    ObjPage.OrderBy = " Order by " & SortOrder & " desc "
                    ObjPage.OrderBy = " Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjPage.OrderBy = " Order by " & SortOrder
                    ObjPage.OrderBy = " Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                If Me.ddlpage.SelectedItem.Value <> "" Then ObjPage.WhereClause = "  and pageid=" & Me.ddlpage.SelectedItem.Value

                Dim GetVeh As ArrayList = ObjPage.GetPageNew(nGId, InterfaceId, False)
                dgPage.DataSource = GetVeh
                dgPage.DataBind()
                BindScript()
                If GetVeh.Count > 0 Then Me.btnsubmit.Visible = True Else Me.btnsubmit.Visible = False
                Call PagePosition.PageInfo(Me.dgPage.PageCount, Me.dgPage.CurrentPageIndex, GetVeh.Count)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindEditPage(ByVal Pageid As Integer, ByVal GroupId1 As Integer, ByVal InterfaceId As Integer)
            Dim ObjPage As New BrinksArya.BusinessLogicLayer.GroupPages
            Try
                ObjPage.WhereClause = " where pageid=" & Pageid & " and groupid=" & GroupId1 & " and interfaceid=" & InterfaceId
                Dim GetVeh As ArrayList = ObjPage.GetGroupPageDtl(False)
                dgPage.DataSource = GetVeh
                dgPage.DataBind()
                If GetVeh.Count > 0 Then Me.btnsubmit.Visible = True Else Me.btnsubmit.Visible = False
                Call PagePosition.PageInfo(Me.dgPage.PageCount, Me.dgPage.CurrentPageIndex, GetVeh.Count)
                'BindScript()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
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
        ' SortAscending property is tracked in ViewState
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
        '*********************************************************************
        ' SortMe() subroutine sorts the record on sort key values
        '*********************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Try
                Dim imgbtn As ImageButton = CType(sender, ImageButton)
                Image_Name = imgbtn.CommandArgument
                If Editflg = "1" Then Call BindPage(ddlGroup.SelectedItem.Value, imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                If Editflg = "1" Then Call BindPage(ddlGroup.SelectedItem.Value, imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        '**********************************************************************
        ' GetGroupPage(ByVal GroupId As Integer, ByVal PageId As Integer) subroutin fetches GroupPage record
        ' and displays into textfields
        '**********************************************************************
        Private Sub GetGroupPage(ByVal GroupId As Integer, ByVal PageId As Integer)
            Dim ObjGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Try
                ddlGroup.Items.FindByValue(GroupId).Selected = True
                ObjGP.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'GetGroupPage
        Private Sub dgPage_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgPage.ItemDataBound
            Dim ucAOType As New AccessTypeControl
            Dim ibsort As ImageButton
            Dim ibHrdSrt1 As ImageButton
            Dim ibHrdSrt2 As ImageButton
            Dim lbHdr1 As LinkButton
            Dim lbHdr2 As LinkButton
            Dim lblinterfaceid, lblpageaccessid As Label
            Dim lblaccessid As Label

            Dim interfaceid As Integer
            Dim accessid, pageaccessid As Long
            Dim chkbox As CheckBoxList

            Dim a, i As Integer


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                        ibsort.Attributes.Add("onclick", "return getListSelectedValues();")
                    End If

                    lbHdr1 = CType(e.Item.FindControl("lbPageId"), LinkButton)
                    lbHdr1.Attributes.Add("onclick", "return getListSelectedValues();")

                    lbHdr2 = CType(e.Item.FindControl("lbPage"), LinkButton)
                    lbHdr2.Attributes.Add("onclick", "return getListSelectedValues();")

                    ibHrdSrt1 = CType(e.Item.FindControl("ibPageId"), ImageButton)
                    ibHrdSrt1.Attributes.Add("onclick", "return getListSelectedValues();")

                    ibHrdSrt2 = CType(e.Item.FindControl("ibpage"), ImageButton)
                    ibHrdSrt2.Attributes.Add("onclick", "return getListSelectedValues();")

                Case ListItemType.Item
                    lblinterfaceid = CType(e.Item.FindControl("lblinterfaceid"), Label)
                    lblaccessid = CType(e.Item.FindControl("lblaccessid"), Label)
                    lblpageaccessid = CType(e.Item.FindControl("lblpageaccessid"), Label)

                    interfaceid = Convert.ToInt32(lblinterfaceid.Text)
                    accessid = Convert.ToInt64(lblaccessid.Text)
                    pageaccessid = Convert.ToInt64(lblpageaccessid.Text)

                    ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)

                    ucAOType.InterfaceId = interfaceid

                    If Editflg = "2" Then
                        ucAOType.IsEdit = True
                        ucAOType.AccessId = pageaccessid
                        ucAOType.PageAccessId = accessid
                    Else
                        ucAOType.IsEdit = False
                        ucAOType.AccessId = accessid
                    End If

                    ucAOType.LoadPermission()
                    chkbox = CType(ucAOType.FindControl("cblright"), CheckBoxList)
                    BindScriptStr(chkbox)
                Case (ListItemType.AlternatingItem)
                    lblinterfaceid = CType(e.Item.FindControl("lblinterfaceid"), Label)
                    lblaccessid = CType(e.Item.FindControl("lblaccessid"), Label)
                    lblpageaccessid = CType(e.Item.FindControl("lblpageaccessid"), Label)

                    interfaceid = Convert.ToInt32(lblinterfaceid.Text)
                    accessid = Convert.ToInt64(lblaccessid.Text)
                    pageaccessid = Convert.ToInt64(lblpageaccessid.Text)

                    ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                    ucAOType.InterfaceId = interfaceid


                    If Editflg = "2" Then
                        ucAOType.IsEdit = True
                        ucAOType.AccessId = pageaccessid
                        ucAOType.PageAccessId = accessid
                    Else
                        ucAOType.IsEdit = False
                        ucAOType.AccessId = accessid
                    End If
                    ucAOType.LoadPermission()

                    chkbox = CType(ucAOType.FindControl("cblright"), CheckBoxList)
                    BindScriptStr(chkbox)
            End Select

        End Sub
        Private Sub BindScriptStr(ByVal objchk As Object)
            Dim j As Integer
            For j = 0 To objchk.Items.Count() - 1
                objStrScript = objStrScript & "document.all." & objchk.ClientID & "_" & j & ".checked = objval;,"
                objStrAccessid = objStrAccessid & objchk.Items(j).value & ","
            Next
        End Sub
        Private Sub BindCaseScript()
            Dim k, m As Integer
            Dim strprint As String = ""
            Dim strbreak As String = ""
            Dim strchkbox As String = ""
            Dim objAccessStr() As String
            Dim objAccessid() As String

            If objStrScript <> "" Then
                objStrScript = objStrScript.Substring(0, objStrScript.Length - 1)
                objAccessStr = objStrScript.Split(",")
            Else
                objAccessStr = strbreak.Split(",")
            End If
            If objStrAccessid <> "" Then
                objStrAccessid = objStrAccessid.Substring(0, objStrAccessid.Length - 1)
                objAccessid = objStrAccessid.Split(",")
            Else
                objAccessid = strbreak.Split(",")
            End If

            For k = 0 To Me.chkAccess.Items.Count - 1
                strprint = "case " & Me.chkAccess.Items(k).Value & ":" & Environment.NewLine
                For m = 0 To objAccessStr.Length - 1
                    If objAccessid(m) = Me.chkAccess.Items(k).Value Then
                        strchkbox = strchkbox & objAccessStr(m).ToString & Environment.NewLine
                    End If
                Next
                strbreak = Environment.NewLine & "break;" & Environment.NewLine
                strScript = strScript & strprint & strchkbox & strbreak
                strchkbox = ""

                'chkAccess.Items(k).Attributes.Add("OnClick", "ViewCheck(" & chkAccess.Items(k).Value & ")")
                'chkAccess.Items(k).Attributes("OnClick") = String.Format("ViewCheck({0});", chkAccess.Items(k).Value)
            Next
            'Dim itmlist As ListItem
            'For Each itmlist In chkAccess.Items
            '    itmlist.Attributes.Add("OnClick", "ViewCheck(" & itmlist.Value & ")")
            'Next

        End Sub
        Private Sub AddnonScript(ByVal objchk As CheckBoxList, ByVal a As Integer)
            For a = 0 To objchk.Items.Count - 1
                objchk.Items(a).Attributes("OnClick") = String.Format("ViewCheck({0},'{1}',{2});", chkAccess.Items(a).Value, chkAccess.ClientID, a)
            Next
        End Sub

        Private Sub BindScript()
            Call AddnonScript(chkAccess, 0)
            Call BindCaseScript()
            Dim strBuilder As New StringBuilder
            strBuilder.Append("<script language='javascript'>")
            strBuilder.Append("function ViewCheck(objCase,objName,objcount){")
            'strBuilder.Append("alert(objName);")
            strBuilder.Append("var cb = document.getElementById(objName + '_' + objcount);")
            'strBuilder.Append("alert(objName + '_' + objcount);")
            strBuilder.Append("if (cb.checked == true){")
            strBuilder.Append("var objval = true; }")
            strBuilder.Append("else{var objval = false; }")
            strBuilder.Append(" switch(objCase){")
            strBuilder.Append(strScript)
            strBuilder.Append("}")
            strBuilder.Append("}")
            strBuilder.Append("</script>")
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "jss", strBuilder.ToString)
        End Sub
        Private Sub BindAccessID()
            Me.chkAccess.Visible = True
            Dim ObjPagePermission As New Admin.BrinksArya.BusinessLogicLayer.PagePermission
            ObjPagePermission.Interfaceid = Me.ddlinterface1.SelectedItem.Value
            Me.chkAccess.DataSource = ObjPagePermission.GetPagePermission()
            Me.chkAccess.DataBind()
            ObjPagePermission.Dispose()
        End Sub
        Private Sub dgPage_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgPage.UpdateCommand
            'Dim servername As String = ConfigurationManager.AppSettings("WebServerName") & Request.ApplicationPath
            Dim servername As String = Nothing
            Dim obj As New GroupPages
            Dim dr As SqlDataReader
            dr = obj.GetWebServerIP()
            While dr.Read()
                If ConfigurationManager.AppSettings("ServerType") = "CSC" Then
                    servername = "http://" & dr("localname").ToString & Request.ApplicationPath
                ElseIf ConfigurationManager.AppSettings("ServerType") = "Live" Then
                    servername = "https://" & dr("serverip").ToString & Request.ApplicationPath
                End If
            End While

            lblmsg.Text = ""
            Dim gpid As Integer = dgPage.DataKeys(e.Item.ItemIndex)
            Dim groupid As Integer = ddlGroup.SelectedItem.Value
            Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            'Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            Dim objGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim mnobj As New BrinksArya.BusinessLogicLayer.MenuWriter
            Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            Dim ExceptionId As Integer
            Dim Exception As Integer
            Dim ErrMsg As String = ""
            Try
                SetDirectoryToNormal("Js")
                SetDirectoryToNormal("Includes")

                objGP.GroupId = groupid
                objGP.PageId = pageid
                objGP.AccessId = at
                objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                objGP.AddedBy = Session("UserId")
                If at = 0 Then
                    lblmsg.Text = "Please Select atleast one Permission"
                Else
                    ExceptionId = objGP.Save()
                    If ExceptionId >= 0 Then

                        Exception = mnobj.GeneratejsMenu(groupid)
                        If Exception = "-11" Then
                            lblmsg.Text = "Menu Generation Interrupted, Please Contact Administrator"
                        Else
                            mnobj.GetMenuInc(servername)
                            Call BindPage(groupid, "PageId")
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                dr.Close()
                dr = Nothing
                obj.Dispose()
                objGP.Dispose()
                ObjCommon.Dispose()
                mnobj.Dispose()
            End Try

        End Sub
        Private Sub SetDirectoryToNormal(ByVal DicName As String)
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & DicName
            Dim lngDirSize As Long = 0
            Dim objDirInfo As DirectoryInfo = New DirectoryInfo(path)
            Dim arrChildFiles As Array = objDirInfo.GetFiles()
            Dim objChildFile As FileInfo

            For Each objChildFile In arrChildFiles
                File.SetAttributes(objChildFile.FullName, FileAttributes.Normal)
            Next
        End Sub

        '********************************************************************
        'dgGroup_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgPage_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgPage.PageIndexChanged
            Try
                dgPage.CurrentPageIndex = e.NewPageIndex
                Call BindPage(ddlGroup.SelectedItem.Value, Nothing)
                Call GetUnCheck()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgtm_PageIndexChanged
        Private Sub GetUnCheck()
            Dim a As Integer
            For a = 0 To Me.chkAccess.Items.Count - 1
                chkAccess.Items(a).Selected = False
            Next
        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                If Editflg = "1" Then
                    GroupId = ddlGroup.SelectedItem.Value
                    hdnlblGroupId.Text = GroupId
                    dgPage.CurrentPageIndex = 0
                    Editflg = "1"
                    Call BindAccessID()
                    Call BindPage(GroupId, "PageId")
                    'Call AddnonScript(chkAccess, 0)
                    Session("isSave") = ""
                ElseIf Editflg = "2" Then
                    dgPage.CurrentPageIndex = 0
                    BindEditPage(Me.ddlpage.SelectedItem.Value, Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Session("isSave") = ""
                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Protected Sub ddlGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGroup.SelectedIndexChanged
            If Editflg = "1" Then
                If Me.ddlGroup.SelectedItem.Value = "" Then
                    Call BindPageDDL(-1, -1)
                    Me.chkAccess.Visible = False
                    Call BindPage(-1, "PageId")
                Else
                    Call BindPageDDL(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Me.chkAccess.Visible = False
                    Call BindPage(-1, "PageId")
                End If
            ElseIf Editflg = "2" Then
                If Me.ddlGroup.SelectedItem.Value = "" Then
                    Call BindGroupPage(-1, -1)
                    Me.chkAccess.Visible = False
                    Call BindEditPage(-1, -1, -1)
                Else
                    Call BindGroupPage(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Me.chkAccess.Visible = False
                    Call BindEditPage(-1, -1, -1)
                End If
            End If
        End Sub
        Protected Sub ddlinterface1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlinterface1.SelectedIndexChanged
            If Editflg = "1" Then
                If Me.ddlGroup.SelectedItem.Value = "" Then
                    Call BindPageDDL(-1, -1)
                    Me.chkAccess.Visible = False
                    Call BindPage(-1, "PageId")
                Else
                    Call BindPageDDL(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Me.chkAccess.Visible = False
                    Call BindPage(-1, "PageId")
                End If
            ElseIf Editflg = "2" Then
                If Me.ddlGroup.SelectedItem.Value = "" Then
                    Call BindGroupPage(-1, -1)
                    Me.chkAccess.Visible = False
                    Call BindEditPage(-1, -1, -1)
                Else
                    Call BindGroupPage(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Me.chkAccess.Visible = False
                    Call BindEditPage(-1, -1, -1)
                End If
            End If
        End Sub

        Protected Sub btnsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            If Session("isSave") = "" Then
                If Editflg = 1 Then
                    Call GetCheckBoxValues(Me.dgPage, "hdnaccessid")
                    Call BindPage(Me.ddlGroup.SelectedItem.Value, "PageId")
                    Call GetUnCheck()
                    Call BindPageDDL(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    Session("isSave") = "1"
                ElseIf Editflg = 2 Then
                    GetEditPage(Me.dgPage)
                    Me.RangeValidator1.Visible = True
                    'Call BindGroupPage(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                    'BindPage(Me.ddlGroup.SelectedItem.Value, "PageId")
                End If

            Else
                Me.lblmessage.Text = REC_EXISTS
            End If
            
        End Sub
        Private Sub GetEditPage(ByVal objdg As DataGrid)
            Dim accessid As Long
            Dim grouppageid As Integer
            Dim RetVal As Integer
            Dim obj As New Admin.BrinksArya.BusinessLogicLayer.GroupPages
            For Each dgItem In objdg.Items
                accessid = CType(dgItem.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue()
                grouppageid = CType(dgItem.FindControl("lblgrouppageid"), Label).Text
            Next
            obj.grouppageid = grouppageid
            obj.AccessId = accessid
            obj.modifiedby = Session("UserId")
            RetVal = obj.Modify()

            If accessid = 0 Then
                BindPage(-1, "PageId")
                Call BindGroupPage(Me.ddlGroup.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
            End If

            If RetVal > 0 Then
                Me.lblmessage.Text = REC_MODIDIED
            Else
                Me.lblmessage.Text = "<b><i><font color=red size=2>Error While Editing A Record</font></i></b>"
            End If


        End Sub
        Private Sub GetCheckBoxValues(ByVal objdg As DataGrid, ByVal objTxt As String)
            'CheckedItems = New ArrayList
            Dim accessid As Integer
            Dim sql As String = "select * from T_GroupPage where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim dstrans As New DataSet
            Try
                con.Open()
                adapters.FillSchema(ds, SchemaType.Source, "T_GroupPage")
                For Each dgItem In objdg.Items
                    PageId = objdg.DataKeys(dgItem.ItemIndex)
                    'accessid = CType(dgItem.FindControl(objTxt), TextBox).Text
                    accessid = CType(dgItem.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue()
                    If accessid > 0 Then
                        rownew = ds.Tables(0).NewRow
                        rownew("groupid") = Me.ddlGroup.SelectedItem.Value
                        rownew("pageid") = PageId
                        rownew("accessid") = accessid
                        rownew("isdeleted") = 0
                        rownew("addedon") = Now()
                        rownew("addedby") = Session("UserId")
                        ds.Tables(0).Rows.Add(rownew)
                    End If
                Next
                Dim cb As New SqlCommandBuilder(adapters)
                adapters = cb.DataAdapter
                adapters.Update(ds, "T_GroupPage")
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                con.Close()
            End Try
        End Sub

    End Class

End Namespace
