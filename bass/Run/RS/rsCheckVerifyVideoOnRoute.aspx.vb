Imports System.Data.SqlClient
Imports BASS
Namespace BASS
    Partial Class rsCheckVerifyVideoOnRoute
        Inherits System.Web.UI.Page
        Private drid As String
        Private drrundate As String
        Private Image As String
        Private Image_Name As String
        Private table As New DataTable

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            If Not Page.IsPostBack Then
                Me.lblnoofVideo.Text = Request.QueryString("noofVideo")
                Me.lblrouteAtmCount.Text = Request.QueryString("routeAtmCount")
                Me.lblverifyvideocount.Text = Request.QueryString("verifyVideoCount")
                Me.lblminimumVideoCount.Text = Request.QueryString("minimumVideoCount")
                Me.lblvideocounttobeVerified.Text = IIf(Convert.ToInt32(Request.QueryString("verifyVideoCount").ToString()) <= Convert.ToInt32(Request.QueryString("minimumVideoCount").ToString()), Convert.ToInt32(Request.QueryString("minimumVideoCount").ToString()) - Convert.ToInt32(Request.QueryString("verifyVideoCount").ToString()), 0)
                If ConfigurationManager.AppSettings("servername1").ToString() = "CSC" Then
                    Me.hlURL.Text = "http://10.195.20.20/ecbr/CBRRS/FrmVerifyVideo.aspx"
                    Me.hlURL.NavigateUrl = "http://10.195.20.20/ecbr/CBRRS/FrmVerifyVideo.aspx"
                ElseIf ConfigurationManager.AppSettings("servername1").ToString() = "Live" Then
                    Me.hlURL.Text = "https://brinksindia.com/ecbr/CBRRS/FrmVerifyVideo.aspx"
                    Me.hlURL.NavigateUrl = "https://brinksindia.com/ecbr/CBRRS/FrmVerifyVideo.aspx"
                End If
            End If


            'Dim ordertbl As New DataTable=obj.
        End Sub

    End Class
End Namespace
