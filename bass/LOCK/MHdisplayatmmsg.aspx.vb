Namespace BASS
    Public Class MHdisplayatmmsg
        Inherits System.Web.UI.Page
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                'ViewState("dserror") = Context.Items("myval")
                Call GetDataSet()
            End If
        End Sub
        Private Sub GetDataSet()
            'Dim sr As New System.IO.StringReader(ViewState("dserror"))
            Dim ds As New DataSet
            Dim WhereClause As String = Nothing
            If Request.QueryString("sid") = "SNG" Then
                ds = Session("SNGDS")
                Page.Title = "SNG Lock Request Status Details"
                If Request.QueryString("id") = 1 Then
                    Me.lbltitle.Text = "SNG OPEN LOCK DETAILS"
                    WhereClause = "ret_code=0"
                ElseIf Request.QueryString("id") = 2 Then
                    Me.lbltitle.Text = "SNG ERROR LOCK DETAILS"
                    WhereClause = "ret_code > 0"
                ElseIf Request.QueryString("id") = 3 Then
                    Me.lbltitle.Text = "SNG OPEN IN eCALL"
                    WhereClause = "flag = 'eCall'"
                ElseIf Request.QueryString("id") = 4 Then
                    Me.lbltitle.Text = "SNG OPEN IN eRouting"
                    WhereClause = "flag = 'eRouting'"
                Else
                    Me.lbltitle.Text = "SNG ALL LOCK DETAILS"
                End If
            ElseIf Request.QueryString("sid") = "CENCON" Then
                ds = Session("CENCONDS")
                Page.Title = "CENCON Lock Request Status Details"
                If Request.QueryString("id") = 1 Then
                    Me.lbltitle.Text = "CENCON OPEN LOCK DETAILS"
                    'WhereClause = "flag in ('LO','LC','RA') and errcode=0"
                    WhereClause = "errdesc in ('LO','LC','RA')"
                ElseIf Request.QueryString("id") = 2 Then
                    Me.lbltitle.Text = "CENCON ERROR LOCK DETAILS"
                    ' WhereClause = "flag in ('LO','LC','RA') and errcode>=8"
                    WhereClause = "errdesc in ('LO','LC','RA')"
                ElseIf Request.QueryString("id") = 3 Then
                    Me.lbltitle.Text = "CENCON LOCK OPEN IN eCALL"
                    ' WhereClause = "flag='eCall' and errcode=3"
                Else
                    Me.lbltitle.Text = "CENCON ALL LOCK DETAILS"
                End If
                'ds.ReadXml(sr)
            End If
            Dim dv As New DataView
            dv = ds.Tables(0).DefaultView
            dv.RowFilter = WhereClause
            Me.dgatm.DataSource = dv
            Me.dgatm.DataBind()
            'dv.Dispose()
        End Sub

        'Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        '    Call GetDataSet()
        'End Sub

        Protected Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim lbllocktype, lblflag, lblerrdesc As Label
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    lbllocktype = CType(e.Item.FindControl("lbllocktype"), Label)
                    lblflag = CType(e.Item.FindControl("lblflag"), Label)
                    lblerrdesc = CType(e.Item.FindControl("lblerrdesc"), Label)
                    If lbllocktype.Text = "SNG" Then
                        Select Case lblflag.Text
                            Case "eCall"
                                lblerrdesc.Text = "Open In eCall"
                            Case "eRouting"
                                lblerrdesc.Text = "Open In eRouting"
                        End Select
                    End If
                Case ListItemType.AlternatingItem
                    lbllocktype = CType(e.Item.FindControl("lbllocktype"), Label)
                    lblflag = CType(e.Item.FindControl("lblflag"), Label)
                    lblerrdesc = CType(e.Item.FindControl("lblerrdesc"), Label)
                    If lbllocktype.Text = "SNG" Then
                        Select Case lblflag.Text
                            Case "eCall"
                                lblerrdesc.Text = "Open In eCall"
                            Case "eRouting"
                                lblerrdesc.Text = "Open In eRouting"
                        End Select
                    End If
            End Select
        End Sub
    End Class
End Namespace
