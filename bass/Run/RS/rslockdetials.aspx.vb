Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS

    Partial Class Run_RS_rslockdetials
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
        Private _interfaceid As Integer

        Private Property Interfaceid() As Integer
            Get
                Return _interfaceid
            End Get
            Set(ByVal value As Integer)
                _interfaceid = value
            End Set
        End Property

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Dim RetValue As Integer
            Me.Title = "Get Last Combination"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks Arya's  </font><font size=5 color=#ffffff face=impact><i>e</i></font><font size=5 color=#ffffff face=Impact>&nbsp;Routing</font>"
            lblusername.Text = " " & Session("UserName")
            imglogo.ImageUrl = "../../Images/logo.gif"
            'lblcr.Text = "(c) Copyright Brinks Arya India Pvt. Ltd."
            'athelp.HRef = "#"
            'athelp.HRef = "#"
            Try
                If Not Page.IsPostBack Then
                    'TxtEndDate.Attributes.Add("onBlur", "return GetHistoicalRunDate()")
                    'rundate.Attributes.Add("onBlur", "return GetHistoicalRunDate()")
                    Me.ibsearch.Attributes.Add("onClick", "return GetHistoicalRunDate()")

                    Call bindbranch()
                    dgatm.CurrentPageIndex = 0
                    dgatm.PagerStyle.Mode = PagerMode.NumericPages
                    dgatm.PageSize = PAGE_SIZE
                    dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                    Me.rundate.Text = objcommon.getBritishFormatDate(Now.AddDays(-1))
                    Me.revedtend.Text = objcommon.getBritishFormatDate(Now())
                    TxtEndDate.Text = objcommon.getBritishFormatDate(Now())
                    'ibsearch_Click(Nothing, Nothing)
                    Interfaceid = 1
                    Call BindLockDG(" where dayno=-1", "-1", "rundate")
                End If
                

                dgatm.CurrentPageIndex = 0

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../blankpage.aspx")
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub


        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                Interfaceid = 2
                If Not Me.rundate.Text.Trim.Equals("") Then
                    'If strQuery.Length = 0 Then strQuery.Append(" where convert(varchar,rundate,103) ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                    'If strQuery.Length = 0 Then strQuery.Append(" where month(t_dailyrunatmlockcombo.rundate) =" & Month(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & " and day(t_dailyrunatmlockcombo.rundate)= " & Day(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & " and year(t_dailyrunatmlockcombo.rundate)= " & Year(ObjCommon.GetUSFormatDate(Me.rundate.Text))) Else strQuery.Append(" and month(t_dailyrunatmlockcombo.rundate) =" & Month(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & " and day(t_dailyrunatmlockcombo.rundate)= " & Day(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & " and year(t_dailyrunatmlockcombo.rundate)= " & Year(ObjCommon.GetUSFormatDate(Me.rundate.Text)))
                    If strQuery.Length = 0 Then strQuery.Append(" where convert(datetime,t_dailyrunatmlockcombo.rundate) BETWEEN '" & ObjCommon.GetUSFormatDate(Me.rundate.Text) & " 00:00' and '" & ObjCommon.GetUSFormatDate(Me.TxtEndDate.Text) & " 23:59'") Else strQuery.Append(" and convert(datetime,t_dailyrunatmlockcombo.rundate) BETWEEN '" & ObjCommon.GetUSFormatDate(Me.rundate.Text) & " 00:00' and '" & ObjCommon.GetUSFormatDate(Me.TxtEndDate.Text) & " 23:59'")

                End If

                If Not Me.TxtAtmNo.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where lockname like '%" & ObjCommon.StringHandler(Me.TxtAtmNo.Text) & "%'") Else strQuery.Append(" and lockname  like '%" & ObjCommon.StringHandler(Me.TxtAtmNo.Text) & "%'")
                End If

                If Not Me.txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno like '%" & ObjCommon.StringHandler(Me.txtrunno.Text) & "%'") Else strQuery.Append(" and runno like '%" & ObjCommon.StringHandler(Me.txtrunno.Text) & "%'")
                    Interfaceid = 1
                End If

                If Not txtday.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno like '%" & ObjCommon.StringHandler(txtday.Text.Trim) & "%'") Else strQuery.Append(" and dayno like '% " & ObjCommon.StringHandler(txtday.Text.Trim) & "%'")
                    Interfaceid = 1
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid like '%" & ObjCommon.StringHandler(txtroute.Text.Trim) & "%'") Else strQuery.Append(" and routeid like '%" & ObjCommon.StringHandler(txtroute.Text.Trim) & "%'")
                    Interfaceid = 1
                End If
                If Not txtshift.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid like '%" & ObjCommon.StringHandler(txtshift.Text.Trim) & "%'") Else strQuery.Append(" and shiftid like '%" & ObjCommon.StringHandler(txtshift.Text.Trim) & "%'")
                    Interfaceid = 1
                End If

                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where v_branch.branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and v_branch.branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If

                lblinterface.Text = Interfaceid
                lblsearch.Text = strQuery.ToString
                ViewState("ASC") = "True"
                ' BindLockDG(lblsearch.Text, lblinterface.Text, "rundate,runno,atmnumber,transactiondatetime")
                BindLockDG(lblsearch.Text, lblinterface.Text, "transactiondatetime")

            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub


        Public Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            If ViewState("ASC") = "True" Then
                ViewState("ASC") = "False"
            Else
                ViewState("ASC") = "True"
            End If
            BindLockDG(lblsearch.Text, lblinterface.Text, Image_Name)
        End Sub

        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            If ViewState("ASC") = "True" Then
                ViewState("ASC") = "False"
            Else
                ViewState("ASC") = "True"
            End If
            BindLockDG(lblsearch.Text, lblinterface.Text, Image_Name)
        End Sub

        'Private Sub BindLockDG(ByVal WhereClause As String)
        '    'Dim sqlparam(1) As SqlParameter
        '    Dim ds As New DataSet
        '    'sqlparam(0) = New SqlParameter("@whereclause", WhereClause)
        '    Dim qr As String
        '    'qr = "select branchname, rundate, runno, atmnumber,atmoff ,lock, pin1, pin2, pin3, pin4,auditcount,closeseal,locktypecode,isbackupkey,OpenInterface, CloseInterface, posted,DepId from V_LastLockCombinationTest" + WhereClause + " order by branchname,rundate, runno,lock"
        '    '' qr = "select branchname, rundate, runno, atmnumber,atmoff ,lock, pin1, pin2, pin3, pin4,auditcount,closeseal,locktypecode,isbackupkey,OpenInterface, CloseInterface, posted,DepId from V_LastLockCombinationTest" + WhereClause + " order by branchname,rundate,atmnumber "
        '    qr = "select  branch , rundate,runno,atmnumber,atmoff, atmlockstatus ,pin1, pin2, pin3, pin4,auditcount,closeseal,OpenInterface, transactiondate ,CloseInterface,DepId,locktypecode from V_GetLockData" + WhereClause + " order by branch,rundate,atmnumber "
        '    ds.Clear()
        '    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qr)
        '    Me.dgatm.DataSource = ds

        '    Me.dgatm.DataBind()
        '    Call PagePosition.PageInfo(Me.dgatm.PageCount, Me.dgatm.CurrentPageIndex, ds.Tables(0).Rows.Count)

        'End Sub

        Private Sub BindLockDG(ByVal WhereClause As String, ByVal Interface_id As String, ByVal OrderBy As String)
            Dim sqlparam(2) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@whereclause", WhereClause)
            sqlparam(1) = New SqlParameter("@interface", Interface_id)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetAtmLockLogReport", sqlparam)
            Dim dv As DataView = ds.Tables(0).DefaultView
            Dim srt As String
            If ViewState("ASC") = "True" Then
                srt = OrderBy
            Else
                srt = OrderBy & " DESC"  '''"rundate,runno,atmnumber,transactiondatetime"
            End If

            dv.Sort = srt
            'dv.Sort = "rundate DESC"
            Me.dgatm.DataSource = dv
            Me.dgatm.DataBind()
            Call PagePosition.PageInfo(Me.dgatm.PageCount, Me.dgatm.CurrentPageIndex, ds.Tables(0).Rows.Count)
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
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function

        Protected Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim Lblocktypecode, Lbpin4, Lbpin3, Lbpin2, Lbpin1, m_LblAtmNo As Label

            Lblocktypecode = CType(e.Item.FindControl("Lbllocktypecode"), Label) ' For Lock Type
            'Lblisbackupkey = CType(e.Item.FindControl("Lblisbackupkey"), Label) ' For BackupKey Type

            Lbpin1 = CType(e.Item.FindControl("Lblpin1"), Label) ' For BackupKey Type
            Lbpin2 = CType(e.Item.FindControl("Lblpin2"), Label) ' For BackupKey Type
            Lbpin3 = CType(e.Item.FindControl("Lblpin3"), Label) ' For BackupKey Type
            Lbpin4 = CType(e.Item.FindControl("Lblpin4"), Label) ' For BackupKey Type
            m_LblAtmNo = CType(e.Item.FindControl("LblAtmNo"), Label) ' For BackupKey Type

            Select Case e.Item.ItemType

                Case ListItemType.Item
                    If Lblocktypecode.Text = "MH" Then
                        Lbpin4.Text = ""
                        m_LblAtmNo.ForeColor = Color.Brown
                    Else
                        m_LblAtmNo.ForeColor = Color.Blue
                    End If

                Case ListItemType.AlternatingItem

                    If Lblocktypecode.Text = "MH" Then
                        Lbpin4.Text = ""
                        m_LblAtmNo.ForeColor = Color.Brown
                    Else
                        m_LblAtmNo.ForeColor = Color.Blue
                    End If
            End Select


        End Sub

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindLockDG(lblsearch.Text, lblinterface.Text, Nothing)
        End Sub

    End Class
End Namespace
