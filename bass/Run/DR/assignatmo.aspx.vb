Imports System.Data.SqlClient
Imports System.Data
Imports System
Namespace BASS
    Partial Class Run_DR_assignatmo
        Inherits System.Web.UI.Page
        'Dim sdr As SqlDataReader

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Try
                    Call Bindbranch(Request.QueryString("bid"))
                    Me.lbsubmit.Attributes.Add("OnClick", "return SetAtmOfficer('" & Request.QueryString("atmo1") & "','" & Request.QueryString("atmo2") & "','" & Request.QueryString("hdnemp1id") & "','" & Request.QueryString("hdnemp2id") & "')")

                    'sdr = GetDRatmO(Request.QueryString("id"))
                    'If sdr.HasRows Then
                    '    While sdr.Read
                    '        Call Bindbranch(Request.QueryString("bid"))
                    '        Me.lbsubmit.Attributes.Add("OnClick", "return SetAtmOfficer('" & Request.QueryString("atmo1") & "','" & Request.QueryString("atmo2") & "','" & Request.QueryString("hdnemp1id") & "','" & Request.QueryString("hdnemp2id") & "')")
                    '    End While
                    'End If
                Catch ex As Exception
                    Call TrapError(ex)
                End Try
            End If
        End Sub
        Private Function GetDRatmO(ByVal dailyrunid As String) As SqlDataReader
            Dim sql As String = "select  atmofficer1empid,atmofficer2empid from t_dailyrun where dailyrunid='" & dailyrunid & "'"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
        End Function
        Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
        Private Sub Bindbranch(ByVal bid As Integer)
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun

            obj.WhereClause = " where dailyrunid = '" & Request.QueryString("id") & "'"
            itm = obj.GetDailyRun()
            objsharedresources.WhereClause = " where t_sharedresources.branchid = " & bid

            ds = objsharedresources.GetSharedBranch(False)

            ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"
            Me.ddlatmo1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlatmo1branch.DataBind()
            Me.ddlatmo1branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            Me.ddlatmo2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlatmo2branch.DataBind()
            Me.ddlatmo2branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).atmofficer1_branch <> "" Then
                If Not Me.ddlatmo1branch.Items.FindByValue(itm(0).atmofficer1_branch) Is Nothing Then
                    Me.ddlatmo1branch.Items.FindByValue(itm(0).atmofficer1_branch).Selected = True
                Else
                    Me.ddlatmo1branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If


            If itm(0).atmofficer2_branch <> "" Then
                If Not Me.ddlatmo2branch.Items.FindByValue(itm(0).atmofficer2_branch) Is Nothing Then
                    Me.ddlatmo2branch.Items.FindByValue(itm(0).atmofficer2_branch).Selected = True
                Else
                    Me.ddlatmo2branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            
            BindAtmOfficer1(ddlatmo1branch.SelectedValue, itm(0).atmofficer1empid)
            BindAtmOfficer2(ddlatmo2branch.SelectedValue, itm(0).atmofficer2empid)
         
        End Sub
        Private Sub BindAtmOfficer1(ByVal id As Integer, ByVal empid As Integer)

            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & id
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmo1.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmo1.DataBind()
            'If Not Me.ddlatmo1.Items.FindByValue(empid) Is Nothing Then
            '    Me.ddlatmo1.Items.FindByValue(empid).Selected = True
            'End If
            'objemp.Dispose()

            Dim ar As ArrayList
            Dim Objoff1 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Objoff1.OrderBy = " order by fname"
            Objoff1.WhereClause = " where branchid = " & id & GetEmployeeLockType(Request.QueryString("id"))
            ar = Objoff1.GetEmpDetail(True)
            Me.ddlatmo1.DataSource = ar
            Me.ddlatmo1.DataBind()
            If Not Me.ddlatmo1.Items.FindByValue(empid) Is Nothing Then
                Me.ddlatmo1.Items.FindByValue(empid).Selected = True
            End If
            Objoff1.Dispose()
        End Sub
        Private Sub BindAtmOfficer2(ByVal id As Integer, ByVal empid As Integer)
            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & id
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmo2.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmo2.DataBind()
            'If Not Me.ddlatmo2.Items.FindByValue(empid) Is Nothing Then
            '    Me.ddlatmo2.Items.FindByValue(empid).Selected = True
            'End If
            'objemp.Dispose()

            Dim ar As ArrayList
            Dim Objoff As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Objoff.OrderBy = " order by fname"
            Objoff.WhereClause = " where branchid = " & id
            ar = Objoff.GetEmpDetail(True)
            Me.ddlatmo2.DataSource = ar
            Me.ddlatmo2.DataBind()
            If Not Me.ddlatmo2.Items.FindByValue(empid) Is Nothing Then
                Me.ddlatmo2.Items.FindByValue(empid).Selected = True
            End If

            Objoff.Dispose()
        End Sub
        Private Function GetEmployeeLockType(ByVal Dailyrunid As String) As String
            Dim sql As String = "select distinct upperlocktypecode from V_DailyRunAtmNotFinalised where dailyrunid = '" & Dailyrunid & "'"
            Dim qry As String = Nothing
            Dim dr As SqlDataReader
            Dim al As New ArrayList
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            If dr.HasRows Then
                While dr.Read
                    al.Add(dr("upperlocktypecode"))
                End While
            End If

            If al.Count <> 0 Then
                For i As Integer = 0 To al.Count - 1
                    If al(i).ToString = "MH" Then
                        qry = qry & " and ismhlock=1"
                    ElseIf al(i).ToString = "SG" Then
                        qry = qry & " and issnglock=1"
                    ElseIf al(i).ToString = "SNG" Then
                        qry = qry & " and issnglock=1"
                    ElseIf al(i).ToString = "Fixed" Then
                        qry = qry & " and manual=1"
                    End If
                Next
            End If

            dr.Close()
            Return qry
        End Function


        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim retval As Integer
            Dim jscript As String
            Try

                If Me.ddlatmo1.SelectedItem.Value <> 0 Then
                    obj.dailyrunid = Request.QueryString("id")
                    obj.AtmOfficer1_Branch = Me.ddlatmo1branch.SelectedItem.value
                    obj.AtmOfficer2_Branch = Me.ddlatmo2branch.SelectedItem.value
                    obj.atmofficer1empid = Me.ddlatmo1.SelectedItem.Value
                    obj.atmofficer2empid = Me.ddlatmo2.SelectedItem.Value
                    obj.runamt = Request.QueryString("ramt")
                    obj.ModifiedBy = Session("userid")
                    retval = obj.UpdateEmployeeToDR()
		    '-------------Added by Mithila on 20/05/2017 for upadte EmployeetoDR in T_DailyRunBGVS-------- 
                    retval = obj.UpdateBGVSEmployeeToDR()
                    obj.Dispose()
                    If retval = 0 Then
                        jscript = "<script language=JavaScript>alert('Employee Assign Successfully.'); window.close();<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ElseIf retval = -1 Then
                        jscript = "<script language=JavaScript>alert('You cannot assign employee. Because this run is already completed. '); window.close();<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        jscript = "<script language=JavaScript>alert('Please contact to system administrator.'); window.close();<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    End If
                Else
                    jscript = "<script language=JavaScript>alert('Please select atm officer 1 .');<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                End If

                
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../../DelErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../DelErrMessage.aspx")
            traperror.Dispose()
        End Sub


        Protected Sub ddlatmo2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo2branch.SelectedIndexChanged
            BindAtmOfficer2(ddlatmo2branch.SelectedValue, -1)
        End Sub
        Protected Sub ddlatmo1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo1branch.SelectedIndexChanged
       
            BindAtmOfficer1(ddlatmo1branch.SelectedValue, -1)
        End Sub
    End Class
End Namespace
