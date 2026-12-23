Imports Microsoft.VisualBasic
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class AtmDropBox
        Implements IDisposable

        Private _atmdbid As Integer = 0
        Private _atmid As Integer = 0
        Private _atmnumber As String = ""
        Private _takeoverdate As String = ""
        Private _handoverdate As String = ""
        Private _keyrecievedate As String = ""
        Private _branchid As Integer = 0
        Private _billtocustomerid As Integer = 0
        Private _customerid As Integer = 0

        Private _addedby_TO As Integer = 0
        Private _addedon_TO As String = ""
        Private _addedby_HO As Integer = 0
        Private _addedon_HO As String = ""
        Private _Remarks As String = ""
        Private _approve As Integer = 0
        Private _atmreasonid As Integer = 0
        Private _statusid As Integer = 0

        Private _WhereClause As String
        Private _OrderBy As String

        Public Property atmdbid() As Integer
            Get
                Return _atmdbid
            End Get
            Set(value As Integer)
                _atmdbid = value
            End Set
        End Property

        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(value As Integer)
                _atmid = value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(value As String)
                _atmnumber = value
            End Set
        End Property

        Public Property takeoverdate() As String
            Get
                Return _takeoverdate
            End Get
            Set(value As String)
                _takeoverdate = value
            End Set
        End Property

        Public Property handoverdate() As String
            Get
                Return _handoverdate
            End Get
            Set(value As String)
                _handoverdate = value
            End Set
        End Property

        Public Property keyrecievedate() As String
            Get
                Return _keyrecievedate
            End Get
            Set(value As String)
                _keyrecievedate = value
            End Set
        End Property

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(value As Integer)
                _branchid = value
            End Set
        End Property

        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(value As Integer)
                _billtocustomerid = value
            End Set
        End Property

        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(value As Integer)
                _customerid = value
            End Set
        End Property

        Public Property addedby_TO() As Integer
            Get
                Return _addedby_TO
            End Get
            Set(value As Integer)
                _addedby_TO = value
            End Set
        End Property

        Public Property addedon_TO() As String
            Get
                Return _addedon_TO
            End Get
            Set(value As String)
                _addedon_TO = value
            End Set
        End Property

        Public Property addedby_HO() As Integer
            Get
                Return _addedby_HO
            End Get
            Set(value As Integer)
                _addedby_HO = value
            End Set
        End Property

        Public Property addedon_HO() As String
            Get
                Return _addedon_HO
            End Get
            Set(value As String)
                _addedon_HO = value
            End Set
        End Property

        Public Property Remarks() As String
            Get
                Return _Remarks
            End Get
            Set(value As String)
                _Remarks = value
            End Set
        End Property

        Public Property approve() As Integer
            Get
                Return _approve
            End Get
            Set(value As Integer)
                _approve = value
            End Set
        End Property

        Public Property atmreasonid() As Integer
            Get
                Return _atmreasonid
            End Get
            Set(value As Integer)
                _atmreasonid = value
            End Set
        End Property

        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(value As Integer)
                _statusid = value
            End Set
        End Property

        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(value As String)
                _WhereClause = value
            End Set
        End Property

        Public Property OrderBy() As String
            Get
                Return _OrderBy
            End Get
            Set(value As String)
                _OrderBy = value
            End Set
        End Property

        Public Function GetATMDropBoxDetails() As DataSet

            Dim sqlparam(10) As SqlParameter
            sqlparam(0) = New SqlParameter("@atmdbid", atmdbid)
            sqlparam(1) = New SqlParameter("@atmid", atmnumber)
            sqlparam(2) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlparam(3) = New SqlParameter("@keyrecievedate", keyrecievedate)
            sqlparam(4) = New SqlParameter("@handoverdate", handoverdate)
            sqlparam(5) = New SqlParameter("@branchid", branchid)
            sqlparam(6) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlparam(7) = New SqlParameter("@customerid", customerid)
            sqlparam(8) = New SqlParameter("@WhereClause", WhereClause)
            sqlparam(9) = New SqlParameter("@OrderBy", OrderBy)
            sqlparam(10) = New SqlParameter("@statusid", statusid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetATMDropBoxDetails", sqlparam)

        End Function


        Public Function InsertAtmDropBox() As DataSet

            Dim sqlparam1(6) As SqlParameter
            sqlparam1(0) = New SqlParameter("@atmid", atmid)
            sqlparam1(1) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlparam1(2) = New SqlParameter("@keyrecievedate", keyrecievedate)
            sqlparam1(3) = New SqlParameter("@addedby_TO", addedby_TO)
            sqlparam1(4) = New SqlParameter("@addedon_TO", addedon_TO)
            sqlparam1(5) = New SqlParameter("@Remarks", Remarks)
            sqlparam1(6) = New SqlParameter("@approved", approve)
            'sqlparam1(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            'BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), "SP_InsertATMDropBox", sqlparam1)
            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_InsertATMDropBox", sqlparam1)

            'Dim retuval As Integer = sqlparam1(7).Value
            Return ds

        End Function

        Public Function UpdateATMDropBoxHandOver() As Integer

            Dim sqlparam(8) As SqlParameter
            sqlparam(0) = New SqlParameter("@atmdbid", atmdbid)
            sqlparam(1) = New SqlParameter("@atmid", atmid)
            sqlparam(2) = New SqlParameter("@handoverdate", handoverdate)
            sqlparam(3) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlparam(4) = New SqlParameter("@addedby_HO", addedby_HO)
            sqlparam(5) = New SqlParameter("@addedon_HO", addedon_HO)
            sqlparam(6) = New SqlParameter("@Remarks", Remarks)
            sqlparam(7) = New SqlParameter("@approved", approve)
            sqlparam(8) = New SqlParameter("@atmreasonid", atmreasonid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), "SP_UpdateATMDropBoxHandOver", sqlparam)

        End Function

        Public Function UpdateATMDropBoxTakeOver() As DataSet

            Dim sqlparam(4) As SqlParameter
            sqlparam(0) = New SqlParameter("@atmdbid", atmdbid)
            sqlparam(1) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlparam(2) = New SqlParameter("@keyrecievedate", keyrecievedate)
            sqlparam(3) = New SqlParameter("@modifiedby", addedby_TO)
            sqlparam(4) = New SqlParameter("@Remarks", Remarks)

            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_UpdateATMDropBoxTakeOver", sqlparam)
            Return ds
        End Function

        Public Function ApproveATMDropBoxRequest() As Integer

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@atmdbid", atmdbid)
            sqlparam(1) = New SqlParameter("@Remarks", Remarks)
            
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), "SP_ApproveATMDropBoxRequest", sqlparam)

        End Function

        Public Function RejectATMDropBoxRequest() As Integer

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@atmdbid", atmdbid)
            sqlparam(1) = New SqlParameter("@Remarks", Remarks)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), "SP_RejectATMDropBoxRequest", sqlparam)

        End Function

        Public Overloads Sub Dispose() Implements System.IDisposable.Dispose
            GC.Collect()
        End Sub

        Public Function GetAtmView() As SqlDataReader
            Dim Query As String = " Select * from T_Atm " & WhereClause & " " & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
    End Class

End Namespace