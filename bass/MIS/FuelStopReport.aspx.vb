Imports System.Data.SqlClient
Imports System.Data

Namespace BASS

    Partial Class FuelStopReport
        Inherits System.Web.UI.Page
        Private viewflag As Boolean = True
        Private dVal As Integer


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = 3 'retval = BassMst.GetPermission("APMDelayReport.aspx")
                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                            'txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            'Call bindshift()
                            Call bindbranch()
                            Dim whereclause As String = " where servicegroupid =11 "
                            Call BindServiceSubGroup(whereclause)
                            txtfromdt.Text = objcommon.getBritishFormatDate(Now.Date)
                            txttodt.Text = objcommon.getBritishFormatDate(Now.Date)
                            rdbbyStop.Checked = True

                            '            Call bindbillcust()

                            '            Call Bindmonth(ddlfrommonth)
                            '            Call BindYear(ddlfromyear, 2006)
                            '            Call Bindmonth(ddltomonth)
                            '            Call BindYear(ddltoyear, 2006)

                            '            viewflag = True
                            '            'lbsubmit.Attributes.Add("onclick", "return validate();")
                            '        Else
                            '            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../blankpage.aspx")
                End Try
            End If
        End Sub

        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(False)

            Me.ckbranch.DataSource = dr
            Me.ckbranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim jscript As String = ""
            Dim stopatm As String
            Dim servicegrpid As String = "11"
            Dim bids As String
            Dim servicesubgrpid As String
            Dim servicetypeid As String
            Dim fromdate As String
            Dim todate As String
            Dim stopname As String
            Dim servicesubgrp As String
            Dim servicegrp As String
            Dim branch As String
            Dim reporttype As String

            fromdate = txtfromdt.Text
            todate = txttodt.Text

            If (rdbbyStop.Checked = True) Then
                reporttype = "stop"
            Else
                reporttype = "service"
            End If
            If (rdbbyStop.Checked = True) Then
                stopatm = "stop"
            Else
                stopatm = "atm"
            End If
            If (objcommon.GetControlValue(ckbranch) = "") Then
                jscript = "<script language=JavaScript>alert('Please select branch.')</script>"
                Exit Sub
            Else
                bids = objcommon.GetControlValue(ckbranch)
                branch = objcommon.GetControlTextValue(ckbranch)
            End If

            'servicegrpid = "11"
           
            If (objcommon.GetControlValue(ChkServiceSubGrp) = "") Then
                servicesubgrpid = String.Empty
            Else
                servicesubgrpid = objcommon.GetControlValue(ChkServiceSubGrp)
                servicesubgrp = objcommon.GetControlTextValue(ChkServiceSubGrp)
            End If

            If (objcommon.GetControlValue(chkServiceType) = "") Then
                servicetypeid = String.Empty
            Else
                servicetypeid = objcommon.GetControlValue(chkServiceType)
            End If
            If (txtStop.Text <> "") Then
                stopname = txtStop.Text
            Else
                stopname = String.Empty
            End If

            objcommon.Dispose()

            fromdate = objcommon.GetUSFormatDate(fromdate)
            todate = objcommon.GetUSFormatDate(todate)
            Server.Transfer("ViewFuelStopRpt.aspx?branchid=" & bids & "&servicesubgrpid=" & servicesubgrpid & " &servicetype=" & servicetypeid & "&stopname=" & stopname & "&fromdate=" & fromdate & "&todate=" & todate & "&branch=" & branch & "&servicesubgrp=" & servicesubgrp & "&reporttype=" & reporttype)
            RegisterClientScriptBlock("scr", jscript)
        End Sub

        Protected Sub ckbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ckbranch.SelectedIndexChanged

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)


            objcommon.Dispose()

        End Sub
        'Private Sub BindServiceGroup(ByVal whereclause As String)
        '    Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
        '    Objstate.WhereClause = whereclause
        '    Objstate.OrderBy = " order by servicegroup"
        '    chkServiceGrp.DataSource = Objstate.GetServiceGroup(False)
        '    chkServiceGrp.DataBind()
        '    Objstate.Dispose()
        'End Sub
        'Protected Sub chkServiceGrp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkServiceGrp.SelectedIndexChanged

        '    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim bids As String
        '    Dim servicegroupid As String
        '    bids = objcommon.GetControlValue(ckbranch)
        '    servicegroupid = objcommon.GetControlValue(chkServiceGrp)
        '    Dim whereclause As String = " where servicegroupid in (" & IIf(servicegroupid = "", 0, servicegroupid) & ") "
        '    BindServiceSubGroup(whereclause)
        '    objcommon.Dispose()

        'End Sub
        Private Sub BindServiceSubGroup(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by servicesubgroup"
            ChkServiceSubGrp.DataSource = Objstate.Getservicesubgroup(False)
            ChkServiceSubGrp.DataBind()
            Objstate.Dispose()
        End Sub
       
        Protected Sub ChkServiceSubGrp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkServiceSubGrp.SelectedIndexChanged

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            Dim servicegroupid As String
            Dim servicesubgroupid As String
            bids = objcommon.GetControlValue(ckbranch)
            servicesubgroupid = objcommon.GetControlValue(ChkServiceSubGrp)
            servicegroupid = "11"
            Dim whereclause As String = " where servicegroupid =11 and   servicesubgroupid in (" & IIf(servicesubgroupid = "", 0, servicesubgroupid) & ") "
            BindServiceType(whereclause)
            objcommon.Dispose()

        End Sub

       
        Private Sub BindServiceType(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by servicetype"


            chkServiceType.DataSource = Objstate.Getservicetype(False)
            chkServiceType.DataBind()
            Objstate.Dispose()
        End Sub
    End Class

End Namespace
