Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS
    Public Class routelist
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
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
            Dim RetValue As Long
            Master.Page.Title = "ATM Lock List"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("routelist.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If (RetValue And 1) / 1 Then
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            txtday.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtroute.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtshift.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)

                            Call bindbranch()
                            ddlbranch.ClearSelection()

                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"
                           
                            Call BindRSList("rundate,branchname,runno")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        'Public Sub bindatm(ByVal branchid As Integer)

        '    Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
        '    objatm.WhereClause = " where statusid=2 and branchid= " & branchid
        '    ddlatm.DataSource = objatm.GetAtm(True)
        '    ddlatm.DataBind()
        '    objatm.Dispose()
        'End Sub

        Private Overloads Sub BindRSList(ByVal ComandName As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.RouteLockstatus

            objrslist.WhereClause = lblsearch.Text & " and iscompleted=1 and islockclose in (0,2,1) "
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objrslist.OrderBy = "Order by " & SortOrder & " desc "
                Image = "/images/down.gif"
            Else
                objrslist.OrderBy = "Order by " & SortOrder
                Image = "/images/up.gif"
            End If
            Dim GetVeh As ArrayList = objrslist.GetDailyRun()
            dgatm.DataSource = GetVeh
            dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)

        End Sub

       
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
           
            Dim ibsort As ImageButton
            Dim ibedit As ImageButton
            Dim lblcloseseal, lblauditcount, lbldailyrunatmid, open, close, lbllock, lbllockid As String
            Dim dailyrunid, atmoff1, lblresp1, lblatmid, lblrundate, lblatmnumber, lblflmcallid As String
            Dim lblclosest As Label
            'Dim st As String
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    'hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    'hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    Session("id") = dailyrunid
                    atmoff1 = CType(e.Item.FindControl("lblatmoff1"), Label).Text
                    lblresp1 = CType(e.Item.FindControl("lblresp1"), Label).Text
                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label).Text
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                    lblatmnumber = CType(e.Item.FindControl("lblatmnumber"), Label).Text
                    lblcloseseal = CType(e.Item.FindControl("lblcloseseal"), Label).Text
                    lblauditcount = CType(e.Item.FindControl("lblauditcount"), Label).Text
                    lbldailyrunatmid = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                    open = CType(e.Item.FindControl("lblopeninterface"), Label).Text
                    close = CType(e.Item.FindControl("lblcloseinterface"), Label).Text
                    lbllock = CType(e.Item.FindControl("lbllock"), Label).Text
                    lblflmcallid = CType(e.Item.FindControl("lblflmcallid"), Label).Text
                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label).Text
                    lblclosest = CType(e.Item.FindControl("lblclosest"), Label)

                    If lblclosest.Text = "0" Then
                        lblclosest.Text = "Open"
                    Else
                        lblclosest.Text = "Close"
                    End If
                   
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    If lbllockid = 2 Then
                        If Session("isMHLockAccessForClose") = 0 Then
                            ibedit.Visible = False
                        Else
                            ibedit.Visible = True
                            ibedit.Attributes.Add("onclick", "return popUpWinLock('CheckStatus.aspx?did=" + dailyrunid + "&lock=" + lbllock + "&opid=" + open + "&clid=" + close + "&resp=" + lblresp1 + "&atmoff=" + atmoff1 + "&rundate=" & lblrundate & "&atmid=" + lblatmid + "&atmno=" + lblatmnumber + "&closeseal=" + lblcloseseal + "&audit=" + lblauditcount + "&flmcallid=" + lblflmcallid + "');")
                        End If

                    ElseIf lbllockid = 3 Then
                        If Session("isSNGLockAccessForClose") = 0 Then
                            ibedit.Visible = False
                        Else
                            ibedit.Visible = True
                            ibedit.Attributes.Add("onclick", "return popUpWinLock('SGCheckStatus.aspx?did=" + dailyrunid + "&lock=" + lbllock + "&opid=" + open + "&clid=" + close + "&resp=" + lblresp1 + "&atmoff=" + atmoff1 + "&rundate=" & lblrundate & "&atmid=" + lblatmid + "&atmno=" + lblatmnumber + "&closeseal=" + lblcloseseal + "&audit=" + lblauditcount + "&flmcallid=" + lblflmcallid + "');")
                        End If

                    End If

                    



                Case (ListItemType.AlternatingItem)
                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    Session("id") = dailyrunid
                    atmoff1 = CType(e.Item.FindControl("lblatmoff1"), Label).Text
                    lblresp1 = CType(e.Item.FindControl("lblresp1"), Label).Text
                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label).Text
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                    lblatmnumber = CType(e.Item.FindControl("lblatmnumber"), Label).Text
                    lblcloseseal = CType(e.Item.FindControl("lblcloseseal"), Label).Text
                    lblauditcount = CType(e.Item.FindControl("lblauditcount"), Label).Text
                    lbldailyrunatmid = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                    open = CType(e.Item.FindControl("lblopeninterface"), Label).Text
                    close = CType(e.Item.FindControl("lblcloseinterface"), Label).Text
                    lbllock = CType(e.Item.FindControl("lbllock"), Label).Text
                    lblflmcallid = CType(e.Item.FindControl("lblflmcallid"), Label).Text
                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label).Text
                    lblclosest = CType(e.Item.FindControl("lblclosest"), Label)

                    If lblclosest.Text = "0" Then
                        lblclosest.Text = "Open"
                    Else
                        lblclosest.Text = "Close"
                    End If

                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    If lbllockid = 2 Then
                        If Session("isMHLockAccessForClose") = 0 Then
                            ibedit.Visible = False
                        Else
                            ibedit.Visible = True
                            ibedit.Attributes.Add("onclick", "return popUpWinLock('CheckStatus.aspx?did=" + dailyrunid + "&lock=" + lbllock + "&opid=" + open + "&clid=" + close + "&resp=" + lblresp1 + "&atmoff=" + atmoff1 + "&rundate=" & lblrundate & "&atmid=" + lblatmid + "&atmno=" + lblatmnumber + "&closeseal=" + lblcloseseal + "&audit=" + lblauditcount + "&flmcallid=" + lblflmcallid + "');")
                        End If

                    ElseIf lbllockid = 3 Then
                        If Session("isSNGLockAccessForClose") = 0 Then
                            ibedit.Visible = False
                        Else
                            ibedit.Visible = True
                            ibedit.Attributes.Add("onclick", "return popUpWinLock('SGCheckStatus.aspx?did=" + dailyrunid + "&lock=" + lbllock + "&opid=" + open + "&clid=" + close + "&resp=" + lblresp1 + "&atmoff=" + atmoff1 + "&rundate=" & lblrundate & "&atmid=" + lblatmid + "&atmno=" + lblatmnumber + "&closeseal=" + lblcloseseal + "&audit=" + lblauditcount + "&flmcallid=" + lblflmcallid + "');")
                        End If

                    End If

            End Select

        End Sub 'dgatm_ItemDataBound
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Not Me.rundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                End If

                If Not Me.txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno ='" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'") Else strQuery.Append(" and runno = '" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'")
                End If

                If Not txtday.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno = " & ObjCommon.StringHandler(txtday.Text.Trim)) Else strQuery.Append(" and dayno = " & ObjCommon.StringHandler(txtday.Text.Trim))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & ObjCommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & ObjCommon.StringHandler(txtroute.Text.Trim))
                End If
                If Not txtshift.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid = " & ObjCommon.StringHandler(txtshift.Text.Trim)) Else strQuery.Append(" and shiftid =" & ObjCommon.StringHandler(txtshift.Text.Trim))
                End If

                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If
                If Not txtatm.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where atmnumber like '%" & ObjCommon.StringHandler(txtatm.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(txtatm.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindRSList("rundate,branchname,runno")
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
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
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            ' GlobelFunction.SetGridColour(e)
        End Sub

        'Private Sub dgatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand
        '    'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
        '    Dim ExceptionId As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        '    Dim oC As New BrinksArya.BusinessLogicLayer.Common


        '    If e.CommandName = "Complete" Then

        '        Try
        '            Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
        '            obj.dailyrunid = drid
        '            ExceptionId = Nothing
        '            ExceptionId = obj.GetRSCountCenCon
        '            If ExceptionId > 0 Then
        '                Dim jscript As String
        '                jscript = "<script language=JavaScript>alert(' " & ExceptionId & " Cencon Lock Opened, /n You have to Enter Close Seal and Audit Count in respective entry')<" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '                Exit Sub
        '            End If
        '            If ExceptionId = -2 Then
        '                ' oC.UpdateLockNotCloseXml()
        '                Dim jscript As String
        '                jscript = "<script language=JavaScript>alert('All Atm of Lock in this route is not close.')<" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '            End If
        '            'Me.BindRSList("runno")
        '            oC.Dispose()
        '        Catch ex As Exception
        '            TrapError(ex)
        '        End Try
        '    End If
        'End Sub
        Function CloseLockSNG(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim i As New Collection
            obj.WhereClause = "where (upperlockid=3 or lowerlockid=3) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 17
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockWithTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 17
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where (upperlockid=2 or lowerlockid=2) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                objcen.dsItmClose(itm)
            End If
        End Function

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindRSList(Nothing)
        End Sub

        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function

        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function

        'Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        '    Call bindatm(ddlbranch.SelectedItem.Value)
        'End Sub
    End Class
End Namespace
