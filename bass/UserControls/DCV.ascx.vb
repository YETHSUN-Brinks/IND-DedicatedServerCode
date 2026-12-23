Imports System.Data.SqlClient

Namespace BASS
    Public Class dcv
        Inherits System.Web.UI.UserControl
        Public Class BindData
            Inherits EventArgs
        End Class
        Event BindDataAtm()
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _arrivaltime As String
        Private _atmnumber As String
        Private _atmofficer1name As String
        Private _val As Boolean
        Private _billtocustomer As String
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")

        Private _PrevDep As DateTime
        Public Property BillingCustomer() As String
            Get
                Return txtbilltocust.Text
            End Get
            Set(ByVal Value As String)
                txtbilltocust.Text = Value
            End Set
        End Property
        Public Property ServiceCustomer() As String
            Get
                Return lblservicecustomer.Text
            End Get
            Set(ByVal Value As String)
                lblservicecustomer.Text = Value
            End Set
        End Property
        Public Property StopName() As String
            Get
                Return Me.lblstopname.Text
            End Get
            Set(ByVal Value As String)
                lblstopname.Text = Value
            End Set
        End Property
        Public Property StopDesc() As String
            Get
                Return Me.lblstopdesc.Text
            End Get
            Set(ByVal Value As String)
                lblstopdesc.Text = Value
            End Set
        End Property
        Public Property StopAddress() As String
            Get
                Return Me.lblstopaddress.Text
            End Get
            Set(ByVal Value As String)
                lblstopaddress.Text = Value
            End Set
        End Property
        Public Property serviceid() As String
            Get
                Return Me.ddluservice.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                BindService()
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    ddluservice.Items.FindByValue(Value).Selected = True
                End If
                ddluservice.Enabled = False
            End Set
        End Property
        Public Property groupid() As String
            Get
                Return Me.lblgrpid.Text
            End Get
            Set(ByVal Value As String)
                lblgrpid.Text = Value
            End Set
        End Property
        Public Property dailyrunstopid() As String
            Get
                Return Me.lbldailyrunstopid.Text
            End Get
            Set(ByVal Value As String)
                lbldailyrunstopid.Text = Value

                If VehicleTypeId = PublicTransport Then
                    Me.txtkm.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                End If
            End Set
        End Property
        Public Property dailyrunid() As String
            Get
                Return Me.lblDailyrunid.Text
            End Get
            Set(ByVal Value As String)
                Me.lblDailyrunid.Text = Value
            End Set
        End Property
        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
                lbltitle.Text = ""
                If isupdate = "T" Then

                    lbltitle.Text = "You are updating DCV Stop Information"


                Else

                    lbltitle.Text = "You are adding DCV Stop Information"

                End If
            End Set
        End Property



        Public Property arrivaltime() As String
            Get
                Return Me.txtat.Text
            End Get
            Set(ByVal Value As String)
                Me.txtat.Text = Value
            End Set
        End Property
        Public Property arrivaldate() As String
            Get
                Return Me.txtstartdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstartdate.Text = Value
            End Set
        End Property
        Public Property deptdate() As String
            Get
                Return Me.txtstopdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstopdate.Text = Value
            End Set
        End Property

        Public Property dt() As String
            Get
                Return Me.txtdepttime.Text
            End Get
            Set(ByVal Value As String)
                txtdepttime.Text = Value
            End Set
        End Property
        Public Property StartKM() As String
            Get
                Return Me.txtstartkm.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstartkm.Text = Value
            End Set
        End Property
        Public Property endkm() As String
            Get
                Return Me.txtkm.Text
            End Get
            Set(ByVal Value As String)
                Me.txtkm.Text = Value
            End Set
        End Property
        Public Property Remarks() As String
            Get
                Return Me.txtRemarks.Text
            End Get
            Set(ByVal Value As String)
                Me.txtRemarks.Text = Value
            End Set
        End Property


        Public Property routeDep() As DateTime
            Get
                Return Convert.ToDateTime(lblRouteDp.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblRouteDp.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property PrevKm() As Integer
            Get
                Return Convert.ToInt32(lblPrevKm.Text)
            End Get
            Set(ByVal Value As Integer)
                lblPrevKm.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property RouteKm() As Integer
            Get
                Return Convert.ToInt32(lblRouteKm.Text)
            End Get
            Set(ByVal Value As Integer)
                lblRouteKm.Text = Convert.ToString(Value)
            End Set
        End Property

        Public Property thisArr() As DateTime
            Get
                Return Convert.ToDateTime(lblArrive.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblArrive.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property PrevDep() As DateTime
            Get
                Return Convert.ToDateTime(lblPrevDep.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblPrevDep.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property StoptypeID() As Integer
            Get
                Return Me.lblstoptypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblstoptypeid.Text = Value
            End Set
        End Property
        Public Property VehicleTypeId() As Integer
            Get
                Return Me.lblvehicletypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblvehicletypeid.Text = Value
            End Set
        End Property









        Public Property routesheetid() As String
            Get
                Return lblrsid.Text
            End Get
            Set(ByVal Value As String)
                lblrsid.Text = Value
            End Set
        End Property

        Public Property service() As String
            Get
                Return lbltitle.Text
            End Get
            Set(ByVal Value As String)
                lbltitle.Text = Value
            End Set
        End Property



        '' Changes Made sBy Santosh R Dube (End)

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
            If Not Page.IsPostBack Then

                ValidateValue()
            End If
            lblmesg.Text = ""
        End Sub

        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "HH:mm")
        End Function
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtstartkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateFormSNG();")
            Me.ddluservice.Attributes.Add("onchange", "myDropDownOnchange();")
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim ArrivalTime As String, DepartureTime As String


            Try
                If Page.IsValid = True Then

                    Getvalidsubmit()
                    ArrivalTime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                    DepartureTime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)

                    obj.dailyrunatmid = Me.lbldailyrunstopid.Text
                    obj.dailyrunid = Request.QueryString("id")
                    obj.arrivaltime = ArrivalTime
                    obj.departuretime = DepartureTime
                    obj.VehicleTypeId = VehicleTypeId

                    If VehicleTypeId = PublicTransport Then
                        obj.km = 0
                    Else
                        obj.km = Me.txtkm.Text
                    End If

                    obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim

                    obj.ModifiedBy = Session("UserId")
                    obj.AddedBy = Session("UserId")


                    If isValidatePrevKM(obj.arrivaltime, Me.txtstartkm.Text) Then



                        Dim res As Integer
                        res = obj.CheckValidKmTimeforservice()
                        If res = 0 Then

                            Dim retStatus As String, retMessage As String

                            Dim sqlParams(11) As SqlParameter

                            sqlParams(0) = New SqlParameter("@dailyrunstopid", Me.lbldailyrunstopid.Text)
                            sqlParams(1) = New SqlParameter("@dailyrunid", Me.lblDailyrunid.Text)
                            sqlParams(2) = New SqlParameter("@km", Me.txtstartkm.Text)
                            sqlParams(3) = New SqlParameter("@endkm", Me.txtkm.Text)
                            sqlParams(4) = New SqlParameter("@arrivaltime", ArrivalTime)
                            sqlParams(5) = New SqlParameter("@departuretime", DepartureTime)
                            sqlParams(6) = New SqlParameter("@servicetypeid", Me.ddluservice.SelectedItem.Value)
                            sqlParams(7) = New SqlParameter("@modifiedby", Session("userid").ToString())
                            sqlParams(8) = New SqlParameter("@remarks", Me.txtRemarks.Text)

                            sqlParams(9) = New SqlParameter("@retStatus", SqlDbType.NVarChar, 10, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                            sqlParams(10) = New SqlParameter("@retMessage", SqlDbType.NVarChar, 500, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

                            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "DCV_InsertUpdateDailyRouteSheetDCV", sqlParams)

                            retStatus = sqlParams(9).Value
                            retMessage = sqlParams(10).Value

                            If retStatus = "Success" Then
                                Me.lblmesg.Text = "<b><i><font color=black size=2>" & retMessage & "</i></b>"
                                RaiseEvent BindDataAtm()
                            Else
                                Me.lblmesg.Text = retMessage
                            End If
                            ' Changes Made By Santosh as on 19-1-2009 (Start)
                        ElseIf res = 1 Then
                            ' Check Through Dailyrun Table
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        Else
                            ' Check Through Atm Table
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater or less then prevoiush or earlier data entry date and time and Km')<" & "/" & "script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                        'Changes Made By Santosh as on 19-1-2009 (End)

                    End If

                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
            End Try

        End Sub
        Private Function isValidatePrevKM(arrivaltime As Date, km As Integer) As Boolean
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim ds As New DataSet
            Dim prevdepttime As Date
            Dim prevkm As Integer
            Dim configKM As Integer
            Dim retflag As Boolean = True

            configKM = obj.GetKmConfig()

            obj.dailyrunatmid = Me.lbldailyrunstopid.Text
            obj.dailyrunid = Request.QueryString("id")
            obj.arrivaltime = arrivaltime
            ds = obj.GetPrevKmReading()
            prevdepttime = Convert.ToDateTime(ds.Tables(0).Rows(0).Item("departuretime").ToString())
            prevkm = Convert.ToInt64(ds.Tables(0).Rows(0).Item("km").ToString())

            Dim minDiff As Integer
            minDiff = DateDiff(DateInterval.Minute, prevdepttime, Convert.ToDateTime(arrivaltime))
            If (km - prevkm) >= 0 Then
                If ((km - prevkm) / minDiff) > Convert.ToInt32(configKM) Then
                    obj.Dispose()
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('You have travelled " & (km - Convert.ToInt32(prevkm)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    retflag = False
                End If
            Else
                obj.Dispose()
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                retflag = False
            End If
            Return retflag
        End Function

        Private Function isAcceptZeroReplAmount(isamtrequired As Boolean, cbrtype As String, repl As String) As Boolean
            Dim ret As Boolean = True
            If cbrtype = "NO CBR" Then
                If isamtrequired = True And repl = "0" Then
                    ret = False
                Else
                    ret = True
                End If
            Else
                ret = True
            End If
            Return ret
        End Function
        Function FormateTime(ByVal time As String) As String
            Dim tt(1) As String
            tt = Split(time, ":")
            If tt(1) = "" Then
                Return Now.Date & " " & tt(0) & ":00"
            Else
                Return Now.Date & " " & time
            End If

        End Function
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            'obj.WhereClause = "where servicegroupid in " & ConfigurationManager.AppSettings("atmservicesgroupid")
            obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()




        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error pages
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError


        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged


            Getvalid()
        End Sub
        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)

            _val = itm(0).[isamtrequired]
            obj.Dispose()
        End Sub
        Sub Getvalidsubmit()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            'SetRequiredfield(itm(0).[isamtrequired])
            _val = itm(0).[isamtrequired]
            obj.Dispose()
        End Sub

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function
        ' CHECK FOR STOP DETAIL ENTRY----------------------START---------------------------------
        Public Sub GetStopEntryDetails(_IsEDit As Integer)
            'Dim _obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            'Dim dsAtm As DataSet
            'lblDefKm.Text = _obj.GetKmConfig()
            '_obj.dailyrunid = Request.QueryString("id")
            '_obj.dailyrunatmid = lbldratmid.Text
            '_obj.IsUpdate = _IsEDit
            'dsAtm = _obj.CheckForStopEntryDetails()
            'If dsAtm IsNot Nothing Then
            '    If dsAtm.Tables(0) IsNot Nothing Then
            '        If dsAtm.Tables(0).Rows.Count > 0 Then
            '            lblIsNotFirst.Text = "TRUE"
            '            lblPrevKm.Text = dsAtm.Tables(0).Rows(0).Item("km").ToString()
            '            '_PrevArr = dsAtm.Tables(0).Rows(0).Item("arrivaltime").ToString()
            '            lblPrevDep.Text = dsAtm.Tables(0).Rows(0).Item("departuretime").ToString()
            '            '_PrevDep = dsAtm.Tables(0).Rows(0).Item("departuretime").ToString()
            '        Else
            '            lblIsNotFirst.Text = "FALSE"
            '            lblPrevKm.Text = ""
            '            lblPrevDep.Text = ""
            '        End If
            '    End If
            'End If
        End Sub
        ' CHECK FOR STOP DETAIL ENTRY-----------------------END----------------------------------
    End Class

End Namespace
