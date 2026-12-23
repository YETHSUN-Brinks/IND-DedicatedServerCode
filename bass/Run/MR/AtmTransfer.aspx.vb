Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS
    Partial Class Run_DR_AtmTransfer
        Inherits System.Web.UI.Page
        Private cntatm As Integer
        Private cnt As Integer = 0
        Private objStrScript, objStrAccessid As String
        Private strScript, StrAllScript As String

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                If Not Page.IsPostBack = True Then
                    'Dim did, daid As String
                    'did = Request.QueryString("did")
                    'daid = Request.QueryString("daid")
                    lbltitle.Text = "Current Route Information"
                    bindvalues()
                    bindMrAtm(Request.QueryString("did"))
                    lbsubmit.Attributes.Add("onclick", "return CheckATM();")
                    BindScript()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Sub bindvalues()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Dim itm As New MasterRunColloection
            obj.WhereClause = " where masterrunid='" & Request.QueryString("did") & "'"
            itm = obj.GetMasterRun(False)
            If itm.Count > 0 Then

                pnl.Visible = True
                lblrtclose.Visible = False
                lblrno.Text = itm(0).runno
                lblbranch.Text = itm(0).branchname
                lbldayno.Text = itm(0).dayno
                lbloff1.Text = itm(0).atmofficer1empname
                lbloff2.Text = itm(0).atmofficer2empname
                lblbranchid.Text = itm(0).branchid
                lblrouteid.Text = itm(0).routeid
                lblruntype.Text = itm(0).runtypeid
                bindrouteEOD(Request.QueryString("did"), itm(0).dayno, itm(0).runtypeid, itm(0).branchid)
                bindrun(0, 0)
                If Not chkdayall.Items.FindByValue(lbldayno.Text) Is Nothing Then
                    chkdayall.Items.FindByValue(lbldayno.Text).Selected = True
                    chkdayall.Items.FindByValue(lbldayno.Text).Enabled = False
                End If
            Else
                pnl.Visible = False
                lblrtclose.Visible = True
                lblrtclose.Text = "Please Contact Administrator"
            End If

            obj.Dispose()
            itm = Nothing
        End Sub

        Public Sub bindrouteEOD(ByVal masterrunid As Integer, ByVal dayno As Integer, ByVal runtypeid As Integer, ByVal branchid As Integer)
            Dim dt As New DataTable
            Dim connString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            ' Dim connString As String = "Server=MYCOMPUTER\SQLEXPRESS;Database=scales;Trusted_Connection=True"
            Using myConn As New SqlConnection(connString)
                myConn.Open()
                Using cmd = myConn.CreateCommand()
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandText = "SP_BindRoutenoruntype"
                    cmd.Parameters.AddWithValue("@masterrunid", masterrunid)
                    cmd.Parameters.AddWithValue("@dayno", dayno)
                    cmd.Parameters.AddWithValue("@runtype", runtypeid)
                    cmd.Parameters.AddWithValue("@branchid", branchid)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                        If dt.Rows.Count > 0 Then
                            ddlrouteno.DataSource = dt
                            ddlrouteno.DataBind()
                        End If
                    End Using
                End Using
            End Using
            ddlrouteno.Items.Insert(0, New ListItem("--Select--", "0"))
        End Sub



        Public Sub bindMrAtm(ByVal drrunid As String)
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Try
                
                objdr.WhereClause = " where  masterrunid =" & drrunid
                objdr.OrderBy = " order by atmnumber "
                rptatmstop.DataSource = objdr.GetAtmStop()
                rptatmstop.DataBind()
                cntatm = rptatmstop.Items.Count
                hdncnt.Value = cntatm
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objdr.Dispose()
            End Try
        End Sub

        Public Sub bindroute(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Obj.WhereClause = "where branchid=" & branchid & " and routeid <> " & lblrouteid.Text
            Obj.OrderBy = " order by routeno "
            ddlrouteno.DataSource = Obj.Get_BranchRoute(True)
            ddlrouteno.DataBind()
            Obj.Dispose()
        End Sub


        Public Sub bindrun(ByVal branchid As Integer, ByVal routeid As Integer)
            Dim objrslist As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            objrslist.WhereClause = " where branchid =" & branchid & " and routeid = " & routeid
            objrslist.OrderBy = " Order by runno"
            rptrunno.DataSource = objrslist.GetRunNo()
            rptrunno.DataBind()
            objrslist.Dispose()
            objcommon.Dispose()
        End Sub
        Private Sub Transfer()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Dim retval As Integer
            Dim chkrun, chkatm As CheckBox
            Dim chklist As CheckBoxList
            Dim mrids As String = ""
            Dim days As String = ""
            Dim lblmrid, lblatmid, lblservicetypeid, lblartime, lblflg, lblatmno As Label
            Dim sqlrd As SqlDataReader
            Dim runno As String = ""
            Try
                obj.masterrunid = Request.QueryString("did")
                obj.AddedBy = Session("UserId")
                obj.branchid = lblbranchid.Text
                'obj.dayno = lbldayno.Text
                obj.routeid = lblrouteid.Text
                For Each itm As RepeaterItem In Me.rptrunno.Items

                    chkrun = CType(itm.FindControl("chkrun"), CheckBox)
                    lblmrid = CType(itm.FindControl("lblmrid"), Label)
                    If chkrun.Checked = True Then
                        mrids = mrids & IIf(mrids.Length > 0, ",", "") & lblmrid.Text
                    End If
                Next
                If mrids.Length <= 0 Then
                    lblmessage.Text = "Please select atleast one run"
                Else

                    obj.targetMRids = mrids

                    For Each itm As RepeaterItem In Me.rptatmstop.Items

                        chkatm = CType(itm.FindControl("chkatm"), CheckBox)
                        lblatmid = CType(itm.FindControl("lblatmid"), Label)
                        lblservicetypeid = CType(itm.FindControl("lblservicetypeid"), Label)
                        lblartime = CType(itm.FindControl("lblartime"), Label)
                        lblflg = CType(itm.FindControl("lblflg"), Label)
                        lblatmno = CType(itm.FindControl("lblatmno"), Label)
                        chklist = CType(itm.FindControl("chklist"), CheckBoxList)

                        days = GetId(chklist, 0)

                        If chkatm.Checked = True Then
                            cnt = cnt + 1
                            obj.atmids = lblatmid.Text
                            obj.arrivaltime = lblartime.Text
                            obj.servicetypeid = lblservicetypeid.Text
                            obj.stoptype = IIf(lblflg.Text = 1, "ATM", "STOP")
                            obj.daynos = days
                            retval = obj.TransferATMSTOP()
                            If retval >= 0 Then
                                lblmessage.Text = "Atms & stops are successfully transferred."
                            ElseIf retval = -1 Then

                                If lblflg.Text = 1 Then
                                    obj.WhereClause = " where atmid = " & lblatmid.Text & " and servicetypeid = " & lblservicetypeid.Text & " and masterrunid in (" & mrids & ") and convert(datetime,arrivaltime) = '" & lblartime.Text & "'  "
                                    sqlrd = obj.GetDuplicateAtm()
                                Else
                                    obj.WhereClause = " where stopid = " & lblatmid.Text & " and srvicetypeid = " & lblservicetypeid.Text & " and masterrunid in (" & mrids & ") and convert(datetime,arrivaltime) = '" & lblartime.Text & "'  "
                                    sqlrd = obj.GetDuplicateStop()
                                End If
                                While sqlrd.Read
                                    runno = runno & IIf(runno.Length > 0, ",", "") & sqlrd.Item(0).ToString()
                                End While
                                lblmessage.Text = lblatmno.Text & " has allready transferred to Run " & runno
                                Exit For
                                
                            Else
                                Exit For
                                lblmessage.Text = "Atms & stops can not be transferred...Please contact administrator."
                            End If
                        End If
                    Next
                    If cnt = 0 Then
                        lblmessage.Text = "Please select atleast one ATM/STOP"
                    Else
                        obj.UpdateIncompleteFLAGMR()
                        bindMrAtm(Request.QueryString("did"))
                        If cntatm = 0 Then
                            lbsubmit.Disabled = True
                        Else
                            lbsubmit.Disabled = False
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = ""
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = True Then
                    Str = Str & IIf(Str.Length > 0, ",", "") & CheckBoxList.Items(i).Value
                End If
            Next
            If Str Is Nothing Then
                If flg = 1 Then
                    For j = 0 To CheckBoxList.Items.Count - 1
                        Id1 = Id1 & IIf(Id1.Length > 0, ",", "") & CheckBoxList.Items(j).Value
                    Next
                    If Len(Id1) <= 0 Then
                        Id = 0
                    Else
                        Id = Right(Id1, Len(Id1) - 1)
                    End If
                Else
                    Id = 0
                End If
            Else
                Id = Str
            End If

            Return Id
        End Function
        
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
        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Transfer()
            BindScript()
        End Sub

        Protected Sub ddlrouteno_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlrouteno.SelectedIndexChanged
            bindrun(lblbranchid.Text, ddlrouteno.SelectedItem.Value)
            BindScript()
        End Sub


        Private Sub AddnonScript(ByVal objchk As CheckBoxList, ByVal a As Integer)
            For a = 0 To objchk.Items.Count - 1
                objchk.Items(a).Attributes("OnClick") = String.Format("ViewCheck({0},'{1}',{2});", chkdayall.Items(a).Value, chkdayall.ClientID, a)
            Next
        End Sub

        Private Sub BindCaseScript()
            Dim k, m As Integer
            Dim strprint As String = ""
            Dim strbreak As String = ""
            Dim strchkbox As String = ""
            Dim objAccessStr() As String
            Dim objAccessid() As String

            objStrScript = hdnobjStrScript.Value
            objStrAccessid = hdnobjStrAccessid.Value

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

            For k = 0 To Me.chkdayall.Items.Count - 1
                strprint = "case " & Me.chkdayall.Items(k).Value & ":" & Environment.NewLine
                For m = 0 To objAccessStr.Length - 1
                    If objAccessid(m) = Me.chkdayall.Items(k).Value Then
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

        Private Sub BindScript()
            Call AddnonScript(chkdayall, 0)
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
        Protected Sub rptatmstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptatmstop.ItemDataBound
            Dim chklist As CheckBoxList
            Dim lblatmid, lblservicetypeid, lblartime, lblflg As Label
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun

            Try
                Select Case e.Item.ItemType
                   
                    Case ListItemType.Item
                        lblatmid = CType(e.Item.FindControl("lblatmid"), Label)
                        lblservicetypeid = CType(e.Item.FindControl("lblservicetypeid"), Label)
                        lblartime = CType(e.Item.FindControl("lblartime"), Label)
                        chklist = CType(e.Item.FindControl("chklist"), CheckBoxList)
                        lblflg = CType(e.Item.FindControl("lblflg"), Label)
                        obj.branchid = lblbranchid.Text
                        obj.atmids = lblatmid.Text
                        obj.routeid = lblrouteid.Text
                        If lblflg.Text = 1 Then
                            chklist.DataSource = obj.GetDayATM()
                        Else
                            chklist.DataSource = obj.GetDaySTOP()
                        End If
                        chklist.DataValueField = "dayno"
                        chklist.DataTextField = "dayname"
                        chklist.DataBind()
                        If Not chklist.Items.FindByValue(lbldayno.Text) Is Nothing Then
                            chklist.Items.FindByValue(lbldayno.Text).Selected = True
                            chklist.Items.FindByValue(lbldayno.Text).Enabled = False
                        End If
                        BindScriptStr(chklist)
                    Case ListItemType.AlternatingItem
                        lblatmid = CType(e.Item.FindControl("lblatmid"), Label)
                        lblservicetypeid = CType(e.Item.FindControl("lblservicetypeid"), Label)
                        lblartime = CType(e.Item.FindControl("lblartime"), Label)
                        chklist = CType(e.Item.FindControl("chklist"), CheckBoxList)
                        lblflg = CType(e.Item.FindControl("lblflg"), Label)
                        obj.branchid = lblbranchid.Text
                        obj.atmids = lblatmid.Text
                        obj.routeid = lblrouteid.Text

                        If lblflg.Text = 1 Then
                            chklist.DataSource = obj.GetDayATM()
                        Else
                            chklist.DataSource = obj.GetDaySTOP()
                        End If
                        chklist.DataValueField = "dayno"
                        chklist.DataTextField = "dayname"
                        chklist.DataMember = "dayno"
                        chklist.DataBind()
                        If Not chklist.Items.FindByValue(lbldayno.Text) Is Nothing Then
                            chklist.Items.FindByValue(lbldayno.Text).Selected = True
                            chklist.Items.FindByValue(lbldayno.Text).Enabled = False
                        End If
                        BindScriptStr(chklist)
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub BindScriptStr(ByVal objchk As Object)
            Dim j As Integer
            For j = 0 To objchk.Items.Count() - 1
                objStrScript = objStrScript & "document.all." & objchk.ClientID & "_" & j & ".checked = objval;,"
                objStrAccessid = objStrAccessid & objchk.Items(j).value & ","
            Next
            hdnobjStrScript.Value = objStrScript
            hdnobjStrAccessid.Value = objStrAccessid
        End Sub
    End Class
End Namespace
