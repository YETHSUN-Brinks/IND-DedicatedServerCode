Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports System.IO
Imports System.Text
Imports Admin

Imports Admin.BrinksArya.BusinessLogicLayer.Collections

Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class MenuWriter
        Inherits System.ComponentModel.Component
        Private dt As New DataTable
        Private dt1 As New DataTable
        Private dt2 As New DataTable
        Private dr As DataRow
        Private dr1 As DataRow
        Private dr2 As DataRow
        Private dr3 As DataRow
        Private app_path As String
        Private strmenuname As String

        Private strfile As New StringBuilder
        Private strmenufile As FileStream
        Private strmenuincname As String = "C:\Inetpub\wwwroot\Admin\Includes\menu.inc"


#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Component overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region

        Function GeneratejsMenu(ByVal groupid As String) As String
            Try
                Dim strmFile As StreamWriter
                strmenuname = "C:\inetpub\wwwroot\Admin\js\" & groupid & "menu.js"
                Dim dsmenu As New DataSet

                '' Dim objconnection As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
                ' Dim strSQL As String = "select menuid,menusubid,menuname,url from v_getmenu where groupid=" & groupid & " or (groupid=0) order by menusubid,menuid"

                'Dim da As New SqlDataAdapter
                ' da = New SqlDataAdapter(strSQL, objconnection)
                ' da.Fill(dsmenu)
                If ConfigurationManager.AppSettings("ServerType") = "CSC" Then
                    dsmenu = GetMenuDataCSCserver(groupid)
                ElseIf ConfigurationManager.AppSettings("ServerType") = "Live" Then
                    dsmenu = GetMenuDataLiveserver(groupid)
                End If


                dt = dsmenu.Tables(0)
                WriteHeader(dt.Select("menusubid=0").Length)

                Dim i As Integer = 0
                For Each dr In dt.Select("menusubid=0")
                    i = i + 1
                    WriteMainMenu(i, dr(2), dt.Select("menusubid=" & dr(0) & "").Length)
                    Dim e As Integer = 0
                    For Each dr1 In dt.Select("menusubid=" & dr(0) & "")
                        e = e + 1
                        If dr1(3) = """""" Then
                            WriteSubMenu("  Menu" & i, e, dr1(2), "#", dt.Select("menusubid=" & dr1(0) & "").Length)
                            Dim f As Integer = 0
                            For Each dr2 In dt.Select("menusubid=" & dr1(0) & "")
                                f = f + 1
                                If dr2(3) = """""" Then
                                    Dim mn As String
                                    mn = e.ToString & "_" & f
                                    WriteSubMenu("  Menu" & i, mn, dr2(2), "#", dt.Select("menusubid=" & dr2(0) & "").Length)
                                    Dim g As Integer = 0
                                    For Each dr3 In dt.Select("menusubid=" & dr2(0) & "")
                                        g = g + 1
                                        Dim mn1 As String
                                        mn1 = mn.ToString & "_" & g
                                        WriteSubMenu("      Menu" & i, mn1, dr3(2), dr3(3), 0)
                                    Next
                                Else
                                    Dim mn As String
                                    mn = e.ToString & "_" & f
                                    WriteSubMenu("      Menu" & i, mn, dr2(2), dr2(3), 0)
                                End If
                            Next
                        Else
                            WriteSubMenu("  Menu" & i, e, dr1(2), dr1(3), 0)
                        End If
                    Next
                Next
                strmenufile = File.Open(strmenuname, FileMode.Create, FileAccess.ReadWrite)
                strmenufile.Close()
                strmFile = File.AppendText(strmenuname)
                strmFile.Write(strfile.ToString & Environment.NewLine)
                strmFile.Close()
            Catch ex As Exception
                Return "-11"
            End Try
            Return "1"
        End Function

        Sub WriteMainMenu(ByVal menuno As String, ByVal menuname As String, ByVal maxmenu As String)
            strfile.Append("Menu" & menuno & "=new Array(""<img src="" + url+ ""/images/db.gif border=0>" & menuname & " "","""",""""," & maxmenu & ",20,140); " & Environment.NewLine)
        End Sub
        Sub WriteSubMenu(ByVal mainmenuno As String, ByVal submenuno As String, ByVal menuname As String, ByVal urlname As String, ByVal maxmenu As String)
            Dim servernameNew As String = """+servername+"""
            If urlname = "#" Then
                strfile.Append("" & mainmenuno & "_" & submenuno & "=new Array(""<img src="" + url+ ""/images/db.gif border=0>" & menuname & """" & "," & """" & urlname.Replace("10.195.20.20", servernameNew) & " "",""""," & maxmenu & ",20,250);" & Environment.NewLine)
            Else
                strfile.Append("" & mainmenuno & "_" & submenuno & "=new Array(""<img src="" + url+ ""/images/db.gif border=0>" & menuname & """" & ",""" & "" & urlname.Replace("10.195.20.20", servernameNew) & " "",""""," & maxmenu & ",20,260);" & Environment.NewLine)
                'strfile.Append("" & mainmenuno & "_" & submenuno & "=new Array(""<img src="" + url+ ""/images/db.gif border=0>" & menuname & """" & ",url+""" & "" & urlname & " "",""""," & maxmenu & ",20,160);" & Environment.NewLine)
            End If
        End Sub
        Sub WriteHeader(ByVal noflm As String)
            With strfile
                strfile.Append("var NoOffFirstLineMenus=" & noflm & "; " & Environment.NewLine)
                strfile.Append("var LowBgColor='#eeeeee';" & Environment.NewLine)
                strfile.Append("var LowSubBgColor='#eeeeee';" & Environment.NewLine)
                strfile.Append("var HighBgColor='#8CAEE1';" & Environment.NewLine)
                strfile.Append("var HighSubBgColor='#8CAEE1';" & Environment.NewLine)
                strfile.Append("var FontLowColor='#000000';" & Environment.NewLine)
                strfile.Append("var FontSubLowColor='black';" & Environment.NewLine)
                strfile.Append("var FontHighColor='#000000';" & Environment.NewLine)
                strfile.Append("var FontSubHighColor='white';" & Environment.NewLine)
                strfile.Append("var BorderColor='';" & Environment.NewLine)
                strfile.Append("var BorderSubColor='#a5acb2';" & Environment.NewLine)
                strfile.Append("var BorderWidth=0;" & Environment.NewLine)
                strfile.Append("var BorderBtwnElmnts=1;" & Environment.NewLine)
                strfile.Append("var FontFamily = ""verdana,arial,Tahoma,comic sans ms,technical"";" & Environment.NewLine)
                strfile.Append("var FontSize=10;" & Environment.NewLine)
                strfile.Append("var FontBold=1;" & Environment.NewLine)
                strfile.Append("var FontItalic=0;" & Environment.NewLine)
                strfile.Append("var MenuTextCentered='left';" & Environment.NewLine)
                strfile.Append("var MenuCentered='left';" & Environment.NewLine)
                strfile.Append("var MenuVerticalCentered='top';" & Environment.NewLine)
                strfile.Append("var ChildOverlap=.2;" & Environment.NewLine)
                strfile.Append("var ChildVerticalOverlap=.2;" & Environment.NewLine)
                strfile.Append("var StartTop=90;" & Environment.NewLine)
                strfile.Append("var StartLeft=5;" & Environment.NewLine)
                strfile.Append("var VerCorrect=0;" & Environment.NewLine)
                strfile.Append("var HorCorrect=0;" & Environment.NewLine)
                strfile.Append("var LeftPaddng=0;" & Environment.NewLine)
                strfile.Append("var TopPaddng=0;" & Environment.NewLine)
                strfile.Append("var FirstLineHorizontal=0;" & Environment.NewLine)
                strfile.Append("var MenuFramesVertical=1;" & Environment.NewLine)
                strfile.Append("var DissapearDelay=300;" & Environment.NewLine)
                strfile.Append("var TakeOverBgColor=1;" & Environment.NewLine)
                strfile.Append("var FirstLineFrame='navig';" & Environment.NewLine)
                strfile.Append("var SecLineFrame='space';" & Environment.NewLine)
                strfile.Append("var DocTargetFrame='space';" & Environment.NewLine)
                strfile.Append("var TargetLoc='';" & Environment.NewLine)
                strfile.Append("var HideTop=0;" & Environment.NewLine)
                strfile.Append("var MenuWrap=1;" & Environment.NewLine)
                strfile.Append("var RightToLeft=0;" & Environment.NewLine)
                strfile.Append("var UnfoldsOnClick=0;" & Environment.NewLine)
                strfile.Append("var WebMasterCheck=0;" & Environment.NewLine)
                strfile.Append("var ShowArrow=1;" & Environment.NewLine)
                strfile.Append("var KeepHilite=1;" & Environment.NewLine)
                strfile.Append("var tri = url + ""/images/tri.gif"";" & Environment.NewLine)
                strfile.Append("var tridown = url +  ""/images/trileft.gif"";" & Environment.NewLine)
                strfile.Append("var trileft = url + ""/images/trileft.gif"";" & Environment.NewLine)
                strfile.Append("var Arrws=[ tri,5,10,tridown,10,5,trileft,5,10];" & Environment.NewLine)
                strfile.Append(Environment.NewLine)
                strfile.Append(" function BeforeStart(){return} " & Environment.NewLine)
                strfile.Append(" function AfterBuild(){return} " & Environment.NewLine)
                strfile.Append(" function BeforeFirstOpen(){return} " & Environment.NewLine)
                strfile.Append(" function AfterCloseAll(){return} " & Environment.NewLine)
                strfile.Append(Environment.NewLine)
            End With
        End Sub
        Public Sub GetMenuInc(ByVal srname As String)
            WriteMenuIncHeder()
            Dim objconnection As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim strSQL As String = "select groupid,groupname from t_groupmst "
            Dim objcommand As New SqlCommand(strSQL, objconnection)
            Dim objDataReader As SqlDataReader
            Dim i As Integer = 0

            objconnection.Open()
            objDataReader = objcommand.ExecuteReader()

            Do While objDataReader.Read() = True
                i = i + 1
                WriteMenuIncdtl(i, objDataReader("groupid").ToString, objDataReader("groupname").ToString, srname)
            Loop

            objDataReader.Close()
            objconnection.Close()
            WriteMenuIncFooter(srname)
        End Sub
        Sub WriteMenuIncdtl(ByVal srno As Integer, ByVal groupid As String, ByVal groupname As String, ByVal srname As String)
            Dim strPath As String = strmenuincname
            Dim strmFile As StreamWriter
            strmFile = File.AppendText(strPath)
            If srno = 1 Then
                strmFile.Write("    <%if Session(""Groupid"")=" & groupid & "   then%>" & Environment.NewLine)
                strmFile.Write("        <script type='text/javascript' src='" & srname.Replace("10.195.20.20", "<%=Session(""Servername"")%>") & "/js/" & groupid & "menu.js'> </script>" & Environment.NewLine)
            Else
                strmFile.Write("    <%ElseIf Session(""Groupid"")=" & groupid & "   then%>" & Environment.NewLine)
                strmFile.Write("        <script type='text/javascript' src='" & srname.Replace("10.195.20.20", "<%=Session(""Servername"")%>") & "/js/" & groupid & "menu.js'> </script>" & Environment.NewLine)
            End If
            strmFile.Close()
        End Sub
        Sub WriteMenuIncHeder()
            Dim strPath As String = strmenuincname
            Dim strfile As FileStream
            strfile = File.Open(strPath, FileMode.Create, FileAccess.ReadWrite)
            strfile.Close()
            Dim strmFile As StreamWriter
            strmFile = File.AppendText(strPath)
            strmFile.Write("<script>" & Environment.NewLine)
            strmFile.Write("	var url = '<%=Application(""APPLICATION_PATH"")%>' ;" & Environment.NewLine)
            strmFile.Write("	var servername = location.host; " & Environment.NewLine)
            strmFile.Write("</script>" & Environment.NewLine)
            strmFile.Write("<script type='text/javascript'>function Go(){return}</script>" & Environment.NewLine)
            strmFile.Write(Environment.NewLine)
            strmFile.Close()
        End Sub
        Sub WriteMenuIncFooter(ByVal servername As String)
            Dim strPath As String = strmenuincname
            Dim strmFile As StreamWriter
            strmFile = File.AppendText(strPath)
            strmFile.Write("    <%end If%>" & Environment.NewLine)
            strmFile.Write(Environment.NewLine)
            strmFile.Write("<script type='text/javascript' src='" & servername.Replace("10.195.20.20", "<%=Session(""Servername"")%>") & "/js/menu_com.js'></script>" & Environment.NewLine)
            strmFile.Write("<noscript>Your browser does not support script</noscript>" & Environment.NewLine)
            strmFile.Close()
        End Sub
        Function GetMenuDataCSCserver(ByVal groupid As Integer) As DataSet
            Dim sqlparams(0) As SqlParameter
            sqlparams(0) = New SqlParameter("@groupid", groupid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMenuAllLocal", sqlparams)
            sqlparams = Nothing
        End Function
        Function GetMenuDataLiveserver(ByVal groupid As Integer) As DataSet
            Dim sqlparams(0) As SqlParameter
            sqlparams(0) = New SqlParameter("@groupid", groupid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMenuAll", sqlparams)
            sqlparams = Nothing
        End Function
    End Class
End Namespace

