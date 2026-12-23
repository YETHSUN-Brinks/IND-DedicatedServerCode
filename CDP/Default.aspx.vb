Imports System.Net.Sockets
Imports System.Reflection
Imports System.Data
Imports System.Data.SqlClient

Namespace BASS

    Public Class _default
        Inherits System.Web.UI.Page
        Private Client As TcpClient
        Private PublicIP As String
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            'Dim ipend As Net.IPEndPoint = Client.Client.RemoteEndPoint

            'PublicIP = ipend.Address.ToString
            'Dim obj As BASS.BrinksArya.BusinessLogicLayer.ClientConnection
            'lblip.Text = obj.PublicIPAddress2
            ' atmlevel.DataSource = GetCollection(10)
            ' atmlevel.DataBind()
            Dim passworddays As Integer = Session("PasswordExpireddays")
            Dim gad As Integer = Session("GAD")
            If gad = 1 Then
                Session("GAD") = 0
                Dim jscript As String = ""
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                jscript = "<script language=JavaScript>alert('You are  password is going to be  expire with in " & passworddays & " days ,if you want to change the password please login to windows account.')</script>"
                RegisterClientScriptBlock("scr", jscript)
            End If
           
        End Sub
        Public Class ALC
            Inherits ArrayList
            Public Enum DRAtmNotOpen
                atmlevelid
                atmlevel
            End Enum
        End Class
        Function GetCollection(ByVal count As Integer) As ArrayList
            Dim atmlevel As New ArrayList
            Dim i As Integer
            atmlevel.Insert(0, "--Select--")
            For i = 1 To count
                atmlevel.Add(i)
            Next
            Return atmlevel
        End Function
 
       
       
    End Class

End Namespace
