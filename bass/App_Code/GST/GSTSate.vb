Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer


    Public Class GSTSate
        Inherits System.ComponentModel.Component
        Private _Companyname As String

        Private _stateid As Integer
        Private _statecode As String
        Private _statename As String
        Private _address As String
        Private _PAN As String
        Private _GSTIN As String
        Private _BANK As String
        Private _Rating As String

        Private _query As String
        Private _orderby As String
        Private _where As String
        Public Property Companyname() As String
            Get
                Return _Companyname
            End Get
            Set(ByVal Value As String)
                _Companyname = Value
            End Set
        End Property

        Public Property Stateid() As Integer
            Get
                Return _stateid
            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property








        Public Property address() As String
            Get
                Return _address

            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property






        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
            End Set
        End Property
        Public Property statename() As String
            Get
                Return _statename

            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property



        Public Property panno() As String
            Get
                Return _PAN

            End Get
            Set(ByVal Value As String)
                _PAN = Value
            End Set
        End Property
        Public Property gstinno() As String
            Get
                Return _GSTIN
            End Get
            Set(ByVal Value As String)
                _GSTIN = Value
            End Set
        End Property

        Public Property bank() As String
            Get
                Return _BANK
            End Get
            Set(ByVal Value As String)
                _BANK = Value
            End Set
        End Property


        'remarks


        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property 'Query
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'OrderBy
        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Function Getstate() As DataTable
            Dim dt As New DataTable()
            Query = "select * from V_GSTstate" 

            Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Using connection As New SqlConnection(ConnectionString)
                Dim dataAdapter As New SqlDataAdapter(Query, connection)
                dataAdapter.SelectCommand.CommandType = CommandType.Text

                dataAdapter.Fill(dt)
                Dim dr As DataRow = dt.NewRow
                dr.Item(0) = "0"
                dr.Item(1) = "Select"

                dt.Rows.InsertAt(dr, 0)
              
            End Using

            '=======================================================
            'Service provided by Telerik (www.telerik.com)
            'Conversion powered by NRefactory.
            'Twitter: @telerik
            'Facebook: facebook.com/telerik
            '=======================================================

            Return dt
        End Function 'GetState
        Public Function GetCompany() As DataTable
            Dim dt As New DataTable()
            Query = "select * from T_CompanyMaster"

            Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Using connection As New SqlConnection(ConnectionString)
                Dim dataAdapter As New SqlDataAdapter(Query, connection)
                dataAdapter.SelectCommand.CommandType = CommandType.Text

                dataAdapter.Fill(dt)
                ' Dim dr As DataRow = dt.NewRow
                ' dr.Item(0) = "0"
                '  dr.Item(1) = "Select"

                ' dt.Rows.InsertAt(dr, 0)

            End Using

            '=======================================================
            'Service provided by Telerik (www.telerik.com)
            'Conversion powered by NRefactory.
            'Twitter: @telerik
            'Facebook: facebook.com/telerik
            '=======================================================

            Return dt
        End Function
        Public Function Getstate(ByVal isPopulated As Boolean) As stateCollection

            Dim SqlQuery As String = "select * from V_GSTstate" & WhereClause & OrderBy
            Return Fillstate(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetState


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function Fillstate(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As stateCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.stateCollection
            Dim fNextResult As Boolean = True
            '   If Ispopulated Then itmList.Add(New GSTSate(Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    ' itmList.Add(New GSTSate(DataReader("stateid"), DataReader("statecode"), DataReader("statename")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function

    End Class
End Namespace