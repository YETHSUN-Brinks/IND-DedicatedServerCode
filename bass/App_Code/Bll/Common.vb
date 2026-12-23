'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/08/2005
'Modified By    : VishalSingh
'Modified On    : 09/08/2005
'Copyright      : Brinks Arya India Pvt. Ltd.
'Path           : /bll/Common.vb
'Version        : 1.0
'Description    : This file performs the common funcitons
'02/19/2004     : 
'               1.Commented the Code which regisrters the error to event Log

'*******************************************************************
Imports System
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.IO
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Common
        Inherits System.ComponentModel.Component

        Private _rundate As DateTime
        Public Property RunDate As DateTime
            Get
                Return _rundate
            End Get
            Set(ByVal value As DateTime)
                _rundate = value
            End Set
        End Property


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

#Region "  This function retrieves control's value  "
        '<Summary>
        ' This function return the control value
        '<Summary>
        Public Function GetControlValue(ByVal c As Control) As String
            'For a TextBox
            If TypeOf c Is TextBox Then
                Return CType(c, TextBox).Text.ToString
                'For a Dropdown List box
            ElseIf TypeOf c Is DropDownList Then
                Return CType(c, DropDownList).SelectedItem.Value.ToString
                'For a List box
            ElseIf TypeOf c Is ListBox Then
                Dim objItem As ListItem
                Dim StrBuilder As StringBuilder = New StringBuilder
                StrBuilder.Append("")
                For Each objItem In CType(c, ListBox).Items
                    If objItem.Selected Then
                        If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
                    End If
                Next
                Return StrBuilder.ToString
                'For a CheckBox
            ElseIf TypeOf c Is CheckBox Then
                'For a checkbox 
                Return CType(c, CheckBox).Checked
            ElseIf TypeOf c Is CheckBoxList Then
                'For checkbox list
                Dim objItem As ListItem
                Dim StrBuilder As StringBuilder = New StringBuilder
                StrBuilder.Append("")
                For Each objItem In CType(c, CheckBoxList).Items
                    If objItem.Selected Then
                        If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
                    End If
                Next
                Return StrBuilder.ToString
                'Return CType(c, CheckBoxList).SelectedItem.Value
            ElseIf TypeOf c Is RadioButton Then
                'For a radiobutton
            ElseIf TypeOf c Is CheckBoxList Then
                Return CType(c, RadioButton).Checked
                'For a Radio Button List
            ElseIf TypeOf c Is RadioButtonList Then
                Return CType(c, RadioButtonList).SelectedItem.Value
                'For a Label
            ElseIf TypeOf c Is Label Then
                Return CType(c, Label).Text.ToString
            End If
        End Function
        Public Function GetControlTextValue(ByVal c As Control) As String
            'For a TextBox
            If TypeOf c Is TextBox Then
                Return CType(c, TextBox).Text.ToString
                'For a Dropdown List box
            ElseIf TypeOf c Is DropDownList Then
                Return CType(c, DropDownList).SelectedItem.Value.ToString
                'For a List box
            ElseIf TypeOf c Is ListBox Then
                Dim objItem As ListItem
                Dim StrBuilder As StringBuilder = New StringBuilder
                StrBuilder.Append("")
                For Each objItem In CType(c, ListBox).Items
                    If objItem.Selected Then
                        If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Text.Trim)
                    End If
                Next
                Return StrBuilder.ToString
                'For a CheckBox
            ElseIf TypeOf c Is CheckBox Then
                'For a checkbox 
                Return CType(c, CheckBox).Checked
            ElseIf TypeOf c Is CheckBoxList Then
                'For checkbox list
                Dim objItem As ListItem
                Dim StrBuilder As StringBuilder = New StringBuilder
                StrBuilder.Append("")
                For Each objItem In CType(c, CheckBoxList).Items
                    If objItem.Selected Then
                        If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + "'" & objItem.Text.Trim & "'") Else StrBuilder.Append("'" & objItem.Text.Trim & "'")
                    End If
                Next
                Return StrBuilder.ToString
                'Return CType(c, CheckBoxList).SelectedItem.Value
            ElseIf TypeOf c Is RadioButton Then
                'For a radiobutton
            ElseIf TypeOf c Is CheckBoxList Then
                Return CType(c, RadioButton).Checked
                'For a Radio Button List
            ElseIf TypeOf c Is RadioButtonList Then
                Return CType(c, RadioButtonList).SelectedItem.Text.Trim
                'For a Label
            ElseIf TypeOf c Is Label Then
                Return CType(c, Label).Text.ToString
            End If
        End Function


        Public Function GetControlValue(ByVal c As Control, ByVal Position As Integer) As String
            If TypeOf c Is TextBox Then
                Return CType(c, TextBox).Text.ToString
            ElseIf TypeOf c Is DropDownList Then
                Return CType(c, DropDownList).SelectedItem.Value.ToString
            ElseIf TypeOf c Is ListBox Then
                Dim objItem As ListItem
                Dim StrBuilder As StringBuilder = New StringBuilder
                StrBuilder.Append("")
                For Each objItem In CType(c, ListBox).Items
                    If objItem.Selected Then
                        If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
                    End If
                Next
                Return StrBuilder.ToString
            ElseIf TypeOf c Is CheckBox Then
            ElseIf TypeOf c Is RadioButton Then
            ElseIf TypeOf c Is CheckBoxList Then
            ElseIf TypeOf c Is RadioButtonList Then
            End If
        End Function
#End Region

#Region " This function sets focus on control "
        '<Summary>
        '  This function will set focus to control.  
        '</Summary>
        Public Function setFocus(ByVal ControlName As String) As String
            Dim strBuilder As StringBuilder = New StringBuilder
            strBuilder.Append("<script language='javascript'>")
            strBuilder.Append("function setFocus(){")
            strBuilder.Append("document.getElementById('" + ControlName + "').focus();}")
            strBuilder.Append("window.onload=setFocus;")
            strBuilder.Append("</script>")
            Return strBuilder.ToString
        End Function

#End Region

#Region " SelectItemInListBox selected the values in the List Box "
        Public Sub SelectItemInListBox(ByVal lstBox As ListBox, ByVal value As String)
            If Not value.Trim.CompareTo("") = -1 Then
                If Not value.IndexOf(",") = -1 Then
                    Dim ValArray() = value.Split(",")
                    Dim pos As Integer
                    'For pos = ValArray.Length.MinValue To ValArray.Length.MaxValue
                    For pos = Integer.MinValue To Integer.MaxValue
                        lstBox.Items.FindByValue(ValArray(pos)).Selected = True
                    Next
                Else
                    lstBox.Items.FindByValue(value).Selected = True
                End If
            End If
        End Sub
#End Region

        Public Sub SelectItemInCheckBoxList(ByVal lstBox As CheckBoxList, ByVal value As String)
            If Not value.Trim.CompareTo("") = -1 Then
                If Not value.IndexOf(",") = -1 Then
                    Dim ValArray() = value.Split(",")
                    Dim pos As Integer
                    'For pos = ValArray.Length.MinValue To ValArray.Length.MaxValue 
                    For pos = 0 To ValArray.Length - 1
                        If Not lstBox.Items.FindByValue(ValArray(pos)) Is Nothing Then
                            lstBox.Items.FindByValue(ValArray(pos)).Selected = True
                        End If
                    Next
                Else
                    lstBox.Items.FindByValue(value).Selected = True
                End If
            End If
        End Sub

        Public Function getArchiveYearForDBConnection(ByVal ConnectionString As String) As String
            Dim str As String
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString)

            Try

                Try
                    Dim sqlCommand As SqlCommand = New SqlCommand() With {
                .Connection = sqlConnection,
                .CommandType = CommandType.StoredProcedure,
                .CommandText = "usp_GetDataArchiveYear"
            }
                    sqlCommand.Parameters.AddWithValue("@selectedDate", RunDate)
                    Dim sqlParameter As SqlParameter = New SqlParameter() With {
                .ParameterName = "@Year",
                .SqlDbType = SqlDbType.VarChar,
                .Direction = ParameterDirection.Output,
                .Size = 10
            }
                    sqlCommand.Parameters.Add(sqlParameter)
                    sqlConnection.Open()
                    sqlCommand.ExecuteNonQuery()
                    str = sqlParameter.Value.ToString()
                Catch exception As Exception
                    Throw exception
                End Try

            Finally
                sqlConnection.Close()
            End Try

            Return str
        End Function

#Region " Getting Selected Listbox Values "
        '************************************************
        '
        '   GetSelectedLocation returns the selected location for permission
        '
        '************************************************
        Public Function GetSelectedValue(ByVal lstbox As ListBox) As String
            Dim item As ListItem
            Dim StrBuilder As New StringBuilder
            For Each item In lstbox.Items
                If item.Selected = True Then
                    'If StrBuilder.Length = 0 Then StrBuilder.Append(item.Value) Else StrBuilder.Append("," & item.Value)
                End If
            Next
            Return StrBuilder.ToString
        End Function
#End Region

#Region " Common functions"

        '***************************************************************************
        'StringHandler(ByVal StrValue As String) function checks for single quote and 
        'script tag and return the value
        '***************************************************************************
        Public Function StringHandler(ByVal StrValue As String) As String
            Return SingleQuoteHandler(ScriptTagHandler(StrValue))
        End Function 'StringHandler

        '*************************************************************************
        'SingleQuoteHandler(ByVal StrValue As String) function checks for single quote
        'in the string and replace it with double quotes and return the value
        '*************************************************************************
        Private Function SingleQuoteHandler(ByVal StrValue As String) As String
            If Not StrValue Is Nothing Then
                Return Replace(StrValue, SINGLEQUOTE, DOOUBLEQUOTE, 1, -1, CompareMethod.Text)
            Else
                Return String.Empty
            End If
        End Function 'SingleQuoteHandler

        '*************************************************************************
        'ScriptTagHandler(ByVal StrValue As String) function checks for Script tag
        'in the string and replace it with Empty character and return the value
        '*************************************************************************
        Private Function ScriptTagHandler(ByVal StrValue As String) As String
            If Not StrValue Is Nothing Then
                Return Replace(Replace(StrValue, SCRIPT_OPEN_TAG, EMPTY, 1, -1, CompareMethod.Text), SCRIPT_CLOSE_TAG, EMPTY, 1, -1, CompareMethod.Text)
            Else
                Return String.Empty
            End If
        End Function 'ScriptTagHandler


        '**********************************************************
        'ValidateControl() validates the controls 
        'and return the boolean value.
        '**********************************************************
        Public Function ValidateControl(ByVal Validators As ValidatorCollection) As Boolean
            Dim IsValid As Boolean = True
            Dim GetEnum As IEnumerator = Validators.GetEnumerator

            'This Loop validates all the validator control on the page
            While GetEnum.MoveNext
                Dim rfv As RequiredFieldValidator
                Dim rv As RangeValidator
                If TypeOf GetEnum.Current Is RequiredFieldValidator Then
                    rfv = CType(GetEnum.Current, RequiredFieldValidator)
                    rfv.Validate()
                    If Not rfv.IsValid Then
                        IsValid = False
                        Exit While
                    End If
                ElseIf TypeOf GetEnum.Current Is RangeValidator Then
                    rv = CType(GetEnum.Current, RangeValidator)
                    rv.Validate()
                    If Not rv.IsValid Then
                        IsValid = False
                        Exit While
                    End If
                End If
            End While
            Return IsValid
        End Function 'ValidateControl

        Public Function GetBitValue(ByVal BooleanValue As Boolean) As Integer
            If BooleanValue Then Return 1 Else Return 0
        End Function 'GetBitValue

        Public Function GetConnectionString(ByVal UserId As String, ByVal Password As String) As SqlDataReader
            'Return ConfigurationManager.AppSettings("connectionString") '"Data Source=" & ConfigurationManager.AppSettings("connectionString") & ";user id=" & UserId & ";password=" & Password & ";Initial catalog=" & ConfigurationManager.AppSettings("db")
            'Return "Data Source=dotnet-server;user id=" & UserId & ";password=" & Password & ";Initial catalog=hmc2"
            'Return "Data Source=netwin2000;user id=" & UserId & ";password=" & Password & ";Initial catalog=HMC2"
            Dim projectid As Integer = ConfigurationManager.AppSettings("ProjectID")

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), "SP_AuthenticateUser", UserId, Password, projectid)

        End Function 'GetConnectionString
        Public Function checkGADAccess(ByVal UserId As String) As SqlDataReader
            'Return ConfigurationManager.AppSettings("connectionString") '"Data Source=" & ConfigurationManager.AppSettings("connectionString") & ";user id=" & UserId & ";password=" & Password & ";Initial catalog=" & ConfigurationManager.AppSettings("db")
            'Return "Data Source=dotnet-server;user id=" & UserId & ";password=" & Password & ";Initial catalog=hmc2"
            'Return "Data Source=netwin2000;user id=" & UserId & ";password=" & Password & ";Initial catalog=HMC2"
            Dim projectid As Integer = ConfigurationManager.AppSettings("ProjectID")

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), "SP_CheckGADUser", UserId, projectid)

        End Function 'checkGADAccess
        Public Function getBranchID(ByVal username As String) As SqlDataReader
            Dim ds As New DataSet
            'Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/EmpStatus.xml"
            Dim query As String
            'If File.Exists(path) Then
            'ds.Parameters.Add("@Name", OleDbType.VarChar).value = "SLaks"

            query = " select branchid from T_usermst where isapplicationuser = 1 and username='" & username & "'"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function 'getBranchID

        Public Sub RegisterError(ByVal Errors As Exception, ByVal Path As String)
            'Dim excUnhandled As Exception = Server.GetLastError
            Dim exclast As Exception = Errors.InnerException
            Dim ErrMessage As String = "URL: http://localhost" & Path & ControlChars.CrLf & _
                                        "MESSAGE: " & Errors.Message & ControlChars.CrLf & _
                                        "STACK TRACE: :" & Errors.StackTrace

            '' If necessary create the event log
            'If (Not Diagnostics.EventLog.SourceExists(PROEJCT_SOURCE)) Then
            '    Diagnostics.EventLog.CreateEventSource(PROEJCT_SOURCE, PROEJCT_SOURCE)
            'End If

            'Insert the details into the log
            'Dim log As New Diagnostics.EventLog()
            'log.Source = PROEJCT_SOURCE
            'log.WriteEntry(ErrMessage, Diagnostics.EventLogEntryType.Error)
        End Sub

        Public Function GetListValue(ByVal TypeValue As Integer, ByVal ExpValue As Integer) As Integer
            Return (TypeValue And ExpValue)
        End Function 'GetListValue

        Public Function IsSelected(ByVal TypeValue As Integer, ByVal ExpValue As Integer) As Byte
            'If ((TypeValue And ExpValue) / ExpValue) = 1 Then Return True Else Return False
            Return ((TypeValue And ExpValue) / ExpValue)
        End Function 'IsSelected
        '*************************************************************************
        'getBritishFormatDate() converts US Format (mm/dd/yyyy) date into British (dd/mm/yyyy) Format date 
        '*************************************************************************
        Public Overloads Function getBritishFormatDate(ByVal selectedDate As Date) As String
            Return GetTwoDigitNumber(selectedDate.Day) & "/" & GetTwoDigitNumber(selectedDate.Month) & "/" & selectedDate.Year
        End Function 'getBritishFormatDate


        '*************************************************************************
        'GetUSFormatDate() converts BritishFormat (dd/mm/yyyy) date into US (mm/dd/yyyy) Format date 
        '*************************************************************************
        Public Overloads Function GetUSFormatDate(ByVal Britishdate As String) As Date
            Dim dateAr() As String = Split(Britishdate, "/")
            Return dateAr(1) & "/" & dateAr(0) & "/" & dateAr(2)
        End Function 'GetUSFormatDate

        Private Function GetTwoDigitNumber(ByVal Num As Integer) As String
            If Num < 10 Then Return "0" + CStr(Num) Else Return CStr(Num)
        End Function

        Public Sub getHours(ByVal ddlhrs As DropDownList)
            ddlhrs.Items.Add(New ListItem("--Hours--"))
            ddlhrs.Items.Add(New ListItem(1))
            ddlhrs.Items.Add(2)
            ddlhrs.Items.Add(3)
            ddlhrs.Items.Add(4)
            ddlhrs.Items.Add(5)
            ddlhrs.Items.Add(6)
            ddlhrs.Items.Add(7)
            ddlhrs.Items.Add(8)
            ddlhrs.Items.Add(9)
            ddlhrs.Items.Add(10)
            ddlhrs.Items.Add(11)
            ddlhrs.Items.Add(12)
            ddlhrs.Items.Add(13)
            ddlhrs.Items.Add(14)
            ddlhrs.Items.Add(15)
            ddlhrs.Items.Add(16)
            ddlhrs.Items.Add(17)
            ddlhrs.Items.Add(18)
            ddlhrs.Items.Add(19)
            ddlhrs.Items.Add(20)
            ddlhrs.Items.Add(21)
            ddlhrs.Items.Add(22)
            ddlhrs.Items.Add(23)
            ddlhrs.Items.Add(24)
        End Sub
        Public Sub getMinutes(ByVal ddlminutes As DropDownList)
            ddlminutes.Items.Add(New ListItem("--Minutes--"))
            ddlminutes.Items.Add(1)
            ddlminutes.Items.Add(2)
            ddlminutes.Items.Add(3)
            ddlminutes.Items.Add(4)
            ddlminutes.Items.Add(5)
            ddlminutes.Items.Add(6)
            ddlminutes.Items.Add(7)
            ddlminutes.Items.Add(8)
            ddlminutes.Items.Add(9)
            ddlminutes.Items.Add(10)
            ddlminutes.Items.Add(11)
            ddlminutes.Items.Add(12)
            ddlminutes.Items.Add(13)
            ddlminutes.Items.Add(14)
            ddlminutes.Items.Add(15)
            ddlminutes.Items.Add(16)
            ddlminutes.Items.Add(17)
            ddlminutes.Items.Add(18)
            ddlminutes.Items.Add(19)
            ddlminutes.Items.Add(20)
            ddlminutes.Items.Add(21)
            ddlminutes.Items.Add(22)
            ddlminutes.Items.Add(23)
            ddlminutes.Items.Add(24)
            ddlminutes.Items.Add(25)
            ddlminutes.Items.Add(26)
            ddlminutes.Items.Add(27)
            ddlminutes.Items.Add(28)
            ddlminutes.Items.Add(29)
            ddlminutes.Items.Add(30)
            ddlminutes.Items.Add(31)
            ddlminutes.Items.Add(32)
            ddlminutes.Items.Add(33)
            ddlminutes.Items.Add(34)
            ddlminutes.Items.Add(35)
            ddlminutes.Items.Add(36)
            ddlminutes.Items.Add(37)
            ddlminutes.Items.Add(38)
            ddlminutes.Items.Add(39)
            ddlminutes.Items.Add(40)
            ddlminutes.Items.Add(41)
            ddlminutes.Items.Add(42)
            ddlminutes.Items.Add(43)
            ddlminutes.Items.Add(44)
            ddlminutes.Items.Add(45)
            ddlminutes.Items.Add(46)
            ddlminutes.Items.Add(47)
            ddlminutes.Items.Add(48)
            ddlminutes.Items.Add(49)
            ddlminutes.Items.Add(50)
            ddlminutes.Items.Add(51)
            ddlminutes.Items.Add(52)
            ddlminutes.Items.Add(53)
            ddlminutes.Items.Add(54)
            ddlminutes.Items.Add(55)
            ddlminutes.Items.Add(56)
            ddlminutes.Items.Add(57)
            ddlminutes.Items.Add(58)
            ddlminutes.Items.Add(59)
            ddlminutes.Items.Add(60)

        End Sub

        Public Sub GetMonth(ByVal ddlControl As DropDownList)
            ddlControl.Items.Add(New ListItem("--Select--", 0))
            ddlControl.Items.Add(New ListItem("JANAURY", 1))
            ddlControl.Items.Add(New ListItem("FEBRAURY", 2))
            ddlControl.Items.Add(New ListItem("MARCH", 3))
            ddlControl.Items.Add(New ListItem("APRIL", 4))
            ddlControl.Items.Add(New ListItem("MAY", 5))
            ddlControl.Items.Add(New ListItem("JUNE", 6))
            ddlControl.Items.Add(New ListItem("JULY", 7))
            ddlControl.Items.Add(New ListItem("AUGUST", 8))
            ddlControl.Items.Add(New ListItem("SEPTEMBER", 9))
            ddlControl.Items.Add(New ListItem("OCTOBER", 10))
            ddlControl.Items.Add(New ListItem("NOVEMBER", 11))
            ddlControl.Items.Add(New ListItem("DECEMBER", 12))

        End Sub

        Public Sub GetYear(ByVal ddlControl As DropDownList)
            Dim i As Integer
            ddlControl.Items.Add(New ListItem("--Select--", 0))
            For i = Today.Year To Today.Year - 5 Step -1
                ddlControl.Items.Add(New ListItem(i))
            Next
        End Sub 'GetYear



#End Region

#Region "Data Function"
        Public Function GetException(ByVal ExceptionId As Integer, ByVal ConnectionString As String) As String

            Dim ErrMsg As String = ""
            Dim ObjDR As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConnectionString, CommandType.Text, "select * from v_exceptioncode where exceptioncodeid=" & ExceptionId)
            If ObjDR.Read Then
                ErrMsg = ObjDR("ExceptionCodeID").ToString & "," & ObjDR("Name").ToString & "," & PROEJCT_SOURCE
            End If
            ObjDR.Close()
            ObjDR = Nothing

            Return ErrMsg
        End Function 'GetException
#End Region

        Public Enum AOCUnit
            Percent = 0
            Fixed = 1
        End Enum

        Public Enum useflag
            InUse = 0
            NotUse = 1
        End Enum

        Public Enum flag
            consolidated = 0
            services = 1
        End Enum

        Public Sub UpdateAllXml()
            Call UpdateXml()
            Call UpdateEMPXml()
            Call UpdateEMPApproveXml()
            Call UpdateLockOpenXml()
            Call UpdateLockCloseXml()
            Call UpdateLockReasignXml()
            Call UpdateLockNotCloseXml()
        End Sub


        Public Sub UpdateStopXml()
            ' SetDirectoryToNormal("BaXml")
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/StopStatus.xml"
            If File.Exists(path) Then
                Dim sqlParams(4) As SqlParameter
                sqlParams(0) = New SqlParameter("@TakeOver", ConfigurationManager.AppSettings("StopTO"))
                sqlParams(1) = New SqlParameter("@HandOver", ConfigurationManager.AppSettings("StopHOrequest"))
                sqlParams(2) = New SqlParameter("@StopActive", ConfigurationManager.AppSettings("StopActive"))
                sqlParams(3) = New SqlParameter("@TakeOverReject", ConfigurationManager.AppSettings("StopRejectTO"))
                sqlParams(4) = New SqlParameter("@HandOverReject", ConfigurationManager.AppSettings("StopRejectHO"))
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_StopStatusBar", sqlParams)
                ds.WriteXml(path)
            End If
        End Sub

        Public Sub UpdateXml()
            ' SetDirectoryToNormal("BaXml")

            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmStatus.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from v_atmstatusbar"
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)
            End If
        End Sub
        Public Sub UpdateEMPXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/EmpStatus.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_EmpRejStatus"
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)
            End If
        End Sub
        Public Sub UpdateEMPApproveXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/EmpApprove.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_EmpApproveStatus"
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)
            End If
        End Sub
        'Public Sub UpdateLockOpenXml()
        '    ' SetDirectoryToNormal("BaXml")

        '    Dim ds As New DataSet
        '    Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockOpen.xml"
        '    Dim query As String
        '    If File.Exists(path) Then
        '        query = " select * from V_LockOpenStatus "
        '        'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
        '        'query = " select * from V_AtmAllStatusR "
        '        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
        '        ds.WriteXml(path)

        '    End If
        'End Sub
        Public Sub UpdateLockOpenXml()
            ' SetDirectoryToNormal("BaXml")

            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockOpen.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_LockOpenStatusForPending "
                'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
                'query = " select * from V_AtmAllStatusR "
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)

            End If
        End Sub

        Public Function GetOpenLockCount() As String
            ' SetDirectoryToNormal("BaXml")
            Dim ds As DataSet
            Dim query As String
            query = " select COUNT(1) from T_OTCSNG with(nolock) where transactioncode in (15,1) and transactiondate=CAST(MONTH(GETDATE()) AS varchar(5)) + '/' + CAST(DAY(GETDATE()) AS varchar(5)) + '/' + CAST(YEAR(GETDATE()) AS varchar(5))"
            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function


        Public Function GetErrorOpenLockCount() As String
            Dim ds As DataSet
            Dim query As String
            query = "  select COUNT(1) from T_OTCErrorLog  " & _
                   " where  transactioncode=15 and T_OTCErrorLog.transactiondate=CAST(MONTH(GETDATE()) AS varchar(5)) + '/' + CAST(DAY(GETDATE()) AS varchar(5)) + '/' + CAST(YEAR(GETDATE()) AS varchar(5))"

            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function
      
 Public Function GetOpenLockCountPerto() As String
            ' SetDirectoryToNormal("BaXml")
            Dim ds As DataSet
            Dim query As String
            query = " select COUNT(1) from T_OTCPERTO with(nolock) where transactiondate=CAST(MONTH(GETDATE()) AS varchar(5)) + '/' + CAST(DAY(GETDATE()) AS varchar(5)) + '/' + CAST(YEAR(GETDATE()) AS varchar(5))   and requested is null"
            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function
        Public Function GetErrorOpenLockCountPerto() As String
            Dim ds As DataSet
            Dim query As String
            query = "  select COUNT(1) from T_Erro_PertoRequest  " &
                   " where  OperationCode='OP'  and convert(varchar(10), RequestDate,100)=  convert(varchar(10),Getdate(),100) and 1 = 2"

            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function
        Public Function GetErrorOpenLockCountPertodata(ByVal WhereClause As String) As DataTable
            Dim ds As DataSet
            Dim query As String
            query = " select * from T_Erro_PertoRequest  " &
                   " where 1 = 2 and OperationCode='OP'  and convert(varchar(10), RequestDate,100)=  convert(varchar(10),Getdate(),100)" & WhereClause


            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0)
        End Function

        Public Sub UpdateLockCloseXml()
            ' SetDirectoryToNormal("BaXml")

            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockClose.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_LockCloseStatus "
                'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
                'query = " select * from V_AtmAllStatusR "
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)

            End If
        End Sub
        Public Sub UpdateLockNotCloseXml()
            ' SetDirectoryToNormal("BaXml")

            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockNotClose.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_LockNotCloseStatus "
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)

            End If
        End Sub
        Public Sub UpdateLockReasignXml()
            ' SetDirectoryToNormal("BaXml")

            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockReasign.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_LockReasignStatus "
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                ds.WriteXml(path)

            End If
        End Sub
        Private Sub SetDirectoryToNormal(ByVal DicName As String)
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & DicName
            Dim lngDirSize As Long = 0
            Dim objDirInfo As DirectoryInfo = New DirectoryInfo(path)
            Dim arrChildFiles As Array = objDirInfo.GetFiles()
            Dim objChildFile As FileInfo
            For Each objChildFile In arrChildFiles
                File.SetAttributes(objChildFile.FullName, FileAttributes.Normal)
            Next
        End Sub
        Public Function Duration(ByVal TotalSeconds As Long, ByVal UpFormat As Integer) As String
            ' Format = 0, 1, 2
            ' This determines the format of the time to be returned
            ' Type 0: 1d 4h 15m 47s
            ' Type 1: 1 day, 4:15:47
            ' Type 2: 1 day 4hrs 15mins 47secs
            ' Type else: Defaults to type 0
            Dim Seconds
            Dim Minutes
            Dim Hours
            Dim Days
            Dim DayString As String
            Dim HourString As String
            Dim MinuteString As String
            Dim SecondString As String

            Seconds = Int(TotalSeconds Mod 60)
            Minutes = Int(TotalSeconds \ 60 Mod 60)
            Hours = Int(TotalSeconds \ 3600 Mod 24)
            Days = Int(TotalSeconds \ 3600 \ 24)

            Select Case UpFormat
                Case 0
                    DayString = "d "
                    HourString = "h "
                    MinuteString = "m "
                    SecondString = "s"
                Case 1
                    If Days = 1 Then DayString = " day, " _
                    Else  : DayString = " days, "
                    HourString = ":"
                    MinuteString = ":"
                    SecondString = ""
                Case 2
                    If Days = 1 Then DayString = " day " _
                    Else  : DayString = " days, "
                    If Hours = 1 Then HourString = "hr " _
                    Else  : HourString = "hrs "
                    If Minutes = 1 Then MinuteString = "min " _
                    Else  : MinuteString = "mins "
                    If Seconds = 1 Then SecondString = "sec " _
                    Else  : SecondString = "secs"
                Case Else
                    DayString = "d "
                    HourString = "h "
                    MinuteString = "m "
                    SecondString = "s"
            End Select

            Select Case Days
                Case 0
                    Duration = Format(Hours, "0") & HourString & _
                          Format(Minutes, "00") & MinuteString & _
                           Format(Seconds, "00") & SecondString
                Case Else
                    Duration = Days & DayString & _
                        Format(Hours, "0") & HourString & Format _
                        (Minutes, "00") & MinuteString & _
                         Format(Seconds, "00") & SecondString
            End Select

        End Function
        'created by chetan on 30-May-2007
        Public Sub UpdateTerminateEMPApproveXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/TerminateEmpApprove.xml"
            Dim query As String
            If File.Exists(path) Then
                query = " select * from V_EmpTerminateApproveStatus"
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                'ds.WriteXml(path)
            End If
        End Sub
        Public Sub UpdateXml(ByVal XmlFileName As String, ByVal ViewName As String)
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & XmlFileName
            Dim query As String
            If File.Exists(path) Then
                query = " select * from " & ViewName
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
                'ds.WriteXml(path)
            End If
        End Sub

        Public Function GetPermission(ByVal pagename As String, ByVal GroupID As Integer) As Long
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Long
            sqlParams(0) = New SqlParameter(("@PageName"), pagename)
            sqlParams(1) = New SqlParameter(("@groupid"), GroupID)
            sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
            sqlParams(2).Direction = ParameterDirection.Output
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function
#Region "Current Server Time"
        Public Function gettime(ByVal mydate As DateTime) As String
            Return Format(mydate, "HH:mm")
        End Function

#End Region

#Region "Update Xml Master Folder"


        Public Sub UpdateAtmForXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "XMLMASTERS/Atm.xml"
            Dim Sql As String = "select atmid,bankid,atmnumber,branchid,routeid,atmsiteid,atmsite from V_GetAtmForXML"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            ds.Tables(0).WriteXml(path)
        End Sub

        Public Sub UpdateAtmSiteForXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "XMLMASTERS/AtmSite.xml"
            Dim Sql As String = "select branchid,atmsiteid,atmsite from V_GetAtmSiteForXML"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            ds.Tables(0).WriteXml(path)
        End Sub
        Public Sub UpdateBillToCustomerForXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "XMLMASTERS/BillToCustomer.xml"
            Dim Sql As String = "select billtocustomerid,billtocustomer from V_GetBillToCustomerForXML"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            ds.Tables(0).WriteXml(path)
        End Sub
        Public Sub UpdateCustomerForXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "XMLMASTERS/Customer.xml"
            Dim Sql As String = "select customerid,customername,billtocustomerid,branchid from V_GetCustomerForXML"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            ds.Tables(0).WriteXml(path)
        End Sub
        Public Sub UpdateStopForXml()
            Dim ds As New DataSet
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "XMLMASTERS/Stop.xml"
            Dim Sql As String = "select stopid,branchid,customerid,routeid,stopdesc,stopname,srvicetypeid,atmsiteid from V_GetStopForXML"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            ds.Tables(0).WriteXml(path)
        End Sub

#End Region

#Region "For Dynamic Report"

        Public ReadOnly ONLY_NUMBER As String = "javascript:if(((event.keyCode < 48) ||(event.keyCode > 57)) && (event.keyCode != 13)){alert('Please Enter Number');event.returnValue = false;}"

        Public Function getdataset(ByVal sql As String) As DataSet
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
            Return ds
        End Function


        Public Sub BindDropDownList(ByVal controlname As DropDownList, ByVal source As DataSet, ByVal DataTextField As String, ByVal DataValueField As String)

            controlname.DataSource = source
            controlname.DataTextField = DataTextField
            controlname.DataValueField = DataValueField
            controlname.DataBind()
        End Sub

        Public Sub BindCheckBoxList(ByVal controlname As CheckBoxList, ByVal source As DataSet, ByVal DataTextField As String, ByVal DataValueField As String)

            controlname.DataSource = source
            controlname.DataTextField = DataTextField
            controlname.DataValueField = DataValueField
            controlname.DataBind()

        End Sub

        Public Function GetErrorMHOpenLockCount() As String
            Dim ds As DataSet
            Dim query As String
            query = "  select COUNT(1) from t_otcerrorlog  " & _
                   " where  transactioncode in (1,9) and T_OTCErrorLog.transactiondate=CAST(MONTH(GETDATE()) AS varchar(5)) + '/' + CAST(DAY(GETDATE()) AS varchar(5)) + '/' + CAST(YEAR(GETDATE()) AS varchar(5))"

            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function

  Public Function GetErrorPertoOpenLockCount() As String		
            Dim ds As DataSet		
            Dim query As String		
            query = "  select COUNT(1) from T_Erro_PertoRequest  " &		
                   " where  OperationCode='OP' and convert(varchar(10), RequestDate,100)=  convert(varchar(10),Getdate(),100) and 1 = 2"		
            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "		
            'query = " select * from V_AtmAllStatusR "		
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)		
            Return ds.Tables(0).Rows(0)(0).ToString		
        End Function


         Public Function GetMHOpenLockCount() As String
            ' SetDirectoryToNormal("BaXml")
            Dim ds As DataSet
            Dim query As String
            query = " select COUNT(1) from T_OTCMH with(nolock) where transactioncode in (1,9) and transactiondate=CAST(MONTH(GETDATE()) AS varchar(5)) + '/' + CAST(DAY(GETDATE()) AS varchar(5)) + '/' + CAST(YEAR(GETDATE()) AS varchar(5))"
            'query = " select count(*)as qty,statusid,statusname from v_atmallstatus group by statusid,statusname "
            'query = " select * from V_AtmAllStatusR "
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Return ds.Tables(0).Rows(0)(0).ToString
        End Function

#End Region
        
    End Class

End Namespace

