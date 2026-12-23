Imports System
Imports System.Data
Imports System.Text
Imports System.Collections
Imports System.Data.SqlClient
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports Brinks

Partial Class frmDynamicSearchCriteria
    Inherits System.Web.UI.Page
    Dim objComm As New Common

    Public DTdtpCondition As DataTable
    Public DSdtpCondition As DataSet

    Public AlternateBGColor As String = "bgcolor='#eeeeee'"
    Public ReportSelectColumn As String
    Public ReportSource As String
    Public ReportQuery As String
    Private Const SPLIT_CHAR_TILT As String = "~"
    Private Const COMMA As Char = ","

    Dim btnSearch As Button
    Dim lblCol As Label
    Dim lblDTP1DateFormate As Label
    Dim lblDTP2DateFormate As Label
    Dim txtBox As TextBox
    Dim txtDTP1 As TextBox
    Dim txtDTP2 As TextBox
    Dim ddl As DropDownList
    Dim cbl As CheckBoxList
    Dim rfv As RequiredFieldValidator
    Dim rev As RegularExpressionValidator
    Dim revDTP1 As RegularExpressionValidator
    Dim revDTP2 As RegularExpressionValidator


    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Focus", objComm.setFocus("ddlReportList"))
        If Session("reportid") IsNot Nothing Then
            If Session("reportid") > 0 Then
                'Call ReCreateControl()
                Call CreateAliasTable()
            End If
        End If
    End Sub

    'FindOccurence function not in use
    Private Function FindOccurence(ByVal substr As String) As Integer
        Dim reqstr As String = Request.Form.ToString()
        Return ((reqstr.Length - reqstr.Replace(substr, "").Length) / substr.Length)
    End Function

    'ReCreateControl function not in use
    Private Sub ReCreateControl()
        Dim cnt As Integer = FindOccurence("ddlsearch")
        If cnt > 0 Then
            Call CreateAliasTable()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            'btnExp2Excel.Enabled = False
            ddlReportList.Items.Clear()
            Dim objReport As New Report
            objReport.WhereClause = " "
            objReport.orderby = " order by reportname "
            objComm.BindDropDownList(ddlReportList, objReport.GetReportList(objReport.WhereClause, objReport.orderby), "ReportName", "Reportid")
            ddlReportList.Items.Insert(0, "-- Select --")
        End If

    End Sub

    Private Function BindDTPCondition() As DataSet

        DTdtpCondition = New DataTable

        Dim conditionid As DataColumn = New DataColumn("conditionid")
        Dim condition As DataColumn = New DataColumn("condition")

        conditionid.DataType = System.Type.GetType("System.String")
        condition.DataType = System.Type.GetType("System.String")

        DTdtpCondition.Columns.Add(conditionid)
        DTdtpCondition.Columns.Add(condition)

        DTdtpCondition.Rows.Add()
        DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 1
        DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = "="

        'DTdtpCondition.Rows.Add()
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 2
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = "Between"

        'DTdtpCondition.Rows.Add()
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 3
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = "<"

        'DTdtpCondition.Rows.Add()
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 4
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = "<="

        'DTdtpCondition.Rows.Add()
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 5
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = ">"

        'DTdtpCondition.Rows.Add()
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(0) = 6
        'DTdtpCondition.Rows(DTdtpCondition.Rows.Count - 1).Item(1) = ">="

        DSdtpCondition = New DataSet
        DSdtpCondition.Tables.Add(DTdtpCondition)

        Return DSdtpCondition

    End Function

    Private Sub CreateAliasTable()

        Dim objReport As New Report
        Dim dsSearchCriteria As New DataSet
        Dim branchids As String
        If Session("reportid") IsNot Nothing Then
            If Session("reportid") = 0 Then
                phControl.Controls.Clear()
            ElseIf Session("reportid") > 0 Then
                dsSearchCriteria = objReport.GetReportSearchCriteriaData(" where Reportid = " & Session("reportid"), " order by ReportSearchid ")
            End If
            If dsSearchCriteria.Tables.Count > 0 Then
                phControl.Controls.Add(New LiteralControl("<table cellspacing=1 cellpadding=1 border=0 width='100%'>"))
                For x As Integer = 0 To dsSearchCriteria.Tables(0).Rows.Count - 1
                    Dim query As String
                    lblCol = New Label
                    txtBox = New TextBox
                    ddl = New DropDownList

                    ' create where clause of BRANCHIDS
                    branchids = " "
                    If UCase(dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource")) = UCase("V_Branch_Report") Then
                        branchids = "where branchid in(" & Session("branchids") & ")"
                    ElseIf UCase(dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource")) = UCase("V_Customer_report") Then
                        branchids = "where customerid in (select customerid  from V_Branch where branchid in(" & Session("branchids") & "))"
                    End If

                    ' for Search Caption

                    lblCol.ID = "lblsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    lblCol.Text = dsSearchCriteria.Tables(0).Rows(x).Item("SearchCaption") & ": "
                    phControl.Controls.Add(New LiteralControl("<tr>"))
                    phControl.Controls.Add(New LiteralControl("<td valign='top' align ='Left' width='189' > <span class='normalTextSmallerBold'> "))
                    phControl.Controls.Add(lblCol)
                    phControl.Controls.Add(New LiteralControl("</span> </td> "))


                    If dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "Textbox" Then

                        ' for Textbox column
                        txtBox.ID = "txtsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        If (x Mod 2) = 0 Then
                            phControl.Controls.Add(New LiteralControl("<td>"))
                        Else
                            phControl.Controls.Add(New LiteralControl("<td " & AlternateBGColor & " >"))
                        End If
                        phControl.Controls.Add(txtBox)
                        phControl.Controls.Add(New LiteralControl("</td>"))
                        phControl.Controls.Add(New LiteralControl("</tr>"))

                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DropdownList" Then

                        ' for Dropdownlist column
                        ddl.AutoPostBack = True
                        ddl.ID = "ddlsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ddl.Width = 200
                        If (x Mod 2) = 0 Then
                            phControl.Controls.Add(New LiteralControl("<td >"))
                        Else
                            phControl.Controls.Add(New LiteralControl("<td " & AlternateBGColor & " >"))
                        End If
                        phControl.Controls.Add(ddl)
                        phControl.Controls.Add(New LiteralControl("</td>"))
                        phControl.Controls.Add(New LiteralControl("</tr>"))

                        ' to bind dropdownlist
                        query = " select " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & "," & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember")
                        query = query & " From " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & " " & branchids & " order by " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember")

                        ddl.Items.Clear()
                        objComm.BindDropDownList(ddl, objComm.getdataset(query), dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember"), dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember"))
                        ddl.Items.Insert(0, "-- Select --")
                        AddHandler ddl.SelectedIndexChanged, AddressOf ddl_SelectionChanged

                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DateTimePicker" Then

                        ' for Datetime column

                        txtDTP1 = New TextBox
                        lblDTP1DateFormate = New Label

                        txtDTP2 = New TextBox
                        lblDTP2DateFormate = New Label

                        txtDTP1.ID = "txtDTP1search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        lblDTP1DateFormate.ID = "lblDTP1searchDTPFormate~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        lblDTP1DateFormate.Text = "DD/MM/YYYY"
                        lblDTP1DateFormate.Font.Size = FontSize.Small

                        txtDTP2.ID = "txtDTP2search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        lblDTP2DateFormate.ID = "lblDTP2searchDTPFormate~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        lblDTP2DateFormate.Text = "DD/MM/YYYY"
                        lblDTP2DateFormate.Font.Size = FontSize.Small

                        revDTP1 = New RegularExpressionValidator
                        revDTP1.ID = "revDTP1search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        revDTP1.ControlToValidate = txtDTP1.ID
                        revDTP1.ErrorMessage = "Please enter proper date Ex. 01/02/2005"
                        revDTP1.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"


                        revDTP2 = New RegularExpressionValidator
                        revDTP2.ID = "revDTP2search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        revDTP2.ControlToValidate = txtDTP2.ID
                        revDTP2.ErrorMessage = "Please enter proper date Ex. 01/02/2005"
                        revDTP2.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"

                        ddl.AutoPostBack = True
                        ddl.ID = "ddlDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ddl.Width = 120
                        If (x Mod 2) = 0 Then
                            phControl.Controls.Add(New LiteralControl("<td >"))
                        Else
                            phControl.Controls.Add(New LiteralControl("<td " & AlternateBGColor & " >"))
                        End If
                        phControl.Controls.Add(ddl)
                        phControl.Controls.Add(New LiteralControl("&nbsp;"))
                        phControl.Controls.Add(txtDTP1)
                        phControl.Controls.Add(lblDTP1DateFormate)
                        phControl.Controls.Add(revDTP1)
                        'Temporary commented for between clause
                        'phControl.Controls.Add(New LiteralControl("&nbsp;"))
                        'phControl.Controls.Add(txtDTP2)
                        'phControl.Controls.Add(revDTP2)
                        'phControl.Controls.Add(lblDTP2DateFormate )
                        phControl.Controls.Add(New LiteralControl("</td>"))
                        phControl.Controls.Add(New LiteralControl("</tr>"))

                        ddl.Items.Clear()
                        objComm.BindDropDownList(ddl, BindDTPCondition(), "condition", "conditionid")
                        'ddl.Items.Insert(0, "-- Select --")
                        AddHandler ddl.SelectedIndexChanged, AddressOf ddlDTP_SelectionChanged

                        'PreviousPage code for datetimepicker control ********** S T A R T ********** 
                        'txtBox.ID = "txtDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ''rfv = New RequiredFieldValidator
                        ''rfv.ID = "rfvsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ''rfv.ControlToValidate = txtBox.ID
                        ''rfv.ErrorMessage = "Data Required"

                        'rev = New RegularExpressionValidator
                        'rev.ID = "revsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        'rev.ControlToValidate = txtBox.ID
                        'rev.ErrorMessage = "Please enter proper date Ex. 01/02/2005"
                        'rev.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"

                        'If (x Mod 2) = 0 Then
                        '    phControl.Controls.Add(New LiteralControl("<td>"))
                        'Else
                        '    phControl.Controls.Add(New LiteralControl("<td " & AlternateBGColor & " >"))
                        'End If
                        'phControl.Controls.Add(txtBox)
                        ''phControl.Controls.Add(rfv)
                        'phControl.Controls.Add(rev)
                        'phControl.Controls.Add(New LiteralControl("</td>"))
                        'phControl.Controls.Add(New LiteralControl("</tr>"))
                        'PreviousPage code for datetimepicker control ********** E N D ********** 

                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "CheckBoxList" Then
                        ' for CheckBoxList Column
                        cbl = New CheckBoxList
                        cbl.ID = "cblsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        cbl.Font.Size = FontSize.Small
                        cbl.RepeatDirection = RepeatDirection.Horizontal
                        cbl.RepeatColumns = 3
                        If (x Mod 2) = 0 Then
                            phControl.Controls.Add(New LiteralControl("<td>"))
                        Else
                            phControl.Controls.Add(New LiteralControl("<td " & AlternateBGColor & " >"))
                        End If
                        phControl.Controls.Add(New LiteralControl("<div runat='server' id='DivCheckBoxList" & x & "' style='overflow: auto; position: static; height: 140px; border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;width: 530px; border-bottom: black 1px solid; background-color: transparent;'>"))
                        phControl.Controls.Add(cbl)
                        phControl.Controls.Add(New LiteralControl("</div>"))
                        phControl.Controls.Add(New LiteralControl("</td>"))
                        phControl.Controls.Add(New LiteralControl("</tr>"))

                        ' to bind CheckBoxList
                        query = " select " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & "," & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember")
                        query = query & " From " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & " " & branchids & " order by " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember")

                        objComm.BindCheckBoxList(cbl, objComm.getdataset(query), dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember"), dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember"))
                    End If
                Next
                phControl.Controls.Add(New LiteralControl("</table>"))
            End If
        End If

    End Sub

    Protected Sub ddlReportList_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlReportList.SelectedIndexChanged

        'disable export to excel button
        'btnExp2Excel.Enabled = False

        Dim objreport As New Report

        Dim ds As New DataSet
        If ddlReportList.SelectedItem.Text = "-- Select --" Then
            ds = objreport.GetReportList(" where reportid = 0 ", " ")
            Session("reportid") = 0
        Else
            ds = objreport.GetReportList(" where reportid = " & ddlReportList.SelectedItem.Value, " ")
            Session("report") = ddlReportList.SelectedItem.Text
            Session("reportid") = ddlReportList.SelectedValue
            Session("ReportType") = ds.Tables(0).Rows(0).Item("ReportType").ToString()
            Session("ReportSource") = ds.Tables(0).Rows(0).Item("ReportSource").ToString()
            Session("DisplayColumn") = ds.Tables(0).Rows(0).Item("DisplayColumn").ToString()
            Session("SearchColumn") = ds.Tables(0).Rows(0).Item("SearchColumn").ToString()
        End If

        phControl.Controls.Clear()

        dgReport.DataSource = Nothing
        dgReport.DataBind()

        If Session("reportid") IsNot Nothing Then
            If Session("reportid") > 0 Then
                Call CreateAliasTable()
            End If
        End If
    End Sub

#Region "Dynamic Created Event"

    Public Sub ddl_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'lbltitle.Text = "DropDownList changed"
        'Call CreateAliasTable()
    End Sub

    Public Sub ddlDTP_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim ddlDTPevt As DropDownList = DirectCast(sender, DropDownList)


        Dim txtDTP1ID As String
        txtDTP1ID = Replace(ddlDTPevt.ID, "ddlDTP", "txtDTP1")
        Dim txtDTP1evt As TextBox = CType(phControl.FindControl(txtDTP1ID), TextBox)


        Dim txtDTP2ID As String
        txtDTP2ID = Replace(ddlDTPevt.ID, "ddlDTP", "txtDTP2")
        Dim txtDTP2evt As TextBox = CType(phControl.FindControl(txtDTP2ID), TextBox)

        If ddlDTPevt.SelectedItem.Text = "=" Then
            txtDTP1evt.Visible = True
            'txtDTP2evt.Visible = False
        ElseIf ddlDTPevt.SelectedItem.Text = "Between" Then
            txtDTP1evt.Visible = True
            txtDTP2evt.Visible = True
        ElseIf ddlDTPevt.SelectedItem.Text = "<" Then
            txtDTP1evt.Visible = True
            txtDTP2evt.Visible = False
        ElseIf ddlDTPevt.SelectedItem.Text = "<=" Then
            txtDTP1evt.Visible = True
            txtDTP2evt.Visible = False
        ElseIf ddlDTPevt.SelectedItem.Text = ">" Then
            txtDTP1evt.Visible = True
            txtDTP2evt.Visible = False
        ElseIf ddlDTPevt.SelectedItem.Text = ">=" Then
            txtDTP1evt.Visible = True
            txtDTP2evt.Visible = False
        End If

    End Sub
#End Region

    Protected Sub btnS_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnS.Click

        If ddlReportList.SelectedItem.Text <> "-- Select --" Then
            dgReport.Visible = True
            If Session("ReportType") = "View" Then
                Call WhereClauseForView()
            Else
                Call WhereClauseForSP()
            End If
            'btnExp2Excel.Enabled = True
        End If
    End Sub

    Public Sub WhereClauseForSP()
        Dim dgSpResult As New DataGrid
        Dim strWhereClause As New StringBuilder
        Dim objReport As New Report
        Dim dsSearchCriteria As New DataSet
        Dim dsReportSPParaData As New DataSet
        If Session("reportid") IsNot Nothing Then
            If Session("reportid") > 0 Then
                dsSearchCriteria = objReport.GetReportSearchCriteriaData(" where Reportid = " & Session("reportid"), " order by ReportSearchid ")
            End If
        End If

        'If Session("ReportType") = "SP" Then
        dsReportSPParaData = objReport.GetSPHelpData(Session("ReportSource"))
        'End If

        strWhereClause.Length = 0

        For y As Integer = 0 To dsReportSPParaData.Tables(0).Rows.Count - 1

            strWhereClause.Length = 0

            If dsSearchCriteria.Tables.Count > 0 Then

                For x As Integer = 0 To dsSearchCriteria.Tables(0).Rows.Count - 1

                    ReportSource = dsSearchCriteria.Tables(0).Rows(x).Item("ReportSource")

                    'for TextBox Controle
                    If dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "Textbox" Then

                        Dim txtid As String
                        Dim txt As TextBox
                        txt = New TextBox
                        txtid = "txtsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        txt = CType(phControl.FindControl(txtid), TextBox)

                        ' creating where clause
                        If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " like '%" & txt.Text & "%'") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " like '%" & txt.Text & "%'")

                        'added value into parameter of sp 
                        If dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name") = dsSearchCriteria.Tables(0).Rows(x).Item("SPParameter") Then
                            If UCase(dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name")) = UCase("@whereclause") Then
                                dsReportSPParaData.Tables(0).Rows(y).Item("data") = strWhereClause.ToString
                            Else
                                dsReportSPParaData.Tables(0).Rows(y).Item("data") = txt.Text
                            End If

                        End If

                        'for DropDownList Controle
                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DropdownList" Then

                        Dim ddlid As String
                        Dim ddl As DropDownList
                        ddl = New DropDownList
                        ddlid = "ddlsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ddl = CType(phControl.FindControl(ddlid), DropDownList)

                        ' creating where clause
                        If ddl.SelectedItem.Text = "-- Select --" Then
                            strWhereClause.Append("")
                        Else
                            If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & " = '" & ddl.SelectedItem.Text & "'") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & " = '" & ddl.SelectedItem.Text & "'")

                            'added value into parameter of sp 
                            If dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name") = dsSearchCriteria.Tables(0).Rows(x).Item("SPParameter") Then
                                If UCase(dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name")) = UCase("@whereclause") Then
                                    dsReportSPParaData.Tables(0).Rows(y).Item("data") = strWhereClause.ToString
                                Else
                                    dsReportSPParaData.Tables(0).Rows(y).Item("data") = ddl.SelectedItem.Text
                                End If
                            End If

                        End If

                        'for DateTimePicker Controle
                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DateTimePicker" Then

                        Dim ddlDTPid As String
                        Dim ddlDTP As DropDownList
                        ddlDTP = New DropDownList
                        ddlDTPid = "ddlDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        ddlDTP = CType(phControl.FindControl(ddlDTPid), DropDownList)


                        Dim txtDTP1ID As String
                        Dim txtDTP1 As TextBox
                        txtDTP1 = New TextBox
                        txtDTP1ID = "txtDTP1search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        txtDTP1 = CType(phControl.FindControl(txtDTP1ID), TextBox)

                        Dim txtDTP2ID As String
                        Dim txtDTP2 As TextBox
                        txtDTP2 = New TextBox
                        txtDTP2ID = "txtDTP2search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        txtDTP2 = CType(phControl.FindControl(txtDTP2ID), TextBox)

                        If dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name") = dsSearchCriteria.Tables(0).Rows(x).Item("SPParameter") Then

                            If ddlDTP.SelectedItem.Text = "Between" Then

                                If txtDTP1.Text IsNot Nothing And txtDTP2.Text IsNot Nothing Then
                                    If txtDTP1.Text <> "" And txtDTP2.Text <> "" Then
                                        If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103) and CONVERT(date,'" & txtDTP2.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103) and CONVERT(date,'" & txtDTP2.Text & "',103)")
                                    End If
                                End If

                            ElseIf ddlDTP.SelectedItem.Text = "-- Select --" Then
                                strWhereClause.Append("")
                            Else
                                If txtDTP1.Text IsNot Nothing Then
                                    If txtDTP1.Text <> "" Then

                                        If UCase(dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name")) = UCase("@whereclause") Then
                                            If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") & "." & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " ,103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103)")
                                            dsReportSPParaData.Tables(0).Rows(y).Item("data") = strWhereClause.ToString
                                        Else
                                            dsReportSPParaData.Tables(0).Rows(y).Item("data") = objComm.GetUSFormatDate(txtDTP1.Text)
                                        End If

                                    End If
                                End If

                            End If

                        End If

                        ' code for only =,<,<=,>,>=
                        'If dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name") = dsSearchCriteria.Tables(0).Rows(x).Item("SPParameter") Then
                        '    dsReportSPParaData.Tables(0).Rows(y).Item("data") = objComm.GetUSFormatDate(txtDTP1.Text)
                        'End If


                        'Previous code of Date time Picker ******** S T A R T ******** 
                        'Dim dtpid As String
                        'Dim dtp As TextBox
                        'dtp = New TextBox
                        'dtpid = "txtDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        'dtp = CType(phControl.FindControl(dtpid), TextBox)

                        'If dtp.Text IsNot Nothing Then

                        '    If dtp.Text <> "" Then
                        '        If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) = CONVERT(date,'" & dtp.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " ,103) = CONVERT(date,'" & dtp.Text & "',103)")
                        '    End If
                        'End If
                        'Previous code of Date time Picker ******** E N D ******** 

                        'for CheckBoxList Controle
                    ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "CheckBoxList" Then

                        Dim cblid As String
                        Dim cbl As CheckBoxList
                        cbl = New CheckBoxList
                        cblid = "cblsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                        cbl = CType(phControl.FindControl(cblid), CheckBoxList)

                        Dim objItem As ListItem
                        Dim StrBuilder As StringBuilder = New StringBuilder
                        StrBuilder.Append("")

                        If dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name") = dsSearchCriteria.Tables(0).Rows(x).Item("SPParameter") Then

                            For Each objItem In CType(cbl, CheckBoxList).Items
                                If objItem.Selected Then
                                    'If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + "'" & objItem.Text.Trim & "'") Else StrBuilder.Append("'" & objItem.Text.Trim & "'")
                                    If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + "" & objItem.Value.Trim & "") Else StrBuilder.Append("" & objItem.Value.Trim & "")
                                End If
                            Next

                            If StrBuilder.Length > 0 Then
                                If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember") & " in(" & StrBuilder.ToString() & ")") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember") & " in(" & StrBuilder.ToString() & ")")
                            Else
                                If dsSearchCriteria.Tables(0).Rows(x).Item("SearchSource") = "V_Branch_Report" Then
                                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember") & " in(" & Session("branchids") & ")") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("ValueMember") & " in(" & Session("branchids") & ")")
                                End If
                            End If


                            If UCase(dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name")) = UCase("@whereclause") Then
                                dsReportSPParaData.Tables(0).Rows(y).Item("data") = strWhereClause.ToString
                            Else
                                dsReportSPParaData.Tables(0).Rows(y).Item("data") = StrBuilder.ToString()
                            End If

                        End If

                    End If
                Next

            End If

            'hardcode append brnchids into the query
            'If UCase(dsReportSPParaData.Tables(0).Rows(y).Item("Parameter_name")) = UCase("@branchid") Then
            '    dsReportSPParaData.Tables(0).Rows(y).Item("data") = Session("branchids")
            'End If
        Next


        'dgSpResult = New DataGrid
        dgReport.DataSource = objReport.DynamicSQL(dsReportSPParaData, Session("ReportSource"))
        dgReport.DataBind()
        'phReportGrid.Controls.Add(dgSpResult)

    End Sub

    Public Sub WhereClauseForView()
        Dim strWhereClause As New StringBuilder
        Dim objReport As New Report
        Dim dsSearchCriteria As New DataSet
        Dim dgViewResult As New DataGrid
        If Session("reportid") IsNot Nothing Then
            If Session("reportid") > 0 Then
                dsSearchCriteria = objReport.GetReportSearchCriteriaData(" where Reportid = " & Session("reportid"), " order by ReportSearchid ")
            End If
        End If

        If dsSearchCriteria.Tables.Count > 0 Then

            For x As Integer = 0 To dsSearchCriteria.Tables(0).Rows.Count - 1

                ReportSource = dsSearchCriteria.Tables(0).Rows(x).Item("ReportSource")

                If dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "Textbox" Then

                    Dim txtid As String
                    Dim txt As TextBox
                    txt = New TextBox
                    txtid = "txtsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    txt = CType(phControl.FindControl(txtid), TextBox)

                    ' creating where clause for view 
                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " like '%" & txt.Text & "%'") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " like '%" & txt.Text & "%'")

                ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DropdownList" Then

                    Dim ddlid As String
                    Dim ddl As DropDownList
                    ddl = New DropDownList
                    ddlid = "ddlsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    ddl = CType(phControl.FindControl(ddlid), DropDownList)

                    ' creating where clause for view 
                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & " = '" & ddl.SelectedItem.Text & "'") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("DisplayMember") & " = '" & ddl.SelectedItem.Text & "'")

                ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "DateTimePicker" Then

                    Dim ddlDTPid As String
                    Dim ddlDTP As DropDownList
                    ddlDTP = New DropDownList
                    ddlDTPid = "ddlDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    ddlDTP = CType(phControl.FindControl(ddlDTPid), DropDownList)


                    Dim txtDTP1ID As String
                    Dim txtDTP1 As TextBox
                    txtDTP1 = New TextBox
                    txtDTP1ID = "txtDTP1search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    txtDTP1 = CType(phControl.FindControl(txtDTP1ID), TextBox)

                    Dim txtDTP2ID As String
                    Dim txtDTP2 As TextBox
                    txtDTP2 = New TextBox
                    txtDTP2ID = "txtDTP2search~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    txtDTP2 = CType(phControl.FindControl(txtDTP2ID), TextBox)

                    If UCase(Session("ReportType")) = UCase("View") Then

                        If ddlDTP.SelectedItem.Text = "Between" Then

                            If txtDTP1.Text IsNot Nothing And txtDTP2.Text IsNot Nothing Then
                                If txtDTP1.Text <> "" And txtDTP2.Text <> "" Then
                                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103) and CONVERT(date,'" & txtDTP2.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103) and CONVERT(date,'" & txtDTP2.Text & "',103)")
                                End If
                            End If

                        ElseIf ddlDTP.SelectedItem.Text = "-- Select --" Then
                            strWhereClause.Append(" ")
                        Else
                            If txtDTP1.Text IsNot Nothing Then
                                If txtDTP1.Text <> "" Then
                                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " ,103) " & ddlDTP.SelectedItem.Text & " CONVERT(date,'" & txtDTP1.Text & "',103)")
                                End If
                            End If
                        End If

                    Else

                    End If

                    'Previous code of Date time Picker ******** S T A R T ******** 
                    'Dim dtpid As String
                    'Dim dtp As TextBox
                    'dtp = New TextBox
                    'dtpid = "txtDTPsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    'dtp = CType(phControl.FindControl(dtpid), TextBox)

                    'If dtp.Text IsNot Nothing Then

                    '    If dtp.Text <> "" Then
                    '        If strWhereClause.Length = 0 Then strWhereClause.Append(" where convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & ",103) = CONVERT(date,'" & dtp.Text & "',103)") Else strWhereClause.Append(" and convert(date," & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " ,103) = CONVERT(date,'" & dtp.Text & "',103)")
                    '    End If
                    'End If
                    'Previous code of Date time Picker ******** E N D ******** 

                ElseIf dsSearchCriteria.Tables(0).Rows(x).Item("Controle") = "CheckBoxList" Then

                    Dim cblid As String
                    Dim cbl As CheckBoxList
                    cbl = New CheckBoxList
                    cblid = "cblsearch~" & dsSearchCriteria.Tables(0).Rows(x).Item("ReportSearchid") & "~" & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField")
                    cbl = CType(phControl.FindControl(cblid), CheckBoxList)

                    Dim objItem As ListItem
                    Dim StrBuilder As StringBuilder = New StringBuilder
                    StrBuilder.Append("")
                    For Each objItem In CType(cbl, CheckBoxList).Items
                        If objItem.Selected Then
                            If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + "'" & objItem.Text.Trim & "'") Else StrBuilder.Append("'" & objItem.Text.Trim & "'")
                        End If
                    Next

                    If strWhereClause.Length = 0 Then strWhereClause.Append(" where " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " in(" & StrBuilder.ToString() & ")") Else strWhereClause.Append(" and " & dsSearchCriteria.Tables(0).Rows(x).Item("SearchField") & " in(" & StrBuilder.ToString() & ")")


                End If
            Next

        End If
        ReportSelectColumn = objReport.GetReportSelectionColumns(Session("reportid"))
        ReportQuery = " Select " & ReportSelectColumn & " From " & ReportSource & strWhereClause.ToString
        'Call BindReportGrid(ReportQuery)
        dgReport.DataSource = objComm.getdataset(ReportQuery)
        dgReport.DataBind()
        'phReportGrid.Controls.Add(dgViewResult)

    End Sub

    Private Sub EXCEL()
        Response.ClearContent()
        Response.AddHeader("content-disposition", "attachment; filename=" & ddlReportList.SelectedItem.Text & ".xls")
        Response.ContentType = "application/excel"
        Dim sw As New System.IO.StringWriter()
        Dim htw As New HtmlTextWriter(sw)
        'dgcnt.RenderControl(htw)
        dgReport.RenderControl(htw)
        Response.Write(sw.ToString())
        Response.[End]()

    End Sub

    'Protected Sub btnExp2Excel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExp2Excel.Click

    '    EXCEL()

    'End Sub

    Protected Sub btnExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExcel.Click

        If ddlReportList.SelectedItem.Text <> "-- Select --" Then
            dgReport.Visible = True
            If dgReport.DataSource <> Nothing Then
                EXCEL()
            Else
                If Session("ReportType") = "View" Then
                    Call WhereClauseForView()
                Else
                    Call WhereClauseForSP()
                End If
                EXCEL()
            End If
            
        End If
    End Sub
End Class
