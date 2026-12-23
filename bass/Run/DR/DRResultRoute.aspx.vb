Imports BASS
Partial Class Run_DR_DRResultRoute
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Master.Page.Title = "Result of Routewise  Daily Run Generation"
        GenRun(Request.QueryString("branchids"), Request.QueryString("shiftids"), Request.QueryString("branchname"), Request.QueryString("routeids"))
    End Sub
    Sub GenRun(ByVal branchids As String, ByVal shiftids As String, ByVal branchname As String, ByVal routeids As String)
        Dim rids As Array
        rids = Split(routeids, ",")
        Dim i As Integer
        For i = 0 To rids.Length
            On Error Resume Next
            branchwiseSave(branchids, shiftids, branchname, rids(i))
        Next
    End Sub
    Sub branchwiseSave(ByVal branchids As String, ByVal shiftids As String, ByVal branchname As String, ByVal routeids As Integer)
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim objdradd As New BASS.BrinksArya.BusinessLogicLayer.DailyRunAdd
        Try
            Dim dval As Integer
            objdradd.branchid = branchids
            objdradd.shiftid = shiftids
            objdradd.routeid = routeids
            objdradd.AddedBy = Session("UserId")
            objdradd.iscompleted = Convert.ToInt64(Request.QueryString("isc"))
            objdradd.isfinalized = Convert.ToInt64(Request.QueryString("isf"))
            objdradd.ReasonID = ConfigurationManager.AppSettings("DRreasonid")
            objdradd.IsToday = Request.QueryString("isToday")
            dval = objdradd.RouteWiseSaveDR
            Dim routef As Integer
            routef = objdradd.MRRoute - objdradd.DRRoute


            Dim lbl As New Label

            Dim str As New StringBuilder
            str.Append("<tr class=normalTextSmallerBold>")
            str.Append("    <td>")
            str.Append(branchname)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append(shiftids)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append(objdradd.routeno)
            str.Append("    </td>")


            str.Append("    <td>")
            str.Append(objdradd.MRRoute)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append(objdradd.DRRoute)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append(IIf(routef > 0, "<b><i><font color=red size=1.5>" & routef & "</font></i></b>", routef))
            str.Append("    </td>")

            If objdradd.MRRoute = 0 And dval = 0 Then
                str.Append("    <td>")
                str.Append(DailyRunError(-9))
                str.Append("    </td>")
            Else
                str.Append("    <td>")
                str.Append(DailyRunError(dval))
                str.Append("    </td>")
            End If


            str.Append("</tr>")
            lbl.Text = str.ToString
            ' 'lbl.Text = "" & objdradd.branchname & " Shift " & shiftids & " Total Route - " & objdradd.MRRoute & " Route Generated - " & objdradd.DRRoute & "<BR> <HR>"
            plbranch.Controls.Add(lbl)
            objcommon.UpdateLockOpenXml()
            objcommon.UpdateLockCloseXml()
            objcommon.UpdateLockReasignXml()
            objcommon.UpdateLockNotCloseXml()
        Catch ex As Exception
            Dim lbl As New Label
            Dim str As New StringBuilder
            str.Append("<tr class=normalTextSmallerBold>")
            str.Append("    <td>")
            str.Append("Runtime error " & branchname)
            str.Append("    </td>")
            str.Append("    <td>")
            str.Append(shiftids)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append(routeids)
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append("0")
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append("0")
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append("0")
            str.Append("    </td>")

            str.Append("    <td>")
            str.Append("<b><i><font color=red size=2> Error - " & ex.Message & " </font></i></b>")
            str.Append("    </td>")

            str.Append("</tr>")
            lbl.Text = str.ToString
            'lbl.Text = " Runtime error of BranchID - " & branchids & " Shift Id - " & shiftids & "<b><i><font color=red size=2> Error - " & ex.Message & " </font></i></b> <BR> <BR>"
            Me.plbranch.Controls.Add(lbl)
        Finally
            objcommon.Dispose()
            objdradd.Dispose()
        End Try

    End Sub
    Function DailyRunError(ByVal mesgid As Integer) As String


        Select Case mesgid
            Case 0
                Return "<b><i><font size=1.5> Successfull</font></i></b>"
            Case -2
                Return "<b><i><font color=red size=1.5> Error -  Failed on at the time of Chaning status of Atm from Atm Log Table </font></i></b>"
            Case -3
                Return "<b><i><font color=red size=1.5> Error - Failed on at the time of Inserting Record on T_DailyRun Table </font></i></b>"
            Case -4
                Return "<b><i><font color=red size=1.5> Error - Failed on at the time of Inserting Record on T_DailyRunAtm Table </font></i></b>"
            Case -5
                Return "<b><i><font color=red size=1.5> Error- Failed on at the time of Inserting Record on T_DailyRunStop Table </font></i></b>"
            Case -1
                Return "<b><i><font color=red size=1.5> Error - Daily Run Generated</font></i></b>"
            Case -7
                Return "<b><i><font color=red size=1.5> Error - Duplicate Record in T_DailyRunAtm Table </font></i></b>"
            Case -8
                Return "<b><i><font color=red size=1.5> Error - Duplicate Record in T_DailyRunStop Table </font></i></b>"
            Case -9
                Return "<b><i><font size=1.5> No Record Found</font></i></b>"
            Case Else
                Return "<b><i><font color=red size=1.5> Error - Unkown Error </font></i></b>"

        End Select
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
End Class
