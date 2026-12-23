Imports System
Imports System.Data
Imports System.Text
Imports System.Collections
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports Brinks

Partial Class frmReportConfigration
    Inherits System.Web.UI.Page
    Dim objComm As New Common

    Public DTDisplayColumn As DataTable
    Public DTSearchColumn As DataTable

    Public dsReportColumn As DataSet
    Public dsSearchColumn As DataSet
    Public dsSource As New DataSet
    Public dsSPHelpData As DataSet

    Dim strReportSource As String
    Dim strDisplayColumn As String
    Dim strSearchColumn As String
    Dim strReportType As String

    Dim ddlControlType As DropDownList
    Dim ddlDependedColumn As DropDownList
    Dim ddlSourceColumn As DropDownList
    Dim ddlDisplayMember As DropDownList
    Dim ddlValueMember As DropDownList
    Dim ddlSPParameter As DropDownList

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            ddlReport.Items.Clear()
            Dim objReport As New Report
            objReport.WhereClause = " "
            objReport.orderby = " order by reportname "
            objComm.BindDropDownList(ddlReport, objReport.GetReportList(objReport.WhereClause, objReport.orderby), "ReportName", "Reportid")
            ddlReport.Items.Insert(0, "-- Select --")
        End If
    End Sub

    Public Sub bindDependedColumn(ByVal Control As DropDownList, ByVal strSource As String)
        Dim query As String
        query = "select column_id ,name as DisplayMemColumn from sys.all_columns where object_id in (select object_id from sys.objects where name= '" & strSource & "')"
        objComm.BindDropDownList(ddlReport, objComm.getdataset(query), "DisplayMemColumn", "Reportid")
    End Sub

    Private Function CreateBlankDataTable(ByVal TableName As String) As DataTable
        Dim Table1 As DataTable
        Table1 = New DataTable(TableName)

        If TableName = "InsertReportSelection" Then

            Dim Reportid As DataColumn = New DataColumn("Reportid")
            Dim SelectionField As DataColumn = New DataColumn("SelectionField")
            Dim SelectionAlias As DataColumn = New DataColumn("SelectionAlias")
            Dim SelectionFieldOrder As DataColumn = New DataColumn("SelectionFieldOrder")

            Table1.Columns.Add(Reportid)
            Table1.Columns.Add(SelectionField)
            Table1.Columns.Add(SelectionAlias)
            Table1.Columns.Add(SelectionFieldOrder)

        ElseIf TableName = "InsertReportSearch" Then

            Dim Reportid As DataColumn = New DataColumn("Reportid")
            Dim SearchField As DataColumn = New DataColumn("SearchField")
            Dim Controle As DataColumn = New DataColumn("Controle")
            Dim isDepended As DataColumn = New DataColumn("isDepended")
            Dim DependedColumn As DataColumn = New DataColumn("DependedColumn")
            Dim SearchCaption As DataColumn = New DataColumn("SearchCaption")
            Dim DisplayMember As DataColumn = New DataColumn("DisplayMember")
            Dim ValueMember As DataColumn = New DataColumn("ValueMember")
            Dim SearchSource As DataColumn = New DataColumn("SearchSource")
            Dim SPParemeter As DataColumn = New DataColumn("SPParemeter")

            Table1.Columns.Add(Reportid)
            Table1.Columns.Add(SearchField)
            Table1.Columns.Add(Controle)
            Table1.Columns.Add(isDepended)
            Table1.Columns.Add(DependedColumn)
            Table1.Columns.Add(SearchCaption)
            Table1.Columns.Add(DisplayMember)
            Table1.Columns.Add(ValueMember)
            Table1.Columns.Add(SearchSource)
            Table1.Columns.Add(SPParemeter)

        ElseIf TableName = "InsertReportDepended" Then

            Dim ReportSearchid As DataColumn = New DataColumn("ReportSearchid")
            Dim Reportid As DataColumn = New DataColumn("Reportid")
            Dim ColumnField As DataColumn = New DataColumn("ColumnField")
            Dim DependedColumn As DataColumn = New DataColumn("DependedColumn")

            Table1.Columns.Add(ReportSearchid)
            Table1.Columns.Add(Reportid)
            Table1.Columns.Add(ColumnField)
            Table1.Columns.Add(DependedColumn)

        End If

        Return Table1

    End Function

    ' split comma seprated value of display column and bind into "gvReportSelection" grid view
    Private Function BindDisplayColumn(ByVal strDisplaycolumn As String) As DataSet

        DTDisplayColumn = New DataTable

        Dim column_id As DataColumn = New DataColumn("column_id")
        Dim name As DataColumn = New DataColumn("name")

        column_id.DataType = System.Type.GetType("System.String")
        name.DataType = System.Type.GetType("System.String")

        DTDisplayColumn.Columns.Add(column_id)
        DTDisplayColumn.Columns.Add(name)

        Dim StrCol As String = strDisplaycolumn
        If Not (StrCol.IndexOf(",") = -1) Then
            Dim ColArr() = StrCol.Split(",")
            Dim intLen As Integer
            For intLen = 0 To ColArr.Length - 1
                DTDisplayColumn.Rows.Add()
                DTDisplayColumn.Rows(intLen).Item(0) = CStr(intLen + 1)
                DTDisplayColumn.Rows(intLen).Item(1) = ColArr(intLen)
            Next
        ElseIf Len(StrCol) > 0 Then
            'CreateAliasTable(StrCol)
        End If

        Me.gvReportSelection.DataSource = DTDisplayColumn
        Me.gvReportSelection.DataBind()

        dsReportColumn = New DataSet
        dsReportColumn.Tables.Add(DTDisplayColumn)

        Return dsReportColumn

    End Function

    ' split comma seprated value of search column and bind into "gvReportSearchCriteria" grid view
    Private Function BindSearchColumn(ByVal strSearchcolumn As String) As DataSet

        DTSearchColumn = New DataTable

        Dim column_id As DataColumn = New DataColumn("column_id")
        Dim name As DataColumn = New DataColumn("name")

        column_id.DataType = System.Type.GetType("System.String")
        name.DataType = System.Type.GetType("System.String")

        DTSearchColumn.Columns.Add(column_id)
        DTSearchColumn.Columns.Add(name)

        Dim StrCol As String = strSearchcolumn
        If Not (StrCol.IndexOf(",") = -1) Then
            Dim ColArr() = StrCol.Split(",")
            Dim intLen As Integer
            For intLen = 0 To ColArr.Length - 1
                DTSearchColumn.Rows.Add()
                DTSearchColumn.Rows(intLen).Item(0) = CStr(intLen + 1)
                DTSearchColumn.Rows(intLen).Item(1) = ColArr(intLen)
            Next
        ElseIf Len(StrCol) > 0 Then
            'CreateAliasTable(StrCol)
        End If

        Me.gvReportSearchCriteria.DataSource = DTSearchColumn
        Me.gvReportSearchCriteria.DataBind()

        dsSearchColumn = New DataSet
        dsSearchColumn.Tables.Add(DTSearchColumn)

        Return dsSearchColumn
    End Function

    ' for insert report selection column in T_ReportSelectionCriteria
    Public Sub SaveReportSelection()

        Dim obj As New Report
        Dim i As Integer = 0
        Dim retval As Integer

        Dim insertReportSelectionDT As New DataTable
        insertReportSelectionDT = CreateBlankDataTable("InsertReportSelection")

        For Each gvrSelection As GridViewRow In gvReportSelection.Rows
            Dim txtAlias As TextBox
            Dim txtOrder As TextBox

            txtAlias = CType(gvrSelection.FindControl("txtAlias"), TextBox)
            txtOrder = CType(gvrSelection.FindControl("txtOrder"), TextBox)

            If (CType(gvrSelection.FindControl("chkSelection"), CheckBox)).Checked = True Then

                insertReportSelectionDT.Rows.Add()

                insertReportSelectionDT.Rows(i).Item("Reportid") = Me.ddlReport.SelectedValue
                insertReportSelectionDT.Rows(i).Item("SelectionField") = gvrSelection.Cells(1).Text

                If Trim(txtAlias.Text) <> "" Then
                    insertReportSelectionDT.Rows(i).Item("SelectionAlias") = Trim$(txtAlias.Text)
                Else
                    insertReportSelectionDT.Rows(i).Item("SelectionAlias") = gvrSelection.Cells(1).Text
                End If

                insertReportSelectionDT.Rows(i).Item("SelectionFieldOrder") = txtOrder.Text
                i = i + 1
            End If
        Next

        obj.ReportID = ddlReport.SelectedValue
        retval = obj.ReportSelection_ForInsert(insertReportSelectionDT)

        If retval = 0 Then
            Me.lblMessage.Text = "<b><i><font color=black size=2>Report Selection Inserted Successfully.</i></b>"
        Else
            Me.lblMessage.Text = "<b><i><font color=black size=2>Error in Report Selection" & retval & "</i></b>"
        End If

    End Sub

    ' for insert report selection column in T_ReportSearchCriteria
    Public Sub SaveReportSearch()

        Dim obj As New Report
        Dim j As Integer = 0
        Dim retval As Integer

        Dim insertReportSearchDT As New DataTable
        insertReportSearchDT = CreateBlankDataTable("InsertReportSearch")

        For Each gvrSearch As GridViewRow In gvReportSearchCriteria.Rows
            Dim txtCaption As TextBox
            Dim ddlControleType As DropDownList
            Dim ddlDepended As DropDownList
            Dim ddlSource As DropDownList
            Dim ddlDisplayMember As DropDownList
            Dim ddlValueMember As DropDownList
            Dim ddlSPParameter As DropDownList

            txtCaption = CType(gvrSearch.FindControl("txtCaption"), TextBox)
            ddlControleType = CType(gvrSearch.FindControl("ddlControlType"), DropDownList)
            ddlDepended = CType(gvrSearch.FindControl("ddlDependedColumn"), DropDownList)
            ddlSource = CType(gvrSearch.FindControl("ddlSource"), DropDownList)
            ddlDisplayMember = CType(gvrSearch.FindControl("ddlDisplayMem"), DropDownList)
            ddlValueMember = CType(gvrSearch.FindControl("ddlValueMem"), DropDownList)
            ddlSPParameter = CType(gvrSearch.FindControl("ddlSPParameter"), DropDownList)

            ' if search checkbox is selected
            If (CType(gvrSearch.FindControl("chkSearch"), CheckBox)).Checked = True Then

                insertReportSearchDT.Rows.Add()

                insertReportSearchDT.Rows(j).Item("Reportid") = Me.ddlReport.SelectedValue
                insertReportSearchDT.Rows(j).Item("SearchField") = gvrSearch.Cells(1).Text
                insertReportSearchDT.Rows(j).Item("Controle") = ddlControleType.SelectedItem.Text

                If ddlDepended.SelectedItem.Text = "-- Select --" Then
                    insertReportSearchDT.Rows(j).Item("isDepended") = 0
                Else
                    insertReportSearchDT.Rows(j).Item("isDepended") = 1
                End If

                insertReportSearchDT.Rows(j).Item("DependedColumn") = ddlDepended.SelectedItem.Text
                insertReportSearchDT.Rows(j).Item("SearchCaption") = txtCaption.Text
                insertReportSearchDT.Rows(j).Item("SearchSource") = ddlSource.SelectedItem.Text
                insertReportSearchDT.Rows(j).Item("DisplayMember") = ddlDisplayMember.SelectedItem.Text
                insertReportSearchDT.Rows(j).Item("ValueMember") = ddlValueMember.SelectedItem.Text
                insertReportSearchDT.Rows(j).Item("SPParemeter") = ddlSPParameter.SelectedItem.Text

                j = j + 1

            End If
        Next

        obj.ReportID = ddlReport.SelectedValue
        retval = obj.ReportSearchCriteria_ForInsert(insertReportSearchDT)

        If retval = 0 Then
            Me.lblMessage.Text = "<b><i><font color=black size=2>Report Search Criteria Inserted Successfully.</i></b>"
        ElseIf retval = -4 Then
            Me.lblMessage.Text = "<b><i><font color=black size=2>Configration Already Exists for This Report.</i></b>"
        Else
            Me.lblMessage.Text = "<b><i><font color=black size=2>Error in Report Search Criteria" & retval & "</i></b>"
        End If

    End Sub

    ' for insert report selection column in T_ReportDependentCriteria now it is not in use 
    Public Sub SaveReportDepended()

        Dim obj As New Report
        Dim retval As Integer
        Dim K As Integer = 0

        Dim insertReportDependedDT As New DataTable
        insertReportDependedDT = CreateBlankDataTable("InsertReportDepended")


        For Each gvrSearch As GridViewRow In gvReportSearchCriteria.Rows
            Dim ddlDepended As DropDownList
            ddlDepended = CType(gvrSearch.FindControl("ddlDependedColumn"), DropDownList)

            If (CType(gvrSearch.FindControl("chkSearch"), CheckBox)).Checked = True And ddlDepended.SelectedIndex > 0 Then

                insertReportDependedDT.Rows(K).Item("ReportSearchid") = ddlDepended.SelectedItem.Text
                insertReportDependedDT.Rows(K).Item("Reportid") = Me.ddlReport.SelectedValue
                insertReportDependedDT.Rows(K).Item("ColumnField") = gvrSearch.Cells(1).Text
                insertReportDependedDT.Rows(K).Item("DependedColumn") = ddlDepended.SelectedItem.Text

            End If
        Next

        obj.ReportID = ddlReport.SelectedValue
        retval = obj.ReportDependentCriteria_ForInsert(insertReportDependedDT)

        If retval = 0 Then
            Me.lblMessage.Text = "<b><i><font color=black size=2>Report Depended Criteria Inserted Successfully.</i></b>"
        Else
            Me.lblMessage.Text = "<b><i><font color=black size=2>Error in Report Depended Criteria" & retval & "</i></b>"
        End If

    End Sub


    Protected Sub btnset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnset.Click

        If UCase(strReportType) = UCase("View") Then
            Call SaveReportSelection()
            Call SaveReportSearch()
        Else
            Call SaveReportSearch()
        End If
        'Call SaveReportDepended()
    End Sub

    Protected Sub ddlReport_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlReport.SelectedIndexChanged

        Dim SourceQuery As String
        Dim objreport As New Report

        lblMessage.Text = ""
        'Get Report Listing Value
        Dim ds As New DataSet
        If ddlReport.SelectedItem.Value = "-- Select --" Then

            'ds = objreport.GetReportList(" where reportid = 0", " ")

            'to bind Report Selection Column Grid view
            gvReportSelection.DataSource = Nothing
            gvReportSelection.DataBind()

            'to bind Report Search Column Grid view
            gvReportSearchCriteria.DataSource = Nothing
            gvReportSearchCriteria.DataBind()

        Else
            ds = objreport.GetReportList(" where reportid = " & ddlReport.SelectedItem.Value, " ")

            strReportType = ds.Tables(0).Rows(0).Item("ReportType").ToString()
            strReportSource = ds.Tables(0).Rows(0).Item("ReportSource").ToString()
            strDisplayColumn = ds.Tables(0).Rows(0).Item("DisplayColumn").ToString()
            strSearchColumn = ds.Tables(0).Rows(0).Item("SearchColumn").ToString()

            ' get SP help data 
            If strReportType = "SP" Then
                dsSPHelpData = New DataSet
                dsSPHelpData = objreport.GetSPHelpData(strReportSource)
            End If

            ' for report column
            'ReportColumnQuery = "select column_id ,name from sys.all_columns where object_id in (select object_id from sys.objects where name= '" & strReportSource & "')"
            dsReportColumn = BindDisplayColumn(strDisplayColumn) 'objComm.getdataset(ReportColumnQuery)

            Session("dsReportColumnSess") = dsReportColumn

            Session("dsSearchColumnSess") = BindSearchColumn(strSearchColumn)

            ' for All View and Table List
            SourceQuery = "select name as Source,type_desc as Description ,type  from sys.objects where type in('V') and name like '%[_]report'  order by type,name"
            dsSource = objComm.getdataset(SourceQuery)
            Session("dsSourceSess") = dsSource

        End If

    End Sub

    Protected Sub gvReportSelection_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReportSelection.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim Txtorderno As TextBox
            Txtorderno = CType(e.Row.FindControl("txtOrder"), TextBox)
            Txtorderno.Attributes.Add("OnKeyPress", objComm.ONLY_NUMBER)
        End If
    End Sub


    Public Sub ddlSourceColumn_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Query As String

        'Dim ValueMemberQuery As String
        Dim ddl As DropDownList = DirectCast(sender, DropDownList)
        Dim row As GridViewRow = TryCast(ddl.NamingContainer, GridViewRow)

        ddlDisplayMember = New DropDownList
        ddlDisplayMember = CType(row.FindControl("ddlDisplayMem"), DropDownList)

        ddlValueMember = New DropDownList
        ddlValueMember = CType(row.FindControl("ddlValueMem"), DropDownList)

        If ddl.SelectedIndex = 0 Then

            ' Bind Display Member
            ddlDisplayMember.Items.Clear()
            ddlDisplayMember.Items.Insert(0, "-- Select --")

            ' Bind Value Member
            ddlValueMember.Items.Clear()
            ddlValueMember.Items.Insert(0, "-- Select --")

        Else

            Query = "select column_id ,name from sys.all_columns where object_id in (select object_id from sys.objects where name= '" & ddl.SelectedItem.Text & "')"

            ' Bind Display Member
            ddlDisplayMember.Items.Clear()
            objComm.BindDropDownList(ddlDisplayMember, objComm.getdataset(Query), "name", "column_id")
            ddlDisplayMember.Items.Insert(0, "-- Select --")

            'ValueMemberQuery = "select column_id ,name as ddlValueMem from sys.all_columns where object_id in (select object_id from sys.objects where name= '" & ddl.SelectedItem.Text & "')"
            ' Bind Value Member
            ddlValueMember.Items.Clear()
            objComm.BindDropDownList(ddlValueMember, objComm.getdataset(Query), "name", "column_id")
            ddlValueMember.Items.Insert(0, "-- Select --")
        End If

    End Sub

    Public Sub ddlControlType_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim ddl As DropDownList = DirectCast(sender, DropDownList)
        Dim row As GridViewRow = TryCast(ddl.NamingContainer, GridViewRow)

        ddlDependedColumn = New DropDownList
        ddlDependedColumn = CType(row.FindControl("ddlDependedColumn"), DropDownList)

        ddlSourceColumn = New DropDownList
        ddlSourceColumn = CType(row.FindControl("ddlSource"), DropDownList)

        ddlDisplayMember = New DropDownList
        ddlDisplayMember = CType(row.FindControl("ddlDisplayMem"), DropDownList)

        ddlValueMember = New DropDownList
        ddlValueMember = CType(row.FindControl("ddlValueMem"), DropDownList)

        If CType(row.FindControl("ddlControlType"), DropDownList).SelectedItem.Text = "DropdownList" Or CType(row.FindControl("ddlControlType"), DropDownList).SelectedItem.Text = "CheckBoxList" Then

            'Bind Depended Column
            ddlDependedColumn.Items.Clear()
            'dsReportColumn = Session("dsReportColumnSess") previous till 21st july 2011
            dsSearchColumn = Session("dsSearchColumnSess")
            objComm.BindDropDownList(ddlDependedColumn, dsSearchColumn, "name", "column_id")
            ddlDependedColumn.Items.Insert(0, "-- Select --")

            'Bind Source
            ddlSourceColumn.Items.Clear()
            dsSource = Session("dsSourceSess")
            objComm.BindDropDownList(ddlSourceColumn, dsSource, "Source", "Source")
            ddlSourceColumn.Items.Insert(0, "-- Select --")
        Else
            'Bind Depended Column
            ddlDependedColumn.Items.Clear()
            ddlDependedColumn.Items.Insert(0, "-- Select --")

            'Bind Source Column
            ddlSourceColumn.Items.Clear()
            ddlSourceColumn.Items.Insert(0, "-- Select --")

            'Bind Display Column
            ddlDisplayMember.Items.Clear()
            ddlDisplayMember.Items.Insert(0, "-- Select --")

            'Bind Value Column
            ddlValueMember.Items.Clear()
            ddlValueMember.Items.Insert(0, "-- Select --")
        End If
    End Sub

    Protected Sub gvReportSearchCriteria_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReportSearchCriteria.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            ddlControlType = New DropDownList
            ddlControlType = CType(e.Row.FindControl("ddlControlType"), DropDownList)

            ddlDependedColumn = New DropDownList
            ddlDependedColumn = CType(e.Row.FindControl("ddlDependedColumn"), DropDownList)

            ddlSourceColumn = New DropDownList
            ddlSourceColumn = CType(e.Row.FindControl("ddlSource"), DropDownList)

            ddlDisplayMember = New DropDownList
            ddlDisplayMember = CType(e.Row.FindControl("ddlDisplayMem"), DropDownList)

            ddlValueMember = New DropDownList
            ddlValueMember = CType(e.Row.FindControl("ddlValueMem"), DropDownList)

            ddlSPParameter = New DropDownList
            ddlSPParameter = CType(e.Row.FindControl("ddlSPParameter"), DropDownList)

            If ddlControlType.SelectedItem.Text = "DropdownList" Or ddlControlType.SelectedItem.Text = "CheckBoxList" Then

            Else
                ddlDependedColumn.Items.Clear()
                ddlDependedColumn.Items.Insert(0, "-- Select --")

                ddlSourceColumn.Items.Clear()
                ddlSourceColumn.Items.Insert(0, "-- Select --")

                ddlDisplayMember.Items.Clear()
                ddlDisplayMember.Items.Insert(0, "-- Select --")

                ddlValueMember.Items.Clear()
                ddlValueMember.Items.Insert(0, "-- Select --")


                If UCase(strReportType) = UCase("View") Then
                    ddlSPParameter.Enabled = False
                    ddlSPParameter.Items.Clear()
                    ddlSPParameter.Items.Insert(0, "-- Select --")
                Else
                    ddlSPParameter.Enabled = True
                    ddlSPParameter.Items.Clear()
                    objComm.BindDropDownList(ddlSPParameter, dsSPHelpData, "Parameter_name", "Type")
                    ddlSPParameter.Items.Insert(0, "-- Select --")
                End If

        End If

        'AddHandler ddlControlType.SelectedIndexChanged, AddressOf ddlControlType_SelectionChanged
        'AddHandler ddlSourceColumn.SelectedIndexChanged, AddressOf ddlSourceColumn_SelectionChanged
        End If


    End Sub
End Class
