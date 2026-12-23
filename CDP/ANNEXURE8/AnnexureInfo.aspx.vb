Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS
    Partial Class AnnexureInfo
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            lbltitle.Text = "Stop Feasibility Information"
            GetDetail()
        End Sub

        Private Sub GetDetail()
            Dim objAnnexure As New Annexure
            Dim oComman As New BrinksArya.BusinessLogicLayer.Common
            Dim ds As New DataSet
            objAnnexure.WhereClause = " where annexure8id = " & Request.QueryString("id")
            ds = objAnnexure.Annexure8Detail()

            For Each itm As DataRow In ds.Tables(0).Rows
                Me.lblClientName.Text = itm.Item("clientname").ToString()
                Me.lblAddress.Text = itm.Item("stopaddress").ToString()
                Me.lblLimit.Text = String.Format("{0:#.00}", itm.Item("limit"))
                Me.lblOnCall.Text = itm.Item("onbeatcall").ToString()
                Me.lblFeasible.Text = Convert.ToString(itm.Item("feasible"))
                Me.lblCLBCL.Text = Convert.ToString(itm.Item("clbcl"))
                Me.lblServiceType.Text = Convert.ToString(itm.Item("servicetype"))
                Me.lblKM.Text = Convert.ToString(itm.Item("km"))
                Me.lblSolId.Text = Convert.ToString(itm.Item("solid"))
                Me.lblAgencyLimit.Text = String.Format("{0:#.00}", itm.Item("agencylimit"))
                Me.lblCharges.Text = String.Format("{0:#.00}", itm.Item("charges"))
                Me.lblRequestDt.Text = itm.Item("requestdate")

                'If itm.Item("onbeatcall").ToString() = "On Call" Then
                '    Me.lblOnCall.Text = Yes
                'Else
                '    Me.lblOnCall.Text = True
                'End If

            Next

        End Sub
    End Class
End Namespace
