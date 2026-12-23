
Partial Class CBRVideoUpload
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim branchid As String = Session("branchid")

            Dim branchids As String = Session("branchids")

            Dim bidstc As String = branchids.Replace(",", "~")




            Dim userid As String = Session("UserId")
            
            Dim videosize As String ="15728640"



      Me.Xaml1.InitParameters = "UploadPage=FileUpload.ashx,Filter=Images (*.jpg)|*.jpg,bids=" & bidstc & ",bid=" & branchid & ",uid=" & userid &",path='\\INDMHORS01\\CBRVideo\\',vsize=" & videosize  &"  "

            ' bids='" + bidstc + "',bid='" + branchid + "',uid='" + userid + "'
        End If
    End Sub
End Class
