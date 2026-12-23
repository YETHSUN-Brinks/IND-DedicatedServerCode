Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports System.IO
Imports System.Text


Namespace PropertyWizard


Partial Class PropertyWizard
    Inherits System.Web.UI.Page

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

        If Not Page.IsPostBack Then
            BindTable()
        End If

    End Sub
    Sub BindTable()
        Dim contable As SqlConnection
        Dim cmdSelect As SqlCommand

            contable = New SqlConnection("Data Source=10.195.20.250;user id=eRouting;password=eRouting;Initial catalog=ebass")
        cmdSelect = New SqlCommand("select * from sysobjects where xtype = 'U' or xtype = 'V'order by name", contable)
        contable.Open()
        cblisttable.DataSource = cmdSelect.ExecuteReader()
        cblisttable.DataBind()
        contable.Close()
    End Sub
    Sub BindColoum(ByVal colid As String)
        Dim contable As SqlConnection
        Dim cmdSelect As SqlCommand

            contable = New SqlConnection("Data Source=10.195.20.250;user id=eRouting;password=eRouting;Initial catalog=ebass")
        cmdSelect = New SqlCommand("select * from syscolumns where id = '" & colid & "'", contable)
        contable.Open()
        dblistcoloum.Dispose()
        dblistcoloum.DataSource = cmdSelect.ExecuteReader()
        dblistcoloum.DataBind()
        contable.Close()
    End Sub
    Private Sub cblisttable_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cblisttable.SelectedIndexChanged
        BindColoum(cblisttable.SelectedItem.Value)
        Me.txtgetfunction.Text = "Get" & cblisttable.SelectedItem.Text
        Me.txtcollectionname.Text = cblisttable.SelectedItem.Text
    End Sub
    Sub RegisterCollection1(ByVal UPropertyName As String, ByVal DataType As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter
        strmFile = File.AppendText(strPath)
        strmFile.Write("_" & UPropertyName & "=" & UPropertyName & Environment.NewLine)
        strmFile.Close()
    End Sub
    Sub RegisterCollection(ByVal UPropertyName As String, ByVal DataType As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter
        strmFile = File.AppendText(strPath)
        strmFile.Write(UPropertyName & Environment.NewLine)
        strmFile.Close()
    End Sub
    Sub RegisterUProperty(ByVal UPropertyName As String, ByVal DataType As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter
        strmFile = File.AppendText(strPath)
        strmFile.Write("Private _" & UPropertyName & " As " & "String" & Environment.NewLine)
        strmFile.Close()
    End Sub
    Sub RegisterUPropertyItem(ByVal UPropertyName As String, ByVal DataType As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter
        strmFile = File.AppendText(strPath)
        strmFile.Write("Public Property " & UPropertyName & "() As " & DataType & Environment.NewLine)
        strmFile.Write("        Get" & Environment.NewLine)
        strmFile.Write("            Return _" & UPropertyName & Environment.NewLine)
        strmFile.Write("        End Get" & Environment.NewLine)
        strmFile.Write("        Set(ByVal Value As String)" & Environment.NewLine)
        strmFile.Write("            _" & UPropertyName & " = Value" & Environment.NewLine)
        strmFile.Write("        End Set" & Environment.NewLine)
        strmFile.Write("End Property" & Environment.NewLine)
        strmFile.Write(Environment.NewLine)
        strmFile.Close()
    End Sub
    Function RegisterSelectedItem(ByVal lstbox As CheckBoxList) As String
        Dim item As ListItem
        For Each item In lstbox.Items
            If item.Selected = True Then
                RegisterUProperty(item.Text, "string")
            End If
        Next

        For Each item In lstbox.Items
            If item.Selected = True Then
                RegisterUPropertyItem(item.Text, "string")
            End If
        Next

        For Each item In lstbox.Items
            If item.Selected = True Then
                RegisterCollection(item.Text, "string")
            End If
        Next
        For Each item In lstbox.Items
            If item.Selected = True Then
                RegisterCollection1(item.Text, "string")
            End If
        Next
    End Function
    Public Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        RegisterSelectedItem(dblistcoloum)
    End Sub
    Function CheckItems(ByVal lstbox As CheckBoxList) As String
        Dim item As ListItem
        For Each item In lstbox.Items
            item.Selected = True
        Next
    End Function
    Function UnCheckItems(ByVal lstbox As CheckBoxList) As String
        Dim item As ListItem
        For Each item In lstbox.Items
            item.Selected = False
        Next
    End Function
    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckItems(dblistcoloum)
        Else
            UnCheckItems(dblistcoloum)
        End If
    End Sub
    Function CountSelectedValue(ByVal lstbox As CheckBoxList) As String
        Dim item As ListItem
        Dim icount As Integer = 0
        For Each item In lstbox.Items
            If item.Selected = True Then
                icount = icount + 1
            End If
        Next
        Return icount
    End Function
    Sub CreateFun(ByVal SelectedValue As String, ByVal lstbox As CheckBoxList, ByVal SPName As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter
        Dim sql As String = ") = New SqlParameter(""@"
        Dim retval As String = ") New SqlParameter(""@RetValue"", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)"
        Dim comma As String = """, "
        Dim execscalar As String = "ObjDa.ExecuteScalar(ConfigurationSettings.AppSettings(""connectionString""), CommandType.StoredProcedure," & """" & SPName & """" & " , sqlParams)"

        strmFile = File.AppendText(strPath)
        strmFile.Write("Public Function Save() As Integer" & Environment.NewLine)
        strmFile.Write("    Dim ObjDa As New BrinksArya.DataAccessLayer.SqlHelper " & Environment.NewLine)
        strmFile.Write("    Dim sqlParams(" & SelectedValue & ") As SqlParameter " & Environment.NewLine)
        strmFile.Write("    Dim RetValue As Integer " & Environment.NewLine)

        Dim item As ListItem
        Dim icount As Integer = 0
        For Each item In lstbox.Items
            If item.Selected = True Then
                strmFile.Write("    sqlParams(" & icount & sql & item.Text.ToUpper & comma & item.Text & ")" & Environment.NewLine)
                icount = icount + 1
            End If
        Next
        strmFile.Write("    sqlParams(" & SelectedValue & retval & Environment.NewLine)
        strmFile.Write("    " & execscalar & Environment.NewLine)
        strmFile.Write("    RetValue = sqlParams(" & SelectedValue & ").Value" & Environment.NewLine)
        strmFile.Write("    ObjDa = Nothing" & Environment.NewLine)
        strmFile.Write("    sqlParams = Nothing" & Environment.NewLine)
        strmFile.Write("    Return RetValue" & Environment.NewLine)
        strmFile.Write("End Function 'Save " & Environment.NewLine)
        strmFile.Write(Environment.NewLine)
        strmFile.Close()
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        CreateFun(CountSelectedValue(dblistcoloum), dblistcoloum, "SpSave")
    End Sub
    Sub CreateGetFunction(ByVal lstbox As CheckBoxList, ByVal GetFunctionName As String, ByVal ColloectionName As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter

        strmFile = File.AppendText(strPath)
        strmFile.Write("Public Function " & "Get" & GetFunctionName & " (ByVal isPopulated As Boolean) As " & ColloectionName & "Colloection " & Environment.NewLine)
        strmFile.Write("    Dim SqlQuery As String = ""Select ")

        Dim item As ListItem
        For Each item In lstbox.Items
            If item.Selected = True Then
                strmFile.Write(item.Text & ",")
            End If
        Next

        strmFile.Write(" from " & GetFunctionName & " & WhereClause & OrderBy " & Environment.NewLine)
        strmFile.Write("    Return " & "Fill" & ColloectionName & "(GetDataReader(SqlQuery), isPopulated)" & Environment.NewLine)
        strmFile.Write("End Function" & Environment.NewLine & Environment.NewLine & Environment.NewLine)

        strmFile.Write("Private Function GetDataReader(ByVal Query As String) As SqlDataReader" & Environment.NewLine)
        strmFile.Write("    Dim ObjData As New BrinksArya.DataAccessLayer.SqlHelper" & Environment.NewLine)
        strmFile.Write("    Return ObjData.ExecuteReader(ConfigurationSettings.AppSettings(""connectionString""), CommandType.Text, Query) " & Environment.NewLine)
        strmFile.Write("End Function " & Environment.NewLine)
        strmFile.Write(Environment.NewLine)
        strmFile.Close()
    End Sub
    Sub CreateFillFunction(ByVal lstbox As CheckBoxList, ByVal GetFunctionName As String, ByVal ColloectionName As String)
        Dim strPath As String = "c:\prem\atm.vb"
        Dim strmFile As StreamWriter

        strmFile = File.AppendText(strPath)
        strmFile.Write("Public Function " & "Fill" & GetFunctionName & " (ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As " & ColloectionName & "Colloection " & Environment.NewLine)
        strmFile.Write("    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections." & ColloectionName & "Colloection " & Environment.NewLine)
        strmFile.Write("    Dim fNextResult As Boolean = True " & Environment.NewLine)
        strmFile.Write("    If Ispopulated Then itmList.Add(New " & ColloectionName & "(")

        Dim item As ListItem
        For Each item In lstbox.Items
            If item.Selected = True Then
                strmFile.Write("Nothing,")
            End If
        Next

        strmFile.Write("))" & Environment.NewLine)
        strmFile.Write("    Do Until Not fNextResult" & Environment.NewLine)
        strmFile.Write("        Do While DataReader.Read" & Environment.NewLine)
        strmFile.Write("            itmList.Add(New " & ColloectionName & "(")

        Dim item1 As ListItem
        For Each item1 In lstbox.Items
            If item1.Selected = True Then
                strmFile.Write("DataReader(""" & item1.Text & """), ")
            End If
        Next

        strmFile.Write("))" & Environment.NewLine)
        strmFile.Write("        Loop" & Environment.NewLine)
        strmFile.Write("        fNextResult = DataReader.NextResult" & Environment.NewLine)
        strmFile.Write("    Loop" & Environment.NewLine)
        strmFile.Write("    DataReader.Close()" & Environment.NewLine)
        strmFile.Write("    DataReader = Nothing" & Environment.NewLine)
        strmFile.Write("    Return itmList" & Environment.NewLine)
        strmFile.Write("    itmList = Nothing" & Environment.NewLine)
        strmFile.Write("End Function " & Environment.NewLine)
        strmFile.Write(Environment.NewLine)
        strmFile.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        CreateGetFunction(dblistcoloum, txtcollectionname.Text, txtcollectionname.Text)
        CreateFillFunction(dblistcoloum, txtcollectionname.Text, txtcollectionname.Text)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click

    End Sub
End Class

End Namespace
