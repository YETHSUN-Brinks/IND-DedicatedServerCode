Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS

    Partial Class frmaddannexure
        Inherits System.Web.UI.Page


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Master.Page.Title = "Modify Stop Feasibility"
            Try
                If Not Page.IsPostBack Then

                    Call RegistercloseScript()
                    Me.lbltitle.Text = "Your are modifying Stop Feasibility  information."
                    Call GetDetail()
                    'Me.txtcharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                    'Me.txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
                    'Me.txtagencylimit.Attributes.Add("OnKeypress", ONLY_NUMBER)
                End If
            Catch ex As Exception

            End Try
        End Sub

        Private Sub GetDetail()
            Dim objAnnexure As New BrinksArya.BusinessLogicLayer.Annexure
            Dim ds As New DataSet
            objAnnexure.WhereClause = " where annexure8id = " & Request.QueryString("id")
            ds = objAnnexure.Annexure8Detail()

            For Each itm As DataRow In ds.Tables(0).Rows
                Me.lblclientname.Text = itm.Item("clientname").ToString()
                Me.lbladdress.Text = itm.Item("stopaddress").ToString()
                Me.lbllimit.Text = String.Format("{0:#.00}", itm.Item("limit"))
                Me.lblonbeatcall.Text = itm.Item("onbeatcall").ToString()
                Me.txtkm.Text = itm.Item("km").ToString()
                Me.txtsolid.Text = itm.Item("solid").ToString()
                Me.txtagencylimit.Text = String.Format("{0:#.00}", itm.Item("agencylimit"))
                Me.txtcharges.Text = String.Format("{0:#.00}", itm.Item("charges"))
                Me.lblrequestdate.Text = itm.Item("requestdate")

               
                If itm.Item("isbcl") = False Then
                    Me.rdobclNo.Checked = True
                    Me.lblkmstar.Text = ""
                    Me.rfvkm.Enabled = False
                Else
                    Me.rdobclYes.Checked = True
                    Me.lblkmstar.Text = ""
                    Me.rfvkm.Enabled = True
                End If

                If itm.Item("isfeasible") = False Then
                    Me.rdofeasibleNo.Checked = True
                    Me.lblalstar.Text = ""
                    Me.lblcstar.Text = ""
                    Me.rfvagencylimit.Enabled = False
                    Me.rfvcharges.Enabled = False
                Else
                    Me.rdofeasibleYes.Checked = True
                    Me.lblalstar.Text = ""
                    Me.lblcstar.Text = ""
                    Me.rfvagencylimit.Enabled = True
                    Me.rfvcharges.Enabled = True
                End If

                If itm.Item("servicetype").ToString() = "Pickup" Then
                    Me.rdopickup.Checked = True
                ElseIf itm.Item("servicetype").ToString() = "Delivery" Then
                    Me.rdodelivery.Checked = True
                Else
                    Me.rdopickup.Checked = True
                End If
            Next

        End Sub
        Sub RegistercloseScript()
            Me.btncancel.Attributes.Add("onclick", "cancelme('frmAnnexure.aspx');")
        End Sub

        Protected Sub btnsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            If (CheckValidation() = True) Then
                Call Save("NO")
            End If
        End Sub
        Private Function CheckValidation() As Boolean

            Dim ret As Boolean = True
            If Me.rdobclYes.Checked = True Then
                If Me.txtkm.Text.Trim() = "" Then
                    'Dim err As New CustomValidator
                    'err.ValidationGroup = "MyGroup"
                    'err.IsValid = False
                    'err.ErrorMessage = "Please enter KM."
                    'Page.Validators.Add(err)

                    Me.lblmessage.Text = "Please enter KM."
                    ret = False
                    Exit Function
                Else
                    If Convert.ToDecimal(Me.txtkm.Text.Trim()) = 0 Then
                        Me.lblmessage.Text = "KM should not be Zero."
                        ret = False
                        Exit Function
                    End If
                End If
            End If

            If Me.rdofeasibleYes.Checked = True Then
                If Me.txtagencylimit.Text.Trim() = "" Then
                    Me.lblmessage.Text = "Please enter Agency Limit."
                    ret = False
                    Exit Function
                Else
                    If Convert.ToDecimal(Me.txtagencylimit.Text.Trim()) = 0 Then
                        Me.lblmessage.Text = "Agency Limit should not be Zero."
                        ret = False
                        Exit Function
                    End If
                End If

                If Me.txtcharges.Text.Trim() = "" Then
                    Me.lblmessage.Text = "Please enter Charges."
                    ret = False
                    Exit Function
                Else
                    If Convert.ToDecimal(Me.txtcharges.Text.Trim()) = 0 Then
                        Me.lblmessage.Text = "Charges should not be Zero."
                        ret = False
                        Exit Function
                    End If
                End If
            End If
            Return ret


        End Function
        Private Sub Save(ByVal vReturn As String)
            Dim objAnnex As New BASS.BrinksArya.BusinessLogicLayer.Annexure
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim rVal As Integer
            Try
                If Page.IsValid = True Then


                    objAnnex.Annexure8ID = Request.QueryString("id")
                    objAnnex.ClientName = Me.lblclientname.Text
                    objAnnex.StopAddress = Me.lbladdress.Text
                    objAnnex.Limit = Me.lbllimit.Text
                    objAnnex.isOnCall = IIf(Me.lblonbeatcall.Text = "OnCall", True, False)
                    If rdofeasibleYes.Checked = True Then
                        objAnnex.isFeasible = True
                    Else
                        objAnnex.isFeasible = False
                    End If

                    If rdobclYes.Checked = True Then
                        objAnnex.isBCL = True
                    Else
                        objAnnex.isBCL = False
                    End If

                    objAnnex.KM = IIf(Me.txtkm.Text.Trim() = "", Nothing, Me.txtkm.Text.Trim())
                    objAnnex.SolID = IIf(Me.txtsolid.Text.Trim() = "", Nothing, Me.txtsolid.Text.Trim())
                    objAnnex.AgencyLimit = IIf(Me.txtagencylimit.Text.Trim() = "", Nothing, Me.txtagencylimit.Text.Trim())
                    objAnnex.Charges = IIf(Me.txtcharges.Text.Trim() = "", Nothing, Me.txtcharges.Text.Trim())
                    objAnnex.ModifiedBy = Session("userid")
                    objAnnex.RequestDate = objcommon.GetUSFormatDate(Me.lblrequestdate.Text)

                    If Me.rdopickup.Checked = True Then
                        objAnnex.ServiceType = "Pickup"
                    Else
                        objAnnex.ServiceType = "Delivery"
                    End If

                    objAnnex.StatusID = "Close"

                    rVal = objAnnex.UpdateAnnexure8()

                    If vReturn = "NO" Then
                        If rVal = 1 Then
                            Me.lblmessage.Text = "Record Save Successfully."
                        ElseIf rVal = -3 Then
                            Me.lblmessage.Text = "Record should not be changed because Status is changed."
                        ElseIf rVal = -2 Then
                            Me.lblmessage.Text = "Client name aready exists."
                        ElseIf rVal = -1 Then
                            Me.lblmessage.Text = "Contact Admin."
                        End If
                    ElseIf vReturn = "Yes" Then
                        If rVal = 1 Then
                            Server.Transfer("frmAnnexure.aspx")
                        ElseIf rVal = -3 Then
                            Me.lblmessage.Text = "Record should not be changed because Status is changed."
                        ElseIf rVal = -2 Then
                            Me.lblmessage.Text = "Client name aready exists."
                        ElseIf rVal = -1 Then
                            Me.lblmessage.Text = "Contact Admin."
                        End If

                    End If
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
            'dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        'Protected Sub btnsubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitexit.ServerClick
        '    Call Save("Yes")
        'End Sub
    End Class

End Namespace
