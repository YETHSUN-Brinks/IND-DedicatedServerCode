Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS
    Public Class mr
        Inherits System.Web.UI.Page
        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private dr As SqlDataReader
        Private currpage As Integer
        Private _masterrunatmstopids As String
        Private _masterrunid As Integer

        Public Property masterrunatmstopids() As String
            Get
                Return _masterrunatmstopids
            End Get
            Set(ByVal Value As String)
                _masterrunatmstopids = Value
            End Set
        End Property

        Public Property masterrunid() As Integer
            Get
                Return _masterrunid
            End Get
            Set(ByVal Value As Integer)
                _masterrunid = Value
            End Set
        End Property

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
            Master.Page.Title = "Master Run Creation."
            Dim RetValue As Integer
            Try
                If Not Page.IsPostBack Then
                    txtfname.Focus()

                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("mr.aspx") 'This function returns value based on rights assigned to that Page'

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '

                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            'txtday.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtroute.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            'txtshift.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            BindBranch() 'bind branch dropdownlist'
                            BindRunType() ' shakti 15032017
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True 'if branch items is not found or null ,it will make branch dropdownlist seleced true based on Sessio("branchid") '


                            If Session("branchid") = 1 Then

                                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " "


                            ElseIf Session("branchid") <> 1 Then

                                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and runtypeid=6 " & " "


                            End If

                            'Session("BRANCH_IDS") it contained all branchids which are assigned to that user '
                            Call BindMRRun("masterrunid") 'Binds Master Run Parent DataGrid '

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        '******************************
        'Binds a Branch dropdownlist'
        '******************************
        Sub BindBranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True) 'Gets Branch Collection'
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        Sub BindRunType()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Dim Branchid As String
            'Branchid = Session("BRANCH_ID")
            Branchid = Session("branchid")


            If Branchid = "0" Then

                Objbranch.WhereClause = "where runtypeid in (2,4,6,7)"   'changes done by kiran

            ElseIf Branchid <> "1" Then

                Objbranch.WhereClause = "where runtypeid=6"

            End If

            ddlruntype.DataSource = Objbranch.GetRunType(True)
            ddlruntype.DataBind()
            ddlruntype.Items.Insert(0, "--Select--")
            Objbranch.Dispose()


        End Sub





        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
        '***************************************
        'Bind a Parent Master Run Datagrid '
        '***************************************
        Sub BindMRRun(ByVal ComandName As String)
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Dim objpds As New PagedDataSource
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objMr.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objMr.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            'Currpage  property is tracked in ViewState of Currentpage
            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If
            objMr.WhereClause = lblsearch.Text
            objpds.DataSource = objMr.GetMasterRun() 'Gets Master Run Collection
            objpds.AllowPaging = True
            objpds.PageSize = PAGE_SIZE
            objpds.CurrentPageIndex = currpage - 1
            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If
            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            ViewState("pagecount") = objpds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            'it displays Total no of pages  current page'

        End Sub
        '*************************************************************************************************
        ' this function called when user Clicks on Run No of parent Master Run DataGrid
        ' it Binds Child dataGrid with List of ATM or Stop Previously Added into that Master Run'
        '*************************************************************************************************
        Public Function BindAtmMR(ByVal masterrunid As Integer, ByVal runtypeid As Integer) As SqlDataReader
            Try
                Dim objatmMr As New BASS.BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                    objatmMr.WhereClause = " where updated=1 and masterrunid=" & masterrunid
                Else
                    objatmMr.WhereClause = " where masterrunid=" & masterrunid
                End If
                objatmMr.OrderBy = " order by arrivaltime "
                dr = objatmMr.GetMasterRunAtmStop() 'Gets Collection of previously Added ATM or Stop of a Selected Master Run id '                
                Return dr
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Function

        Public Function BindAtmMR1(ByVal masterrunid As Integer) As SqlDataReader
            Try
                Dim objatmMr As New BASS.BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                objatmMr.WhereClause = " where updated=1 and masterrunid=" & masterrunid
                objatmMr.OrderBy = " order by arrivaltime "
                dlbc1.DataSource = objatmMr.GetMasterRunAtmStop1()
                dlbc1.DataBind()
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Function

        '**********************************************
        'counts number of pages contained in DataGrid'
        '**********************************************
        Private Sub FillPages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub
        '***********************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '***********************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindMRRun(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindMRRun(imgbtn.CommandName)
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
        '*************************************************
        ' SortAscending property is tracked in ViewState
        '*************************************************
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
       
        '******************************
        'Formats Date with HH:MM Format
        '******************************
        Private Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function

        Protected Sub dlbc1_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles dlbc1.Disposed
            dr.Close() 'it closes the sqldatareader'
        End Sub

        Protected Sub Selected_data(ByVal sender As Object, ByVal e As ImageClickEventArgs)
            'Dim dlbc1 As DataList
            'Dim ChkStop As CheckBox
            'Dim lblmrid As Label

            'For Each itm As DataListItem In Me.dlbc.Items
            '    dlbc1 = CType(itm.FindControl("dlbc1"), DataList)
            '    If dlbc1 Is Nothing Then
            '    Else
            '        Dim str As String
            '        str = ""
            '        For Each itm1 As DataListItem In Me.dlbc1.Items
            '            ChkStop = CType(itm1.FindControl("ChkStop"), CheckBox)
            '            lblmrid = CType(itm1.FindControl("lblmrid"), Label)
            '            If ChkStop.Checked = True Then
            '                ''str = str & " , " & LblProductId.Text.ToString
            '                If str.Length = 0 Then
            '                    str = lblmrid.Text.ToString
            '                Else
            '                    str = str & " , " & lblmrid.Text.ToString
            '                End If
            '            End If
            '        Next
            '    End If
            'Next
        End Sub
        '**********************************************************************************************
        'it check whether it is stop or ATM.it id=0 then it delete ATM Entry  from T_MasterRunATM Table
        'if id=1 then it deletes Stop Entry from T_MasterRunstop table
        '***********************************************************************************************
        Protected Sub MrAtmDelete(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Dim masterrunatmid As String = CType(sender, ImageButton).CommandName
                Dim ids As Integer = CType(sender, ImageButton).AlternateText
                Obj.masterrunatmid = masterrunatmid
                If ids = 0 Then
                    'ExceptionId = Obj.Delete()
                End If
                If ids = 1 Then
                    'ExceptionId = Obj.StopDelete()
                End If
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindMRRun(Nothing) 'Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub

        Protected Sub dlbc1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.ItemCommand
            If TypeOf e.CommandSource Is ImageButton Then
                Dim cmd As String = CType(e.CommandSource, ImageButton).CommandName
                Dim inc As Integer = 0

                If cmd = "DeleteData" Then

                    Dim ChkStop As CheckBox
                    Dim lblmrid As Label
                    Dim lblmraid As Label


                    For Each itm As DataListItem In Me.dlbc.Items
                        dlbc1 = CType(itm.FindControl("dlbc1"), DataList)
                        If dlbc1 Is Nothing Then
                        Else
                            Dim str As String = ""
                            For Each itm1 As DataListItem In Me.dlbc1.Items
                                ChkStop = CType(itm1.FindControl("ChkStop"), CheckBox)
                                lblmrid = CType(itm1.FindControl("lblmrid"), Label)
                                lblmraid = CType(itm1.FindControl("lblmraid"), Label)

                                If ChkStop.Checked = True Then
                                    If str.Length = 0 Then
                                        str = lblmrid.Text.ToString
                                    Else
                                        str = str & "," & lblmrid.Text.ToString
                                    End If
                                    inc = inc + 1
                                End If
                                masterrunid = lblmraid.Text
                            Next
                            masterrunatmstopids = str
                        End If
                    Next
                End If
                If inc > 0 Then
                    Call StopsDelete(masterrunid, masterrunatmstopids)
                Else
                    'Dim jscript As String
                    'jscript = "<script language=JavaScript>alert(' Please Select at least one Atm or Stops ')<" & "/" & "script>"
                    'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    'Exit Sub
                End If
            End If
        End Sub

        Public Sub StopsDelete(ByVal masterrunid As Integer, ByVal masterrunatmstopids As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Obj.masterrunid = masterrunid
                Obj.masterrunatmstopids = masterrunatmstopids
                Obj.AddedBy = Session("UserId")
                ExceptionId = Obj.RemoveStopsAndAtms()

                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindMRRun(Nothing) 'Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub
        '**********************************************************************************
        'its child Data Grid dlbc_ItemDataBound() called when Item gets bound to a datagrid
        '**********************************************************************************
        Public Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim ibdelete1 As ImageButton
            Dim hlaedit As HyperLink
            Dim statmid As Label
            Dim masterrunatmid, runtypeid As Integer
            Dim masterrunid, statmids As Integer
            Dim lblarrivaltime As Label
            Dim mrid As string
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    ibdelete1 = CType(e.Item.FindControl("ibdelete11"), ImageButton)
                    ibdelete1.Attributes.Add("onclick", " return getconfirmDelete(this.checked,this.id,'ChkStop');")
                   
                Case ListItemType.Item
                    masterrunatmid = CType(e.Item.FindControl("lblmrid"), Label).Text
                    masterrunid = CType(e.Item.FindControl("lblmraid"), Label).Text
                    runtypeid = CType(e.Item.FindControl("lblruntypeid"), Label).Text
                    hlaedit = CType(e.Item.FindControl("hlaedit"), HyperLink)
                    hlaedit.ToolTip = EDIT_RECORD
                    statmid = CType(e.Item.FindControl("statmid"), Label)
                    statmids = statmid.Text
                    If statmids = 1 Then
                        hlaedit.NavigateUrl = "mrupdatestops.aspx?flg=3&msid=" & masterrunid & "&mraid=" & masterrunatmid
                        'Redirect to mrupadeestops page with parameters master run id and master run ATM id '     
                    End If
                    If statmids = 0 Then
                        If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                            hlaedit.NavigateUrl = "mrupdateatm.aspx?flg=3&mid=" & masterrunid & "&mraid=" & masterrunatmid
                            'Redirect to mrupdateatm page with parameters master run id and master run ATM id ' 
                        ElseIf runtypeid = 6 Then
                            hlaedit.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                        End If
                    End If
                    lblarrivaltime = CType(e.Item.FindControl("lblarrivaltime"), Label)
                    lblarrivaltime.Text = GetTime(lblarrivaltime.Text) 'calls GetTime Function' 

                Case ListItemType.AlternatingItem
                    runtypeid = CType(e.Item.FindControl("lblruntypeid"), Label).Text
                    masterrunatmid = CType(e.Item.FindControl("lblmrid"), Label).Text
                    masterrunid = CType(e.Item.FindControl("lblmraid"), Label).Text
                    hlaedit = CType(e.Item.FindControl("hlaedit"), HyperLink)
                    hlaedit.ToolTip = EDIT_RECORD
                    If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                        hlaedit.NavigateUrl = "mrupdateatm.aspx?flg=3&mid=" & masterrunid & "&mraid=" & masterrunatmid
                        'Redirect to mrupdateatm page with parameters master run id and master run ATM id ' 
                    ElseIf runtypeid = 6 Then
                        hlaedit.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                    End If
                    statmid = CType(e.Item.FindControl("statmid"), Label)
                    statmids = statmid.Text
                    If statmids = 1 Then
                        hlaedit.NavigateUrl = "mrupdatestops.aspx?flg=3&msid=" & masterrunid & "&mraid=" & masterrunatmid
                        'Redirect to mrupadeestops page with parameters master run id and master run ATM id '     
                    End If
                    If statmids = 0 Then
                        If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                            hlaedit.NavigateUrl = "mrupdateatm.aspx?flg=3&mid=" & masterrunid & "&mraid=" & masterrunatmid
                            'Redirect to mrupdateatm page with parameters master run id and master run ATM id ' 
                        ElseIf runtypeid = 6 Then
                            hlaedit.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                        End If
                    End If

                    lblarrivaltime = CType(e.Item.FindControl("lblarrivaltime"), Label)
                    lblarrivaltime.Text = GetTime(lblarrivaltime.Text)  'calls GetTime Function' 
                Case ListItemType.SelectedItem
                    masterrunatmid = CType(e.Item.FindControl("lblmrid"), Label).Text
                    masterrunid = CType(e.Item.FindControl("lblmraid"), Label).Text
                    hlaedit = CType(e.Item.FindControl("hlaedit"), HyperLink)
                    hlaedit.ToolTip = EDIT_RECORD
                    If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                        hlaedit.NavigateUrl = "mrupdateatm.aspx?flg=3&mid=" & masterrunid & "&mraid=" & masterrunatmid
                        'Redirect to mrupdateatm page with parameters master run id and master run ATM id ' 
                    ElseIf runtypeid = 6 Then
                        hlaedit.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                    End If

                    statmid = CType(e.Item.FindControl("statmid"), Label)
                    statmids = statmid.Text
                    If statmids = 1 Then
                        hlaedit.NavigateUrl = "mrupdatestops.aspx?flg=3&msid=" & masterrunid & "&mraid=" & masterrunatmid
                        'Redirect to mrupadeestops page with parameters master run id and master run ATM id '     
                    End If
                    If statmids = 0 Then
                        If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                            hlaedit.NavigateUrl = "mrupdateatm.aspx?flg=3&mid=" & masterrunid & "&mraid=" & masterrunatmid
                            'Redirect to mrupdateatm page with parameters master run id and master run ATM id ' 
                        ElseIf runtypeid = 6 Then
                            hlaedit.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                        End If
                    End If

                    lblarrivaltime = CType(e.Item.FindControl("lblarrivaltime"), Label)
                    lblarrivaltime.Text = GetTime(lblarrivaltime.Text)  'calls GetTime Function'

            End Select
        End Sub
        '****************************************************
        'dlbc_ItemDataBound()when Item gets bound to a datagrid
        '****************************************************
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound
            Dim cmddel, cmddel1, imgcomplete, imgcomplete1 As ImageButton
            Dim ibsort, ibtransfer As ImageButton
            Dim hledit, hledit1, hladhoc, hladhoc1 As HyperLink
            Dim hladd As HyperLink

            Dim hleplus, hleplus1 As HyperLink
            Dim hleplus2, hleplus3 As HyperLink
            Dim helcopy, helcopy1 As HyperLink
            Dim lblcomplete, lblcomplete1, lblgandtlid, lblcnt, LblRunType, LblRunTypeId, lblruntypeS, lblruntypes1 As Label
            Dim masterrunid As Integer

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    masterrunid = dlbc.DataKeys(e.Item.ItemIndex) 'Gets key value of Each record in DataGrid listing'
                    'FindControl() finds a control in the datagrid'
                    labmrid.Text = masterrunid

                    LblRunTypeId = CType(e.Item.FindControl("LblRunTypeId"), Label)
                    LblRunType = CType(e.Item.FindControl("LblRunType"), Label)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    imgcomplete = CType(e.Item.FindControl("imgcomplete"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editmr.aspx?flg=2&id=" & masterrunid 'Redirects to editmr page with masterrun id as parameter'

                    If LblRunTypeId.Text = 6 Then
                        hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                        hleplus.ToolTip = "Add New Atm"
                        hleplus.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                    Else
                        hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                        hleplus.ToolTip = "Add New Atm"
                        hleplus.NavigateUrl = "mraddatm.aspx?flg=1&mid=" & masterrunid 'Redirects to mraddatm page with masterrun id as parameter'
                    End If

                    hleplus2 = CType(e.Item.FindControl("hleplus2"), HyperLink)
                    If Session("IsAddStopAllowed") = 1 Then
                        If LblRunTypeId.Text = "4" Then
                            hleplus2.Visible = False
                        Else
                            hleplus2.Visible = True
                            hleplus2.ToolTip = "Add New Stop"
                            hleplus2.NavigateUrl = "mraddstop.aspx?flg=1&msid=" & masterrunid 'Redirects to mraddstop page with masterrun id as parameter'
                        End If
                    End If

                    hladhoc = CType(e.Item.FindControl("hladhoc"), HyperLink)
                    hladhoc.ToolTip = "Add Adhoc Atm"
                    hladhoc.NavigateUrl = "mraddadhocrun.aspx?flg=1&msid=" & masterrunid 'Redirects to mraddadhocrun page with masterrun id as parameter'

                    helcopy = CType(e.Item.FindControl("helcopy"), HyperLink)
                    helcopy.ToolTip = "Copy Master Run"

                    lblgandtlid = CType(e.Item.FindControl("lblbrid"), Label)
                    helcopy.NavigateUrl = "copymrrunnew.aspx?flg=1&mid=" & masterrunid & "&bid=" & lblgandtlid.Text.Trim & "&rid=" & LblRunTypeId.Text 'Redirects to copymrrunnew page with masterrun id as parameter'

                    lblcomplete = CType(e.Item.FindControl("lblcomplete"), Label)
                    If lblcomplete.Text = "False" Then
                        helcopy.Visible = False
                        imgcomplete.Visible = Session("IsCompleteAllowed") 'Check whether user has rigths to complete a Master Run then user can view complete image '
                        e.Item.BackColor = System.Drawing.Color.Cyan
                    Else
                        helcopy.Visible = Session("IsCopyAllowed") 'Check whether user has rigths to Copy a Master Run then user can view complete image '
                        imgcomplete.Visible = False
                    End If
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow(1,'" & labmrid.Text & "',0);")

                    lblcnt = CType(e.Item.FindControl("lblcnt"), Label)

                    If lblcnt.Text > 0 Then
                        ibtransfer.Visible = Session("IsAtmTransfer")
                    Else
                        ibtransfer.Visible = False
                    End If

                    If LblRunTypeId.Text = "2" Then
                        LblRunType.Text = "Daily Run"
                    ElseIf LblRunTypeId.Text = "4" Then
                        LblRunType.Text = "FLM Run"
                    ElseIf LblRunTypeId.Text = "6" Then
                        LblRunType.Text = "Holiday Run"
                    ElseIf LblRunTypeId.Text = "1" Then
                        LblRunType.Text = "Master Run"
                    ElseIf LblRunTypeId.Text = "3" Then
                        LblRunType.Text = "Add Hoc Run"
                    ElseIf LblRunTypeId.Text = "7" Then
                        LblRunType.Text = "EOD RUN"
                    Else
                        LblRunType.Text = ""
                    End If

                    ''START - Added by Wasim on 17/01/2017
                    'If LblRunTypeId.Text = "6" Then
                    '    ibtransfer.Visible = True
                    'Else
                    '    ibtransfer.Visible = True
                    'End If
                    ''END - Added by Wasim on 17/01/2017

                Case (ListItemType.AlternatingItem)

                    imgcomplete = CType(e.Item.FindControl("imgcomplete"), ImageButton)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    masterrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    labmrid.Text = masterrunid

                    LblRunTypeId = CType(e.Item.FindControl("LblRunTypeId"), Label)
                    LblRunType = CType(e.Item.FindControl("LblRunType"), Label)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editmr.aspx?flg=2&id=" & masterrunid

                    If LblRunTypeId.Text = 6 Then
                        hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                        hleplus.ToolTip = "Add New Atm"
                        hleplus.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                    Else
                        hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                        hleplus.ToolTip = "Add New Atm"
                        hleplus.NavigateUrl = "mraddatm.aspx?flg=1&mid=" & masterrunid 'Redirects to mraddatm page with masterrun id as parameter'
                    End If
                   
                    hleplus2 = CType(e.Item.FindControl("hleplus2"), HyperLink)
                    If Session("IsAddStopAllowed") = 1 Then
                        If LblRunTypeId.Text = "4" Then
                            hleplus2.Visible = False
                        Else
                            hleplus2.Visible = True
                            hleplus2.ToolTip = "Add New Stop"
                            hleplus2.NavigateUrl = "mraddstop.aspx?flg=1&msid=" & masterrunid 'Redirects to mraddstop page with masterrun id as parameter'
                        End If
                    End If

                    helcopy = CType(e.Item.FindControl("helcopy"), HyperLink)
                    helcopy.ToolTip = "Copy Master Run "

                    lblgandtlid = CType(e.Item.FindControl("lblbrid"), Label)
                    helcopy.NavigateUrl = "copymrrunnew.aspx?flg=1&mid=" & masterrunid & "&bid=" & lblgandtlid.Text.Trim & "&rid=" & LblRunTypeId.Text 'Redirects to copymrrunnew page with masterrun id as parameter'

                    lblcomplete = CType(e.Item.FindControl("lblcomplete"), Label)
                    If lblcomplete.Text = "False" Then
                        helcopy.Visible = False
                        imgcomplete.Visible = Session("IsCompleteAllowed") 'Check whether user has rigths to complete a Master Run then user can view complete image '
                        e.Item.BackColor = System.Drawing.Color.Cyan
                    Else
                        helcopy.Visible = Session("IsCopyAllowed") 'Check whether user has rigths to Copy a Master Run then user can view complete image '
                        imgcomplete.Visible = False
                    End If
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow(1,'" & labmrid.Text & "',0);")
                    lblcnt = CType(e.Item.FindControl("lblcnt"), Label)

                    If lblcnt.Text > 0 Then
                        ibtransfer.Visible = Session("IsAtmTransfer")
                    Else
                        ibtransfer.Visible = False
                    End If
                    If LblRunTypeId.Text = "2" Then
                        LblRunType.Text = "Daily Run"
                    ElseIf LblRunTypeId.Text = "4" Then
                        LblRunType.Text = "FLM Run"
                    ElseIf LblRunTypeId.Text = "6" Then
                        LblRunType.Text = "Holiday Run"
                    ElseIf LblRunTypeId.Text = "1" Then
                        LblRunType.Text = "Master Run"
                    ElseIf LblRunTypeId.Text = "3" Then
                        LblRunType.Text = "Add Hoc Run"
                    ElseIf LblRunTypeId.Text = "7" Then
                        LblRunType.Text = "EOD RUN"
                    Else
                        LblRunType.Text = ""
                    End If

                    ''START - Added by Wasim on 17/01/2017
                    'If LblRunTypeId.Text = "6" Then
                    '    ibtransfer.Visible = True
                    'Else
                    '    ibtransfer.Visible = True
                    'End If
                    ''END - Added by Wasim on 17/01/2017

                Case ListItemType.SelectedItem

                    imgcomplete1 = CType(e.Item.FindControl("imgcomplete1"), ImageButton)
                    masterrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    labmrid.Text = masterrunid
                    cmddel1 = CType(e.Item.FindControl("cmddel1"), ImageButton)
                    cmddel1.Attributes.Add("onclick", "return getconfirm();")

                    lblruntypeS = CType(e.Item.FindControl("lblruntypeS"), Label)
                    lblruntypes1 = CType(e.Item.FindControl("lblruntypeS1"), Label)

                    hledit1 = CType(e.Item.FindControl("hledit1"), HyperLink)
                    hledit1.ToolTip = EDIT_RECORD
                    hledit1.NavigateUrl = "editmr.aspx?flg=2&id=" & masterrunid

                    'hleplus1 = CType(e.Item.FindControl("hleplus1"), HyperLink)
                    'hleplus1.ToolTip = "Add New Atm"
                    'hleplus1.NavigateUrl = "mraddatm.aspx?flg=1&mid=" & masterrunid 'Redirects to mraddatm page with masterrun id as parameter'

                    If lblruntypeS.Text = 6 Then
                        hleplus1 = CType(e.Item.FindControl("hleplus"), HyperLink)
                        If hleplus1 IsNot Nothing Then
                            hleplus1.ToolTip = "Add New Atm"
                            hleplus1.NavigateUrl = "../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & masterrunid 'Redirects to HRMasterRun for adding atm for Holiday run'
                        End If
                    Else
                        hleplus1 = CType(e.Item.FindControl("hleplus1"), HyperLink)
                        hleplus1.ToolTip = "Add New Atm"
                        hleplus1.NavigateUrl = "mraddatm.aspx?flg=1&mid=" & masterrunid 'Redirects to mraddatm page with masterrun id as parameter'
                    End If

                    hleplus3 = CType(e.Item.FindControl("hleplus3"), HyperLink)
                    If Session("IsAddStopAllowed") = 1 Then
                        If lblruntypeS.Text = "4" Then
                            hleplus3.Visible = False
                        Else
                            hleplus3.Visible = True
                            hleplus3.ToolTip = "Add New Stop"
                            hleplus3.NavigateUrl = "mraddstop.aspx?flg=1&msid=" & masterrunid 'Redirects to mraddstop page with masterrun id as parameter'
                        End If
                    End If

                    hladhoc1 = CType(e.Item.FindControl("hladhoc1"), HyperLink)
                    hladhoc1.ToolTip = "Add Adhoc Atm"
                    hladhoc1.NavigateUrl = "mraddadhocrun.aspx?flg=1&msid=" & masterrunid 'Redirects to mraddadhocrun page with masterrun id as parameter'


                    helcopy1 = CType(e.Item.FindControl("helcopy1"), HyperLink)
                    helcopy1.ToolTip = "Copy Master Run"

                    lblgandtlid = CType(e.Item.FindControl("lblgandtlid"), Label)
                    helcopy1.NavigateUrl = "copymrrunnew.aspx?flg=1&mid=" & masterrunid & "&bid=" & lblgandtlid.Text.Trim & "&rid=" & lblruntypeS.Text

                    lblcomplete1 = CType(e.Item.FindControl("lblcomplete1"), Label)
                    If lblcomplete1.Text = "False" Then
                        helcopy1.Visible = False
                        imgcomplete1.Visible = Session("IsCompleteAllowed") 'Check whether user has rigths to complete a Master Run then user can view complete image '
                        e.Item.BackColor = System.Drawing.Color.Cyan
                    Else
                        helcopy1.Visible = Session("IsCopyAllowed") 'Check whether user has rigths to Copy a Master Run then user can view complete image '
                        imgcomplete1.Visible = False
                    End If

                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow(1,'" & labmrid.Text & "',0);")
                    lblcnt = CType(e.Item.FindControl("lblcnt"), Label)

                    If lblcnt.Text > 0 Then
                        ibtransfer.Visible = Session("IsAtmTransfer")
                    Else
                        ibtransfer.Visible = False
                    End If

                    If lblruntypeS.Text = "2" Then
                        lblruntypes1.Text = "Daily Run"
                    ElseIf lblruntypeS.Text = "4" Then
                        lblruntypes1.Text = "FLM Run"
                    ElseIf lblruntypeS.Text = "1" Then
                        lblruntypes1.Text = "Master Run"
                    ElseIf lblruntypeS.Text = "6" Then
                        lblruntypes1.Text = "Holiday Run"
                    ElseIf lblruntypeS.Text = "3" Then
                        lblruntypes1.Text = "Add Hoc Run"
                    ElseIf lblruntypeS.Text = "7" Then
                        lblruntypes1.Text = "EOD RUN"
                    Else
                        lblruntypes1.Text = ""
                    End If
            End Select

        End Sub
        '**********************************************************
        'dlbc_ItemCommand()when Datagrid Item commnad has clicked 
        '**********************************************************
        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            If TypeOf e.CommandSource Is LinkButton Then
                Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                If cmd = "select" Then
                    CType(source, DataList).SelectedIndex = e.Item.ItemIndex
                Else
                    CType(source, DataList).SelectedIndex = -1
                End If

                Call BindMRRun(Nothing)
            End If
            If TypeOf e.CommandSource Is ImageButton Then
                Dim cmd1 As String = CType(e.CommandSource, ImageButton).CommandName
                If cmd1 = "DeleteData" Then
                    Call MrDelete(e)
                End If
            End If


        End Sub

        '***************************************
        'bind datagrid with filtered records
        '***************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                ddlpages.Items.Clear()

                strQuery.Append(Session("BRANCH_IDS"))

                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '%" & Objcommon.StringHandler(txtfname.Text.Trim) & "%'") Else strQuery.Append(" and runno like '%" & Objcommon.StringHandler(txtfname.Text.Trim) & "%'")
                End If
                If Not ddlday.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno = " & Objcommon.StringHandler(ddlday.SelectedItem.Value.Trim)) Else strQuery.Append(" and dayno = " & Objcommon.StringHandler(ddlday.SelectedItem.Value.Trim))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & Objcommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & Objcommon.StringHandler(txtroute.Text.Trim))
                End If
                If Not ddlshift.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid = " & Objcommon.StringHandler(ddlshift.SelectedItem.Value.Trim)) Else strQuery.Append(" and shiftid =" & Objcommon.StringHandler(ddlshift.SelectedItem.Value.Trim))
                End If

                If Not txtatmoff1.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmofficer1empname like '%" & Objcommon.StringHandler(txtatmoff1.Text) & "%'") Else strQuery.Append(" and atmofficer1empname like '%" & Objcommon.StringHandler(txtatmoff1.Text) & "%'")
                End If
                If Not txtatmoff2.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmofficer2empname like '%" & Objcommon.StringHandler(txtatmoff2.Text) & "%'") Else strQuery.Append(" and atmofficer2empname like '%" & Objcommon.StringHandler(txtatmoff2.Text) & "%'")
                End If
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value) & "") Else strQuery.Append(" and branchid=" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value) & "")
                End If
                If Not ddlruntype.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runtypeid like '%" & Objcommon.StringHandler(ddlruntype.SelectedItem.Value) & "%'") Else strQuery.Append(" and runtypeid like '%" & Objcommon.StringHandler(ddlruntype.SelectedItem.Value) & "%'")
                End If

                If Session("Branchid") <> 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runtypeid = 6") Else strQuery.Append(" and runtypeid = 6 ")
                End If
                lblsearch.Text = strQuery.ToString
                dlbc.SelectedIndex = -1
                Call BindMRRun(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '**********************************************************************************************************************
        ''Gets key value (i.e.Masterrunid )of Seletecd record from parent DataGrid and Delete Master Run Record from Database 
        '**********************************************************************************************************************
        Private Sub MrDelete(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)
            Dim mratmid As Integer

            mratmid = dlbc.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.masterrunid = mratmid
                Obj.AddedBy = Session("UserId")

                ExceptionId = Obj.Delete()
                If ExceptionId < 0 Then
                    Call TrapError("1", "Please asign atlest on atm", "1")
                Else
                    Call BindMRRun(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception

            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub

        Public Function GetControlTextValue(ByVal c As Control, ByVal t As Control) As String
            Dim objItem As ListItem
            Dim StrBuilder As StringBuilder = New StringBuilder
            StrBuilder.Append("")
            For Each objItem In CType(c, CheckBoxList).Items
                If objItem.Selected Then
                    If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Text.Trim)
                End If
            Next
            Return StrBuilder.ToString
        End Function

        '***********************************************************************************************************
        'This function called when user clicks Complete MR image.it Update T_MasterRun table of Column isComplete=0 to 1  
        '**********************************************************************************************************
        Protected Sub CompleteMR(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Dim masterrunid As String = CType(sender, ImageButton).CommandName
                Obj.masterrunid = masterrunid
                ExceptionId = Obj.CompleteMR()
                If ExceptionId < 0 Then
                    If ExceptionId < 0 Then ErrMsg = "Please asign atleast One Atm to Master run"
                Else
                    Call BindMRRun(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError("1", ErrMsg, "1")
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError("1", ErrMsg, "1")
            End Try
        End Sub
        '********************************************************************
        'ddlpages_SelectedIndexChanged() when user navigates the data
        '********************************************************************
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            BindMRRun(Nothing)
        End Sub

    End Class

End Namespace
