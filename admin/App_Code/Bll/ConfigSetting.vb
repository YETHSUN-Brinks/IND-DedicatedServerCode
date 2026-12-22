Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports System.Xml
Imports System.Configuration
Imports System.Reflection
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class ConfigSettings
        Inherits System.ComponentModel.Component
        Private _expiryduration As Integer
        Private _askingduration As Integer
        Private _code As Integer
        Private _pvalue As Integer
        Private _whereclause As String
        Private _paramid As Integer
        Private _expiryparamid As Integer
        Private _askingparamid As Integer
        Private _modifiedby As Integer

        Public Property expiryDuration() As Integer
            Get
                Return _expiryduration
            End Get
            Set(ByVal Value As Integer)
                _expiryduration = Value
            End Set
        End Property 'Expiry Duration
        Public Property askingDuration() As Integer
            Get
                Return _askingduration
            End Get
            Set(ByVal Value As Integer)
                _askingduration = Value
            End Set
        End Property 'Asking Duration
        Public Property Code() As Integer
            Get
                Return _code
            End Get
            Set(ByVal Value As Integer)
                _code = Value
            End Set
        End Property 'Code
        Public Property PValue() As Integer
            Get
                Return _pvalue
            End Get
            Set(ByVal Value As Integer)
                _pvalue = Value
            End Set
        End Property 'Pvalue
        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
            End Set
        End Property 'Code
        Public Property ParamId() As Integer
            Get
                Return _paramid
            End Get
            Set(ByVal Value As Integer)
                _paramid = Value
            End Set
        End Property 'ParamId
        Public Property ExpiryParamId() As Integer
            Get
                Return _expiryparamid
            End Get
            Set(ByVal Value As Integer)
                _expiryparamid = Value
            End Set
        End Property 'Expiry ParamId
        Public Property AskingParamId() As Integer
            Get
                Return _askingparamid
            End Get
            Set(ByVal Value As Integer)
                _askingparamid = Value
            End Set
        End Property 'Asking ParamId
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property 'Asking ParamId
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
        Public Sub New(ByVal code As Integer, ByVal pvalue As Integer, ByVal paramid As Integer)
            _code = code
            _pvalue = pvalue
            _paramid = ParamId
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
        Public Shared Function ReadSetting(ByVal key As String) As String
            Return ConfigurationManager.AppSettings(key)
        End Function
        Public Shared Sub WriteSetting(ByVal key As String, ByVal value As String)
            Dim doc As XmlDocument = loadConfigDocument()
            Dim node As XmlNode = doc.SelectSingleNode("//appSettings")
            If node Is Nothing Then
                Throw New InvalidOperationException("appSettings section not found in config file.")
            End If
            Try
                Dim elem As XmlElement = CType(node.SelectSingleNode(String.Format("//add[@key='{0}']", key)), XmlElement)
                If Not (elem Is Nothing) Then
                    elem.SetAttribute("value", value)
                Else
                    elem = doc.CreateElement("add")
                    elem.SetAttribute("key", key)
                    elem.SetAttribute("value", value)
                    node.AppendChild(elem)
                End If
                doc.Save(getConfigFilePath)
            Catch
                Throw
            End Try
        End Sub
        Public Shared Sub RemoveSetting(ByVal key As String)
            Dim doc As XmlDocument = loadConfigDocument()
            Dim node As XmlNode = doc.SelectSingleNode("//appSettings")
            Try
                If node Is Nothing Then
                    Throw New InvalidOperationException("appSettings section not found in config file.")
                Else
                    node.RemoveChild(node.SelectSingleNode(String.Format("//add[@key='{0}']", key)))
                    doc.Save(getConfigFilePath)
                End If
            Catch e As NullReferenceException
                Throw New Exception(String.Format("The key {0} does not exist.", key), e)
            End Try
        End Sub
        Private Shared Function loadConfigDocument() As XmlDocument
            Dim doc As XmlDocument = Nothing
            Try
                doc = New XmlDocument
                doc.Load(getConfigFilePath)
                Return doc
            Catch e As System.IO.FileNotFoundException
                Throw New Exception("No configuration file found.", e)
            End Try
        End Function
        Private Shared Function getConfigFilePath() As String
            Return System.Web.HttpContext.Current.Server.MapPath("web.config")
            ' Return System.Reflection.Assembly.GetExecutingAssembly.Location + "web.config"
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function Update() As Integer
            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@expiryparamid", ExpiryParamId)
            sqlParams(1) = New SqlParameter("@askingparamid", AskingParamId)
            sqlParams(2) = New SqlParameter("@expiryduration", expiryDuration)
            sqlParams(3) = New SqlParameter("@askingduration", askingDuration)
            sqlParams(4) = New SqlParameter("@modifiedby", MODIFIEDBY)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateConfigurationSetting", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Update
        Public Function GetConfigSettings(ByVal isPopulated As Boolean) As ConfigSettingCollection
            Dim Query As String = " SELECT code,pvalue,paramid FROM t_parameters " & WhereClause
            Return FillConfigSettings(GetDataReader(Query), isPopulated)
        End Function
        Private Function FillConfigSettings(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As ConfigSettingCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ConfigSettingCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New ConfigSettings(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New ConfigSettings(DataReader("code"), DataReader("pvalue"), DataReader("paramid")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillcitylist
    End Class
End Namespace
