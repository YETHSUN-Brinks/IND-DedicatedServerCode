Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopEntry
        Inherits System.ComponentModel.Component
        Private _challanno As String
        Private _cdpid As String
        Private _stopid As String
        Private _stopdesc As String
        Private _stopname As String
        Private _customerunid As String
        Private _branchname As String
        Private _billingcustomername As String
        Private _customername As String
        Private _pickupdate As String
        Private _depslipno As String
        Private _sealno As String
        Private _scratchcardno As String
        Private _dsn1000 As Integer
        Private _pcn1000 As Integer
        Private _dsn500 As Integer
        Private _pcn500 As Integer
        Private _dsn100 As Integer
        Private _pcn100 As Integer
        Private _dsn50 As Integer
        Private _pcn50 As Integer
        Private _dsn20 As Integer
        Private _pcn20 As Integer
        Private _dsn10 As Integer
        Private _pcn10 As Integer
        Private _dsn5 As Integer
        Private _pcn5 As Integer
        Private _dsn2 As Integer
        Private _pcn2 As Integer
        Private _dsn1 As Integer
        Private _pcn1 As Integer
        Private _dsc5 As Integer
        Private _pcc5 As Integer
        Private _dsc2 As Integer
        Private _pcc2 As Integer
        Private _dsc1 As Integer
        Private _pcc1 As Integer
        Private _dsc50 As Integer
        Private _pcc50 As Integer
        Private _dsc25 As Integer
        Private _pcc25 As Integer

        Private _dsc010 As Integer
        Private _pcc010 As Integer
        Private _dsc05 As Integer
        Private _pcc05 As Integer
        Private _dsc01 As Integer
        Private _pcc01 As Integer
        Private _dsc020 As Integer
        Private _pcc020 As Integer

        Private _iscoinentry As Boolean
        Private _isdayendcompleted As Boolean
        Private _TotalAmtDS As String
        Private _TotalAmtPC As String
        Private _customerid As Integer
        Private _branchid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _iscounted As Boolean
        Private _billtocustomerid As Integer
        Private _reasonid As Integer
        Private _isattended As Integer
        Private _remarks As String
        'Private _additionalInfo1 As String
        'Private _additionalInfo2 As String
        'Private _additionalInfo3 As String
        'Private _additionalInfo4 As String
        'Private _additionalInfo5 As String
        Private _currencyid As Integer
        Private _currency As String

        ' Variables for CDP Discrepancy Entry
        Private _cdpidfk As String

        Private _M2000 As Integer 'Added on 10/01/2017 
        Private _M1000 As Integer
        Private _M500 As Integer
        Private _M200 As Integer
        Private _M100 As Integer
        Private _M50 As Integer
        Private _M20 As Integer
        Private _M10 As Integer
        Private _M5 As Integer
        Private _MTotal As Long

        Private _F2000 As Integer 'Added on 10/01/2017 
        Private _F1000 As Integer
        Private _F500 As Integer
        Private _F200 As Integer
        Private _F100 As Integer
        Private _F50 As Integer
        Private _F20 As Integer
        Private _F10 As Integer
        Private _F5 As Integer
        Private _FTotal As Long

        Private _s2000 As Integer 'Added on 10/01/2017 
        Private _s1000 As Integer
        Private _s500 As Integer
        Private _s200 As Integer
        Private _s100 As Integer
        Private _s50 As Integer
        Private _s20 As Integer
        Private _s10 As Integer
        Private _s5 As Integer
        Private _sTotal As Long

        Private _e2000 As Integer 'Added on 10/01/2017 
        Private _e1000 As Integer
        Private _e500 As Integer
        Private _e200 As Integer
        Private _e100 As Integer
        Private _e50 As Integer
        Private _e20 As Integer
        Private _e10 As Integer
        Private _e5 As Integer
        Private _eTotal As Long



        'Private _isShort As Boolean
        Private _isDiscrepency As Boolean
        Private _remarksdiscrep As String
        Private _addedbydiscrep As Integer
        Private _isdeleted As Boolean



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



        Public Sub New(ByVal cdpid As String, ByVal stopid As String, ByVal stopdesc As String, ByVal stopname As String, ByVal customerunid As String, ByVal branchname As String, ByVal billingcustomername As String, ByVal customername As String, ByVal pickupdate As String, ByVal depslipno As String, ByVal sealno As String, ByVal dsn1000 As Integer, ByVal pcn1000 As Integer, ByVal dsn500 As Integer, ByVal pcn500 As Integer, ByVal dsn100 As Integer, ByVal pcn100 As Integer, ByVal dsn50 As Integer, ByVal pcn50 As Integer, ByVal dsn20 As Integer, ByVal pcn20 As Integer, ByVal dsn10 As Integer, ByVal pcn10 As Integer, ByVal dsn5 As Integer, ByVal pcn5 As Integer, ByVal dsn2 As Integer, ByVal pcn2 As Integer, ByVal dsn1 As Integer, ByVal pcn1 As Integer, ByVal dsc5 As Integer, ByVal pcc5 As Integer, ByVal dsc2 As Integer, ByVal pcc2 As Integer, ByVal dsc1 As Integer, ByVal pcc1 As Integer, ByVal dsc50 As Integer, ByVal pcc50 As Integer, ByVal dsc25 As Integer, ByVal pcc25 As Integer, ByVal iscoinentry As Integer, ByVal customerid As Integer, ByVal branchid As Integer, ByVal iscounted As Boolean, ByVal billtocustomerid As Integer, ByVal scratchcardno As String, ByVal dsc010 As Integer, ByVal pcc010 As Integer, ByVal dsc05 As Integer, ByVal pcc05 As Integer, ByVal dsc01 As Integer, ByVal pcc01 As Integer, ByVal dsc020 As Integer, ByVal pcc020 As Integer, ByVal TotalAmtDS As String, ByVal TotalAmtPC As String, ByVal remarks As String, ByVal currencyid As Integer, ByVal currency As String, ByVal challanno As String)
            _cdpid = cdpid
            _stopid = stopid
            _stopdesc = stopdesc
            _stopname = stopname
            _customerunid = customerunid
            _branchname = branchname
            _billingcustomername = billingcustomername
            _customername = customername
            _pickupdate = pickupdate
            _depslipno = depslipno
            _sealno = sealno
            _dsn1000 = dsn1000
            _pcn1000 = pcn1000
            _dsn500 = dsn500
            _pcn500 = pcn500
            _dsn100 = dsn100
            _pcn100 = pcn100
            _dsn50 = dsn50
            _pcn50 = pcn50
            _dsn20 = dsn20
            _pcn20 = pcn20
            _dsn10 = dsn10
            _pcn10 = pcn10
            _dsn5 = dsn5
            _pcn5 = pcn5
            _dsn2 = dsn2
            _pcn2 = pcn2
            _dsn1 = dsn1
            _pcn1 = pcn1
            _dsc5 = dsc5
            _pcc5 = pcc5
            _dsc2 = dsc2
            _pcc2 = pcc2
            _dsc1 = dsc1
            _pcc1 = pcc1
            _dsc50 = dsc50
            _pcc50 = pcc50
            _dsc25 = dsc25
            _pcc25 = pcc25
            _iscoinentry = iscoinentry
            _customerid = customerid
            _branchid = branchid
            _iscounted = iscounted
            _billtocustomerid = billtocustomerid
            _scratchcardno = scratchcardno
            _dsc010 = dsc010
            _pcc010 = pcc010
            _dsc05 = dsc05
            _pcc05 = pcc05
            _dsc01 = dsc01
            _pcc01 = pcc01
            _dsc020 = dsc020
            _pcc020 = pcc020
            _TotalAmtDS = TotalAmtDS
            _TotalAmtPC = TotalAmtPC
            _remarks = remarks
            '_additionalInfo1 = additionalInfo1
            '_additionalInfo2 = additionalInfo2
            '_additionalInfo3 = additionalInfo3
            '_additionalInfo4 = additionalInfo4
            '_additionalInfo5 = additionalInfo5
            _currencyid = currencyid
            _currency = currency
            _challanno = challanno
        End Sub



        Public Sub New(ByVal cdpidfk As String, ByVal M2000 As Integer, ByVal M1000 As Integer, ByVal M500 As Integer, ByVal M200 As Integer, ByVal M100 As Integer, ByVal M50 As Integer, ByVal M20 As Integer, ByVal M10 As Integer, ByVal M5 As Integer, ByVal MTotal As Long, ByVal F2000 As Integer, ByVal F1000 As Integer, ByVal F500 As Integer, ByVal F200 As Integer, ByVal F100 As Integer, ByVal F50 As Integer, ByVal F20 As Integer, ByVal F10 As Integer, ByVal F5 As Integer, ByVal FTotal As Long, ByVal s2000 As Integer, ByVal s1000 As Integer, ByVal s500 As Integer, ByVal s200 As Integer, ByVal s100 As Integer, ByVal s50 As Integer, ByVal s20 As Integer, ByVal s10 As Integer, ByVal s5 As Integer, ByVal sTotal As Long, ByVal e2000 As Integer, ByVal e1000 As Integer, ByVal e500 As Integer, ByVal e200 As Integer, ByVal e100 As Integer, ByVal e50 As Integer, ByVal e20 As Integer, ByVal e10 As Integer, ByVal e5 As Integer, ByVal eTotal As Long, ByVal isDiscrepency As Boolean, ByVal remarksdiscrep As String, ByVal addedbydiscrep As Integer, ByVal isdeleted As Boolean) 'Added on 10/01/0217
            '  CDPDiscrepancy 


            _cdpidfk = cdpidfk

            _M2000 = M2000 'Added on 10/01/1017
            _M1000 = M1000
            _M500 = M500
            _M200 = M200
            _M100 = M100
            _M50 = M50
            _M20 = M20
            _M10 = M10
            _M5 = M5
            _MTotal = MTotal

            _F2000 = F2000 'Added on 10/01/1017
            _F1000 = F1000
            _F500 = F500
            _F200 = F200
            _F100 = F100
            _F50 = F50
            _F20 = F20
            _F10 = F10
            _F5 = F5
            _FTotal = FTotal


            _s2000 = s2000 'Added on 10/01/1017
            _s1000 = s1000
            _s500 = s500
            _s200 = s200
            _s100 = s100
            _s50 = s50
            _s20 = s20
            _s10 = s10
            _s5 = s5
            _sTotal = sTotal


            _e2000 = e2000 'Added On 10/01/2017.
            _e1000 = e1000
            _e500 = e500
            _e200 = e200
            _e100 = e100
            _e50 = e50
            _e20 = e20
            _e10 = e10
            _e5 = e5
            _eTotal = eTotal




            ' _isShort = isShort
            _isDiscrepency = isDiscrepency
            _remarksdiscrep = remarksdiscrep
            _addedbydiscrep = addedbydiscrep
            _isdeleted = isdeleted
        End Sub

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

        Public Property challanno() As String
            Get
                Return _challanno
            End Get
            Set(ByVal Value As String)
                _challanno = Value
            End Set
        End Property


        Public Property dsc020() As Integer
            Get
                Return _dsc020
            End Get
            Set(ByVal Value As Integer)
                _dsc020 = Value
            End Set
        End Property

        Public Property pcc020() As Integer
            Get
                Return _pcc020
            End Get
            Set(ByVal Value As Integer)
                _pcc020 = Value
            End Set
        End Property


        Public Property dsc010() As Integer
            Get
                Return _dsc010
            End Get
            Set(ByVal Value As Integer)
                _dsc010 = Value
            End Set
        End Property

        Public Property pcc010() As Integer
            Get
                Return _pcc010
            End Get
            Set(ByVal Value As Integer)
                _pcc010 = Value
            End Set
        End Property

        Public Property dsc05() As Integer
            Get
                Return _dsc05
            End Get
            Set(ByVal Value As Integer)
                _dsc05 = Value
            End Set
        End Property
        Public Property pcc05() As Integer
            Get
                Return _pcc05
            End Get
            Set(ByVal Value As Integer)
                _pcc05 = Value
            End Set
        End Property

        Public Property dsc01() As Integer
            Get
                Return _dsc01
            End Get
            Set(ByVal Value As Integer)
                _dsc01 = Value
            End Set
        End Property
        Public Property pcc01() As Integer
            Get
                Return _pcc01
            End Get
            Set(ByVal Value As Integer)
                _pcc01 = Value
            End Set
        End Property

        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property

        Public Property IsCounted() As Boolean
            Get
                Return _iscounted
            End Get
            Set(ByVal Value As Boolean)
                _iscounted = Value
            End Set
        End Property

        Public Property cdpid() As String
            Get
                Return _cdpid
            End Get
            Set(ByVal Value As String)
                _cdpid = Value
            End Set
        End Property

        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
            End Set
        End Property

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
            End Set
        End Property

        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
            End Set
        End Property

        Public Property customerunid() As Integer
            Get
                Return _customerunid
            End Get
            Set(ByVal Value As Integer)
                _customerunid = Value
            End Set
        End Property

        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property billingcustomername() As String
            Get
                Return _billingcustomername
            End Get
            Set(ByVal Value As String)
                _billingcustomername = Value
            End Set
        End Property

        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
            End Set
        End Property

        Public Property pickupdate() As String
            Get
                Return _pickupdate
            End Get
            Set(ByVal Value As String)
                _pickupdate = Value
            End Set
        End Property

        Public Property depslipno() As String
            Get
                Return _depslipno
            End Get
            Set(ByVal Value As String)
                _depslipno = Value
            End Set
        End Property

        Public Property sealno() As String
            Get
                Return _sealno
            End Get
            Set(ByVal Value As String)
                _sealno = Value
            End Set
        End Property
        Public Property scratchcardno() As String
            Get
                Return _scratchcardno
            End Get
            Set(ByVal Value As String)
                _scratchcardno = Value
            End Set
        End Property
        Public Property dsn1000() As Integer
            Get
                Return _dsn1000
            End Get
            Set(ByVal Value As Integer)
                _dsn1000 = Value
            End Set
        End Property

        Public Property pcn1000() As Integer
            Get
                Return _pcn1000
            End Get
            Set(ByVal Value As Integer)
                _pcn1000 = Value
            End Set
        End Property

        Public Property dsn500() As Integer
            Get
                Return _dsn500
            End Get
            Set(ByVal Value As Integer)
                _dsn500 = Value
            End Set
        End Property

        Public Property pcn500() As Integer
            Get
                Return _pcn500
            End Get
            Set(ByVal Value As Integer)
                _pcn500 = Value
            End Set
        End Property

        Public Property dsn100() As Integer
            Get
                Return _dsn100
            End Get
            Set(ByVal Value As Integer)
                _dsn100 = Value
            End Set
        End Property

        Public Property pcn100() As Integer
            Get
                Return _pcn100
            End Get
            Set(ByVal Value As Integer)
                _pcn100 = Value
            End Set
        End Property

        Public Property dsn50() As Integer
            Get
                Return _dsn50
            End Get
            Set(ByVal Value As Integer)
                _dsn50 = Value
            End Set
        End Property

        Public Property pcn50() As Integer
            Get
                Return _pcn50
            End Get
            Set(ByVal Value As Integer)
                _pcn50 = Value
            End Set
        End Property

        Public Property dsn20() As Integer
            Get
                Return _dsn20
            End Get
            Set(ByVal Value As Integer)
                _dsn20 = Value
            End Set
        End Property

        Public Property pcn20() As Integer
            Get
                Return _pcn20
            End Get
            Set(ByVal Value As Integer)
                _pcn20 = Value
            End Set
        End Property

        Public Property dsn10() As Integer
            Get
                Return _dsn10
            End Get
            Set(ByVal Value As Integer)
                _dsn10 = Value
            End Set
        End Property

        Public Property pcn10() As Integer
            Get
                Return _pcn10
            End Get
            Set(ByVal Value As Integer)
                _pcn10 = Value
            End Set
        End Property

        Public Property dsn5() As Integer
            Get
                Return _dsn5
            End Get
            Set(ByVal Value As Integer)
                _dsn5 = Value
            End Set
        End Property

        Public Property pcn5() As Integer
            Get
                Return _pcn5
            End Get
            Set(ByVal Value As Integer)
                _pcn5 = Value
            End Set
        End Property

        Public Property dsn2() As Integer
            Get
                Return _dsn2
            End Get
            Set(ByVal Value As Integer)
                _dsn2 = Value
            End Set
        End Property

        Public Property pcn2() As Integer
            Get
                Return _pcn2
            End Get
            Set(ByVal Value As Integer)
                _pcn2 = Value
            End Set
        End Property

        Public Property dsn1() As Integer
            Get
                Return _dsn1
            End Get
            Set(ByVal Value As Integer)
                _dsn1 = Value
            End Set
        End Property

        Public Property pcn1() As Integer
            Get
                Return _pcn1
            End Get
            Set(ByVal Value As Integer)
                _pcn1 = Value
            End Set
        End Property

        Public Property dsc5() As Integer
            Get
                Return _dsc5
            End Get
            Set(ByVal Value As Integer)
                _dsc5 = Value
            End Set
        End Property

        Public Property pcc5() As Integer
            Get
                Return _pcc5
            End Get
            Set(ByVal Value As Integer)
                _pcc5 = Value
            End Set
        End Property

        Public Property dsc2() As Integer
            Get
                Return _dsc2
            End Get
            Set(ByVal Value As Integer)
                _dsc2 = Value
            End Set
        End Property

        Public Property pcc2() As Integer
            Get
                Return _pcc2
            End Get
            Set(ByVal Value As Integer)
                _pcc2 = Value
            End Set
        End Property

        Public Property dsc1() As Integer
            Get
                Return _dsc1
            End Get
            Set(ByVal Value As Integer)
                _dsc1 = Value
            End Set
        End Property

        Public Property pcc1() As Integer
            Get
                Return _pcc1
            End Get
            Set(ByVal Value As Integer)
                _pcc1 = Value
            End Set
        End Property

        Public Property dsc50() As Integer
            Get
                Return _dsc50
            End Get
            Set(ByVal Value As Integer)
                _dsc50 = Value
            End Set
        End Property

        Public Property pcc50() As Integer
            Get
                Return _pcc50
            End Get
            Set(ByVal Value As Integer)
                _pcc50 = Value
            End Set
        End Property

        Public Property dsc25() As Integer
            Get
                Return _dsc25
            End Get
            Set(ByVal Value As Integer)
                _dsc25 = Value
            End Set
        End Property

        Public Property pcc25() As Integer
            Get
                Return _pcc25
            End Get
            Set(ByVal Value As Integer)
                _pcc25 = Value
            End Set
        End Property

        Public Property iscoinentry() As Boolean
            Get
                Return _iscoinentry
            End Get
            Set(ByVal Value As Boolean)
                _iscoinentry = Value
            End Set
        End Property

        Public Property isdayendcompleted() As Boolean
            Get
                Return _isdayendcompleted
            End Get
            Set(ByVal Value As Boolean)
                _isdayendcompleted = Value
            End Set
        End Property

        Public Property TotalAmtDS() As String
            Get
                Return _TotalAmtDS
            End Get
            Set(ByVal Value As String)
                _TotalAmtDS = Value
            End Set
        End Property

        Public Property TotalAmtPC() As String
            Get
                Return _TotalAmtPC
            End Get
            Set(ByVal Value As String)
                _TotalAmtPC = Value
            End Set
        End Property

        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property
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
        End Property 'WhereClause

        Public Property ReasonID() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
            End Set
        End Property
        Public Property isAttended() As Integer
            Get
                Return _isAttended
            End Get
            Set(ByVal Value As Integer)
                _isAttended = Value
            End Set
        End Property
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property

        'Public Property additionalInfo1() As String
        '    Get
        '        Return _additionalInfo1
        '    End Get
        '    Set(ByVal Value As String)
        '        _additionalInfo1 = Value
        '    End Set
        'End Property
        'Public Property additionalInfo2() As String
        '    Get
        '        Return _additionalInfo2
        '    End Get
        '    Set(ByVal Value As String)
        '        _additionalInfo2 = Value
        '    End Set
        'End Property
        'Public Property additionalInfo3() As String
        '    Get
        '        Return _additionalInfo3
        '    End Get
        '    Set(ByVal Value As String)
        '        _additionalInfo3 = Value
        '    End Set
        'End Property
        'Public Property additionalInfo4() As String
        '    Get
        '        Return _additionalInfo4
        '    End Get
        '    Set(ByVal Value As String)
        '        _additionalInfo4 = Value
        '    End Set
        'End Property
        'Public Property additionalInfo5() As String
        '    Get
        '        Return _additionalInfo5
        '    End Get
        '    Set(ByVal Value As String)
        '        _additionalInfo5 = Value
        '    End Set
        'End Property
        Public Property currencyid() As Integer
            Get
                Return _currencyid
            End Get
            Set(ByVal Value As Integer)
                _currencyid = Value
            End Set
        End Property

        Public Property currency() As String
            Get
                Return _currency
            End Get
            Set(ByVal Value As String)
                _currency = Value
            End Set
        End Property
        'Propertied for CDPDiscrep

        Public Property cdpidfk() As String
            Get
                Return _cdpidfk
            End Get
            Set(ByVal Value As String)
                _cdpidfk = Value
            End Set
        End Property

        Public Property M2000() As Integer
            Get
                Return _M2000
            End Get
            Set(ByVal Value As Integer)
                _M2000 = Value
            End Set
        End Property

        Public Property M1000() As Integer
            Get
                Return _M1000
            End Get
            Set(ByVal Value As Integer)
                _M1000 = Value
            End Set
        End Property

        Public Property M500() As Integer
            Get
                Return _M500
            End Get
            Set(ByVal Value As Integer)
                _M500 = Value
            End Set
        End Property
        Public Property M200() As Integer
            Get
                Return _M200
            End Get
            Set(ByVal Value As Integer)
                _M200 = Value
            End Set
        End Property

        Public Property M100() As Integer
            Get
                Return _M100
            End Get
            Set(ByVal Value As Integer)
                _M100 = Value
            End Set
        End Property

        Public Property M50() As Integer
            Get
                Return _M50
            End Get
            Set(ByVal Value As Integer)
                _M50 = Value
            End Set
        End Property

        Public Property M20() As Integer
            Get
                Return _M20
            End Get
            Set(ByVal Value As Integer)
                _M20 = Value
            End Set
        End Property

        Public Property M10() As Integer
            Get
                Return _M10
            End Get
            Set(ByVal Value As Integer)
                _M10 = Value
            End Set
        End Property

        Public Property M5() As Integer
            Get
                Return _M5
            End Get
            Set(ByVal Value As Integer)
                _M5 = Value
            End Set
        End Property


        Public Property MTotal() As Long
            Get
                Return _MTotal
            End Get
            Set(ByVal Value As Long)
                _MTotal = Value
            End Set
        End Property
        Public Property F2000() As Integer
            Get
                Return _F2000
            End Get
            Set(ByVal Value As Integer)
                _F2000 = Value
            End Set
        End Property


        Public Property F1000() As Integer
            Get
                Return _F1000
            End Get
            Set(ByVal Value As Integer)
                _F1000 = Value
            End Set
        End Property
        Public Property F500() As Integer
            Get
                Return _F500
            End Get
            Set(ByVal Value As Integer)
                _F500 = Value
            End Set
        End Property
        Public Property F200() As Integer
            Get
                Return _F200
            End Get
            Set(ByVal Value As Integer)
                _F200 = Value
            End Set
        End Property

        Public Property F100() As Integer
            Get
                Return _F100
            End Get
            Set(ByVal Value As Integer)
                _F100 = Value
            End Set
        End Property
        Public Property F50() As Integer
            Get
                Return _F50
            End Get
            Set(ByVal Value As Integer)
                _F50 = Value
            End Set
        End Property
        Public Property F20() As Integer
            Get
                Return _F20
            End Get
            Set(ByVal Value As Integer)
                _F20 = Value
            End Set
        End Property
        Public Property F10() As Integer
            Get
                Return _F10
            End Get
            Set(ByVal Value As Integer)
                _F10 = Value
            End Set
        End Property

        Public Property F5() As Integer
            Get
                Return _F5
            End Get
            Set(ByVal Value As Integer)
                _F5 = Value
            End Set
        End Property

        Public Property FTotal() As Long
            Get
                Return _FTotal
            End Get
            Set(ByVal Value As Long)
                _FTotal = Value
            End Set
        End Property

        Public Property s2000() As Integer
            Get
                Return _s2000
            End Get
            Set(ByVal Value As Integer)
                _s2000 = Value
            End Set
        End Property

        Public Property s1000() As Integer
            Get
                Return _s1000
            End Get
            Set(ByVal Value As Integer)
                _s1000 = Value
            End Set
        End Property
        Public Property s500() As Integer
            Get
                Return _s500
            End Get
            Set(ByVal Value As Integer)
                _s500 = Value
            End Set
        End Property
        Public Property s200() As Integer
            Get
                Return _s200
            End Get
            Set(ByVal Value As Integer)
                _s200 = Value
            End Set
        End Property
        Public Property s100() As Integer
            Get
                Return _s100
            End Get
            Set(ByVal Value As Integer)
                _s100 = Value
            End Set
        End Property
        Public Property s50() As Integer
            Get
                Return _s50
            End Get
            Set(ByVal Value As Integer)
                _s50 = Value
            End Set
        End Property
        Public Property s20() As Integer
            Get
                Return _s20
            End Get
            Set(ByVal Value As Integer)
                _s20 = Value
            End Set
        End Property
        Public Property s10() As Integer
            Get
                Return _s10
            End Get
            Set(ByVal Value As Integer)
                _s10 = Value
            End Set
        End Property

        Public Property s5() As Integer
            Get
                Return _s5
            End Get
            Set(ByVal Value As Integer)
                _s5 = Value
            End Set
        End Property


        Public Property sTotal() As Long
            Get
                Return _sTotal
            End Get
            Set(ByVal Value As Long)
                _sTotal = Value
            End Set
        End Property

        Public Property e2000() As Integer ' Added on 10/01/2017.
            Get
                Return _e2000
            End Get
            Set(ByVal Value As Integer)
                _e2000 = Value
            End Set
        End Property


        Public Property e1000() As Integer
            Get
                Return _e1000
            End Get
            Set(ByVal Value As Integer)
                _e1000 = Value
            End Set
        End Property
        Public Property e500() As Integer
            Get
                Return _e500
            End Get
            Set(ByVal Value As Integer)
                _e500 = Value
            End Set
        End Property
        Public Property e200() As Integer
            Get
                Return _e200
            End Get
            Set(ByVal Value As Integer)
                _e200 = Value
            End Set
        End Property
        Public Property e100() As Integer
            Get
                Return _e100
            End Get
            Set(ByVal Value As Integer)
                _e100 = Value
            End Set
        End Property
        Public Property e50() As Integer
            Get
                Return _e50
            End Get
            Set(ByVal Value As Integer)
                _e50 = Value
            End Set
        End Property
        Public Property e20() As Integer
            Get
                Return _e20
            End Get
            Set(ByVal Value As Integer)
                _e20 = Value
            End Set
        End Property
        Public Property e10() As Integer
            Get
                Return _e10
            End Get
            Set(ByVal Value As Integer)
                _e10 = Value
            End Set
        End Property

        Public Property e5() As Integer
            Get
                Return _e5
            End Get
            Set(ByVal Value As Integer)
                _e5 = Value
            End Set
        End Property

        Public Property eTotal() As Long
            Get
                Return _eTotal
            End Get
            Set(ByVal Value As Long)
                _eTotal = Value
            End Set
        End Property



        'Public Property isShort() As Boolean
        '    Get
        '        Return _isShort
        '    End Get
        '    Set(ByVal Value As Boolean)
        '        _isShort = Value
        '    End Set
        'End Property


        Public Property isDiscrepency() As Boolean
            Get
                Return _isDiscrepency
            End Get
            Set(ByVal Value As Boolean)
                _isDiscrepency = Value
            End Set
        End Property

        Public Property remarksdiscrep() As String
            Get
                Return _remarksdiscrep
            End Get
            Set(ByVal Value As String)
                _remarksdiscrep = Value
            End Set
        End Property

        Public Property addedbydiscrep() As Integer
            Get
                Return _addedbydiscrep
            End Get
            Set(ByVal Value As Integer)
                _addedbydiscrep = Value
            End Set
        End Property


        Public Property isdeleted() As Boolean
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As Boolean)
                _isdeleted = Value
            End Set
        End Property

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function


        Public Function GetCDPStop(ByVal isPopulated As Boolean) As CDPStopColloection
            Dim SqlQuery As String = "Select cdpid,stopid,stopdesc,stopname,customerunid,branchname,billtocustomername,customername,pickupdate,depslipno,sealno,dsn1000,pcn1000,dsn500,pcn500,dsn100,pcn100,dsn50,pcn50,dsn20,pcn20,dsn10,pcn10,dsn5,pcn5,dsn2,pcn2,dsn1,pcn1,dsc5,pcc5,dsc2,pcc2,dsc1,pcc1,dsc50,pcc50,dsc25,pcc25,iscoinentry,customerid,branchid,iscounted,billtocustomerid,scratchcardno,dsc010,pcc010,dsc05,pcc05,dsc01,pcc01,dsc020,pcc020,TotalAmtDS,TotalAmtPC,remarks,currencyid,currency,challanno from V_CDPStopNew " & WhereClause & OrderBy
            Return FillCDPStop(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillCDPStop(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As CDPStopColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CDPStopColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New StopEntry(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, False, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopEntry(DataReader("cdpid"), DataReader("stopid"), DataReader("stopdesc"), DataReader("stopname"), DataReader("customerunid"), DataReader("branchname"), DataReader("billtocustomername"), DataReader("customername"), DataReader("pickupdate"), DataReader("depslipno"), DataReader("sealno"), DataReader("dsn1000"), DataReader("pcn1000"), DataReader("dsn500"), DataReader("pcn500"), DataReader("dsn100"), DataReader("pcn100"), DataReader("dsn50"), DataReader("pcn50"), DataReader("dsn20"), DataReader("pcn20"), DataReader("dsn10"), DataReader("pcn10"), DataReader("dsn5"), DataReader("pcn5"), DataReader("dsn2"), DataReader("pcn2"), DataReader("dsn1"), DataReader("pcn1"), DataReader("dsc5"), DataReader("pcc5"), DataReader("dsc2"), DataReader("pcc2"), DataReader("dsc1"), DataReader("pcc1"), DataReader("dsc50"), DataReader("pcc50"), DataReader("dsc25"), DataReader("pcc25"), DataReader("iscoinentry"), DataReader("customerid"), DataReader("branchid"), DataReader("iscounted"), DataReader("billtocustomerid"), DataReader("scratchcardno"), DataReader("dsc010"), DataReader("pcc010"), DataReader("dsc05"), DataReader("pcc05"), DataReader("dsc01"), DataReader("pcc01"), DataReader("pcc020"), DataReader("pcc020"), DataReader("TotalAmtDS"), DataReader("TotalAmtPC"), DataReader("remarks"), DataReader("currencyid"), DataReader("currency"), DataReader("challanno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function


        Public Function GetCDPDiscrepStop(ByVal isPopulated As Boolean) As CDPDiscrepStopColloection
            Dim SqlQuery As String = " Select convert(varchar(60),cdpid) as cdpid ,M2000,M1000,M500,M200,M100,M50,M20,M10,M5,MTotal,F2000,F1000,F500,F200,F100,F50,F20,F10,F5,FTotal,SH2000,SH1000,SH500,SH200,SH100,SH50, SH20,SH10,SH5,SHTotal,EX2000,EX1000,EX500,EX200,EX100,EX50,EX20,EX10,EX5, EXTotal , isDiscrepency, Remarks, AddedBy, addedon, isdeleted from V_CDPDiscrepStopNew " & WhereClause & OrderBy
            Return FillCDPDiscrepStop(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReaderDiscrep(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillCDPDiscrepStop(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As CDPDiscrepStopColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CDPDiscrepStopColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New StopEntry(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New StopEntry(DataReader("cdpid"), DataReader("M2000"), DataReader("M1000"), DataReader("M500"), DataReader("M200"), DataReader("M100"), DataReader("M50"), DataReader("M20"), DataReader("M10"), DataReader("M5"), DataReader("MTotal"), DataReader("F2000"), DataReader("F1000"), DataReader("F500"), DataReader("F200"), DataReader("F100"), DataReader("F50"), DataReader("F20"), DataReader("F10"), DataReader("F5"), DataReader("FTotal"), DataReader("SH2000"), DataReader("SH1000"), DataReader("SH500"), DataReader("SH200"), DataReader("SH100"), DataReader("SH50"), DataReader("SH20"), DataReader("SH10"), DataReader("SH5"), DataReader("SHTotal"), DataReader("EX2000"), DataReader("EX1000"), DataReader("EX500"), DataReader("EX200"), DataReader("EX100"), DataReader("EX50"), DataReader("EX20"), DataReader("EX10"), DataReader("EX5"), DataReader("EXTotal"), DataReader("isDiscrepency"), DataReader("Remarks"), DataReader("AddedBy"), DataReader("isdeleted")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function




        Public Function Save(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(55) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@STOPID", stopid)
            sqlParams(1) = New SqlParameter("@PICKUPDATE", pickupdate)
            sqlParams(2) = New SqlParameter("@DEPSLIPNO", depslipno)
            sqlParams(3) = New SqlParameter("@SEALNO", sealno)
            sqlParams(4) = New SqlParameter("@DSN1000", dsn1000)
            sqlParams(5) = New SqlParameter("@PCN1000", pcn1000)
            sqlParams(6) = New SqlParameter("@DSN500", dsn500)
            sqlParams(7) = New SqlParameter("@PCN500", pcn500)
            sqlParams(8) = New SqlParameter("@DSN100", dsn100)
            sqlParams(9) = New SqlParameter("@PCN100", pcn100)
            sqlParams(10) = New SqlParameter("@DSN50", dsn50)
            sqlParams(11) = New SqlParameter("@PCN50", pcn50)
            sqlParams(12) = New SqlParameter("@DSN20", dsn20)
            sqlParams(13) = New SqlParameter("@PCN20", pcn20)
            sqlParams(14) = New SqlParameter("@DSN10", dsn10)
            sqlParams(15) = New SqlParameter("@PCN10", pcn10)
            sqlParams(16) = New SqlParameter("@DSN5", dsn5)
            sqlParams(17) = New SqlParameter("@PCN5", pcn5)
            sqlParams(18) = New SqlParameter("@DSN2", dsn2)
            sqlParams(19) = New SqlParameter("@PCN2", pcn2)
            sqlParams(20) = New SqlParameter("@DSN1", dsn1)
            sqlParams(21) = New SqlParameter("@PCN1", pcn1)
            sqlParams(22) = New SqlParameter("@DSC5", dsc5)
            sqlParams(23) = New SqlParameter("@PCC5", pcc5)
            sqlParams(24) = New SqlParameter("@DSC2", dsc2)
            sqlParams(25) = New SqlParameter("@PCC2", pcc2)
            sqlParams(26) = New SqlParameter("@DSC1", dsc1)
            sqlParams(27) = New SqlParameter("@PCC1", pcc1)
            sqlParams(28) = New SqlParameter("@DSC50", dsc50)
            sqlParams(29) = New SqlParameter("@PCC50", pcc50)
            sqlParams(30) = New SqlParameter("@DSC25", dsc25)
            sqlParams(31) = New SqlParameter("@PCC25", pcc25)
            sqlParams(32) = New SqlParameter("@ISCOINENTRY", iscoinentry)
            sqlParams(33) = New SqlParameter("@checkduplicate", IsDuplicate)
            sqlParams(34) = New SqlParameter("@addedby", AddedBy)
            sqlParams(35) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(36) = New SqlParameter("@scratchcardno", scratchcardno)
            sqlParams(37) = New SqlParameter("@dsc010", dsc010)
            sqlParams(38) = New SqlParameter("@pcc010", pcc010)
            sqlParams(39) = New SqlParameter("@dsc05", dsc05)
            sqlParams(40) = New SqlParameter("@pcc05", pcc05)
            sqlParams(41) = New SqlParameter("@dsc01", dsc01)
            sqlParams(42) = New SqlParameter("@pcc01", pcc01)
            sqlParams(43) = New SqlParameter("@dsc020", dsc020)
            sqlParams(44) = New SqlParameter("@pcc020", pcc020)
            sqlParams(45) = New SqlParameter("@isattended", isAttended)
            sqlParams(46) = New SqlParameter("@reasonid", ReasonID)
            sqlParams(47) = New SqlParameter("@remarks", Remarks)
            sqlParams(48) = New SqlParameter("@branchid", branchid)
            'sqlParams(49) = New SqlParameter("@addnInfo1", additionalInfo1)
            'sqlParams(50) = New SqlParameter("@addnInfo2", additionalInfo2)
            'sqlParams(51) = New SqlParameter("@addnInfo3", additionalInfo3)
            'sqlParams(52) = New SqlParameter("@addnInfo4", additionalInfo4)
            'sqlParams(53) = New SqlParameter("@addnInfo5", additionalInfo5)
            sqlParams(49) = New SqlParameter("@currencyid", currencyid)
            sqlParams(50) = New SqlParameter("@challanno", challanno)
            sqlParams(51) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCdpStopEntry", sqlParams)
            RetValue = sqlParams(51).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 



        Public Function SaveCDPDiscrepStopData() As Integer
            Dim sqlParams(45) As SqlParameter

            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpidfk)
            sqlParams(1) = New SqlParameter("@M2000", M2000) 'Added on 10/01/2017
            sqlParams(2) = New SqlParameter("@M1000", M1000)
            sqlParams(3) = New SqlParameter("@M500", M500)

            sqlParams(4) = New SqlParameter("@M100", M100)
            sqlParams(5) = New SqlParameter("@M50", M50)
            sqlParams(6) = New SqlParameter("@M20", M20)
            sqlParams(7) = New SqlParameter("@M10", M10)
            sqlParams(8) = New SqlParameter("@M5", M5)
            sqlParams(9) = New SqlParameter("@MTotal", MTotal)
            sqlParams(10) = New SqlParameter("@F2000", F2000) 'Added on 10/01/2017
            sqlParams(11) = New SqlParameter("@F1000", F1000)
            sqlParams(12) = New SqlParameter("@F500", F500)
            sqlParams(13) = New SqlParameter("@F100", F100)
            sqlParams(14) = New SqlParameter("@F50", F50)
            sqlParams(15) = New SqlParameter("@F20", F20)
            sqlParams(16) = New SqlParameter("@F10", F10)
            sqlParams(17) = New SqlParameter("@F5", F5)
            sqlParams(18) = New SqlParameter("@FTotal", FTotal)

            sqlParams(19) = New SqlParameter("@SH2000", s2000) 'Added on 10/01/2017
            sqlParams(20) = New SqlParameter("@SH1000", s1000)
            sqlParams(21) = New SqlParameter("@SH500", s500)
            sqlParams(22) = New SqlParameter("@SH100", s100)
            sqlParams(23) = New SqlParameter("@SH50", s50)
            sqlParams(24) = New SqlParameter("@SH20", s20)
            sqlParams(25) = New SqlParameter("@SH10", s10)
            sqlParams(26) = New SqlParameter("@SH5", s5)
            sqlParams(27) = New SqlParameter("@SHTotal", sTotal)


            sqlParams(28) = New SqlParameter("@EX2000", e2000) 'Added on 10/01/2017
            sqlParams(29) = New SqlParameter("@EX1000", e1000)
            sqlParams(30) = New SqlParameter("@EX500", e500)
            sqlParams(31) = New SqlParameter("@EX100", e100)
            sqlParams(32) = New SqlParameter("@EX50", e50)
            sqlParams(33) = New SqlParameter("@EX20", e20)
            sqlParams(34) = New SqlParameter("@EX10", e10)
            sqlParams(35) = New SqlParameter("@EX5", e5)
            sqlParams(36) = New SqlParameter("@EXTotal", eTotal)


            'sqlParams(25) = New SqlParameter("@isShort", isShort)
            sqlParams(37) = New SqlParameter("@isDiscrepency", isDiscrepency)
            sqlParams(38) = New SqlParameter("@remarks", remarksdiscrep)
            sqlParams(39) = New SqlParameter("@addedby", AddedBy)
            sqlParams(40) = New SqlParameter("@isdeleted", isdeleted)
            sqlParams(41) = New SqlParameter("@M200", M200)
            sqlParams(42) = New SqlParameter("@F200", F200)
            sqlParams(43) = New SqlParameter("@SH200", s200)
            sqlParams(44) = New SqlParameter("@EX200", e200)
            sqlParams(45) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCdpDiscrepStopEntry_1", sqlParams)
            RetValue = sqlParams(45).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function UpdateCDPDiscrepStopData() As Integer
            Dim sqlParams(45) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@cdpid", cdpidfk)
            sqlParams(1) = New SqlParameter("@M2000", M2000)
            sqlParams(2) = New SqlParameter("@M1000", M1000)
            sqlParams(3) = New SqlParameter("@M500", M500)
            sqlParams(4) = New SqlParameter("@M100", M100)
            sqlParams(5) = New SqlParameter("@M50", M50)
            sqlParams(6) = New SqlParameter("@M20", M20)
            sqlParams(7) = New SqlParameter("@M10", M10)
            sqlParams(8) = New SqlParameter("@M5", M5)
            sqlParams(9) = New SqlParameter("@MTotal", MTotal)

            sqlParams(10) = New SqlParameter("@F2000", F2000)
            sqlParams(11) = New SqlParameter("@F1000", F1000)
            sqlParams(12) = New SqlParameter("@F500", F500)
            sqlParams(13) = New SqlParameter("@F100", F100)
            sqlParams(14) = New SqlParameter("@F50", F50)
            sqlParams(15) = New SqlParameter("@F20", F20)
            sqlParams(16) = New SqlParameter("@F10", F10)
            sqlParams(17) = New SqlParameter("@F5", F5)
            sqlParams(18) = New SqlParameter("@FTotal", FTotal)

            sqlParams(19) = New SqlParameter("@SH2000", s2000)
            sqlParams(20) = New SqlParameter("@SH1000", s1000)
            sqlParams(21) = New SqlParameter("@SH500", s500)
            sqlParams(22) = New SqlParameter("@SH100", s100)
            sqlParams(23) = New SqlParameter("@SH50", s50)
            sqlParams(24) = New SqlParameter("@SH20", s20)
            sqlParams(25) = New SqlParameter("@SH10", s10)
            sqlParams(26) = New SqlParameter("@SH5", s5)
            sqlParams(27) = New SqlParameter("@SHTotal", sTotal)

            sqlParams(28) = New SqlParameter("@EX2000", e2000)
            sqlParams(29) = New SqlParameter("@EX1000", e1000)
            sqlParams(30) = New SqlParameter("@EX500", e500)
            sqlParams(31) = New SqlParameter("@EX100", e100)
            sqlParams(32) = New SqlParameter("@EX50", e50)
            sqlParams(33) = New SqlParameter("@EX20", e20)
            sqlParams(34) = New SqlParameter("@EX10", e10)
            sqlParams(35) = New SqlParameter("@EX5", e5)
            sqlParams(36) = New SqlParameter("@EXTotal", eTotal)

            '  sqlParams(25) = New SqlParameter("@isShort", isShort)
            sqlParams(37) = New SqlParameter("@isDiscrepency", isDiscrepency)
            sqlParams(38) = New SqlParameter("@remarks", remarksdiscrep)
            sqlParams(39) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(40) = New SqlParameter("@isdeleted", isdeleted)
            sqlParams(41) = New SqlParameter("@M200", M200)
            sqlParams(42) = New SqlParameter("@F200", F200)
            sqlParams(43) = New SqlParameter("@SH200", s200)
            sqlParams(44) = New SqlParameter("@EX200", e200)
            sqlParams(45) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateCdpDiscrepStopEntry", sqlParams)
            RetValue = sqlParams(45).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function CheckRecord(ByVal CDPID As String) As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", CDPID)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_CheckCDPDiscrepRecord", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function Update(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(56) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@CDPID", cdpid)
            sqlParams(1) = New SqlParameter("@STOPID", stopid)
            sqlParams(2) = New SqlParameter("@PICKUPDATE", pickupdate)
            sqlParams(3) = New SqlParameter("@DEPSLIPNO", depslipno)
            sqlParams(4) = New SqlParameter("@SEALNO", sealno)
            sqlParams(5) = New SqlParameter("@DSN1000", dsn1000)
            sqlParams(6) = New SqlParameter("@PCN1000", pcn1000)
            sqlParams(7) = New SqlParameter("@DSN500", dsn500)
            sqlParams(8) = New SqlParameter("@PCN500", pcn500)
            sqlParams(9) = New SqlParameter("@DSN100", dsn100)
            sqlParams(10) = New SqlParameter("@PCN100", pcn100)
            sqlParams(11) = New SqlParameter("@DSN50", dsn50)
            sqlParams(12) = New SqlParameter("@PCN50", pcn50)
            sqlParams(13) = New SqlParameter("@DSN20", dsn20)
            sqlParams(14) = New SqlParameter("@PCN20", pcn20)
            sqlParams(15) = New SqlParameter("@DSN10", dsn10)
            sqlParams(16) = New SqlParameter("@PCN10", pcn10)
            sqlParams(17) = New SqlParameter("@DSN5", dsn5)
            sqlParams(18) = New SqlParameter("@PCN5", pcn5)
            sqlParams(19) = New SqlParameter("@DSN2", dsn2)
            sqlParams(20) = New SqlParameter("@PCN2", pcn2)
            sqlParams(21) = New SqlParameter("@DSN1", dsn1)
            sqlParams(22) = New SqlParameter("@PCN1", pcn1)
            sqlParams(23) = New SqlParameter("@DSC5", dsc5)
            sqlParams(24) = New SqlParameter("@PCC5", pcc5)
            sqlParams(25) = New SqlParameter("@DSC2", dsc2)
            sqlParams(26) = New SqlParameter("@PCC2", pcc2)
            sqlParams(27) = New SqlParameter("@DSC1", dsc1)
            sqlParams(28) = New SqlParameter("@PCC1", pcc1)
            sqlParams(29) = New SqlParameter("@DSC50", dsc50)
            sqlParams(30) = New SqlParameter("@PCC50", pcc50)
            sqlParams(31) = New SqlParameter("@DSC25", dsc25)
            sqlParams(32) = New SqlParameter("@PCC25", pcc25)
            sqlParams(33) = New SqlParameter("@ISCOINENTRY", iscoinentry)
            sqlParams(34) = New SqlParameter("@checkduplicate", IsDuplicate)
            sqlParams(35) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(36) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(37) = New SqlParameter("@scratchcardno", scratchcardno)
            sqlParams(38) = New SqlParameter("@dsc010", dsc010)
            sqlParams(39) = New SqlParameter("@pcc010", pcc010)
            sqlParams(40) = New SqlParameter("@dsc05", dsc05)
            sqlParams(41) = New SqlParameter("@pcc05", pcc05)
            sqlParams(42) = New SqlParameter("@dsc01", dsc01)
            sqlParams(43) = New SqlParameter("@pcc01", pcc01)
            sqlParams(44) = New SqlParameter("@dsc020", dsc020)
            sqlParams(45) = New SqlParameter("@pcc020", pcc020)
            sqlParams(46) = New SqlParameter("@isattended", isAttended)
            sqlParams(47) = New SqlParameter("@reasonid", ReasonID)
            sqlParams(48) = New SqlParameter("@remarks", Remarks)
            sqlParams(49) = New SqlParameter("@branchid", branchid)
            'sqlParams(50) = New SqlParameter("@addnInfo1", additionalInfo1)
            'sqlParams(51) = New SqlParameter("@addnInfo2", additionalInfo2)
            'sqlParams(52) = New SqlParameter("@addnInfo3", additionalInfo3)
            'sqlParams(53) = New SqlParameter("@addnInfo4", additionalInfo4)
            'sqlParams(54) = New SqlParameter("@addnInfo5", additionalInfo5)
            ' Commented Due to error on stopwin.aspx page 09/02/2016sqlParams(50) = New SqlParameter("@currencyid", currencyid)
            sqlParams(51) = New SqlParameter("@challanno", challanno)


            sqlParams(52) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateCdpStopEntry", sqlParams)
            RetValue = sqlParams(52).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function ConvertToAttended(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(56) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@CDPID", cdpid)
            sqlParams(1) = New SqlParameter("@STOPID", stopid)
            sqlParams(2) = New SqlParameter("@PICKUPDATE", pickupdate)
            sqlParams(3) = New SqlParameter("@DEPSLIPNO", depslipno)
            sqlParams(4) = New SqlParameter("@SEALNO", sealno)
            sqlParams(5) = New SqlParameter("@DSN1000", dsn1000)
            sqlParams(6) = New SqlParameter("@PCN1000", pcn1000)
            sqlParams(7) = New SqlParameter("@DSN500", dsn500)
            sqlParams(8) = New SqlParameter("@PCN500", pcn500)
            sqlParams(9) = New SqlParameter("@DSN100", dsn100)
            sqlParams(10) = New SqlParameter("@PCN100", pcn100)
            sqlParams(11) = New SqlParameter("@DSN50", dsn50)
            sqlParams(12) = New SqlParameter("@PCN50", pcn50)
            sqlParams(13) = New SqlParameter("@DSN20", dsn20)
            sqlParams(14) = New SqlParameter("@PCN20", pcn20)
            sqlParams(15) = New SqlParameter("@DSN10", dsn10)
            sqlParams(16) = New SqlParameter("@PCN10", pcn10)
            sqlParams(17) = New SqlParameter("@DSN5", dsn5)
            sqlParams(18) = New SqlParameter("@PCN5", pcn5)
            sqlParams(19) = New SqlParameter("@DSN2", dsn2)
            sqlParams(20) = New SqlParameter("@PCN2", pcn2)
            sqlParams(21) = New SqlParameter("@DSN1", dsn1)
            sqlParams(22) = New SqlParameter("@PCN1", pcn1)
            sqlParams(23) = New SqlParameter("@DSC5", dsc5)
            sqlParams(24) = New SqlParameter("@PCC5", pcc5)
            sqlParams(25) = New SqlParameter("@DSC2", dsc2)
            sqlParams(26) = New SqlParameter("@PCC2", pcc2)
            sqlParams(27) = New SqlParameter("@DSC1", dsc1)
            sqlParams(28) = New SqlParameter("@PCC1", pcc1)
            sqlParams(29) = New SqlParameter("@DSC50", dsc50)
            sqlParams(30) = New SqlParameter("@PCC50", pcc50)
            sqlParams(31) = New SqlParameter("@DSC25", dsc25)
            sqlParams(32) = New SqlParameter("@PCC25", pcc25)
            sqlParams(33) = New SqlParameter("@ISCOINENTRY", iscoinentry)
            sqlParams(34) = New SqlParameter("@checkduplicate", IsDuplicate)
            sqlParams(35) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(36) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(37) = New SqlParameter("@scratchcardno", scratchcardno)
            sqlParams(38) = New SqlParameter("@dsc010", dsc010)
            sqlParams(39) = New SqlParameter("@pcc010", pcc010)
            sqlParams(40) = New SqlParameter("@dsc05", dsc05)
            sqlParams(41) = New SqlParameter("@pcc05", pcc05)
            sqlParams(42) = New SqlParameter("@dsc01", dsc01)
            sqlParams(43) = New SqlParameter("@pcc01", pcc01)
            sqlParams(44) = New SqlParameter("@dsc020", dsc020)
            sqlParams(45) = New SqlParameter("@pcc020", pcc020)
            sqlParams(46) = New SqlParameter("@isattended", isAttended)
            sqlParams(47) = New SqlParameter("@reasonid", ReasonID)
            sqlParams(48) = New SqlParameter("@remarks", Remarks)
            sqlParams(49) = New SqlParameter("@branchid", branchid)
            'sqlParams(50) = New SqlParameter("@addnInfo1", additionalInfo1)
            'sqlParams(51) = New SqlParameter("@addnInfo2", additionalInfo2)
            'sqlParams(52) = New SqlParameter("@addnInfo3", additionalInfo3)
            'sqlParams(53) = New SqlParameter("@addnInfo4", additionalInfo4)
            'sqlParams(54) = New SqlParameter("@addnInfo5", additionalInfo5)
            sqlParams(50) = New SqlParameter("@currencyid", currencyid)
            sqlParams(51) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ConvertCdpStopToAttended", sqlParams)
            RetValue = sqlParams(51).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteStop", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace