Namespace BASS
    Public Class kiosk
        Inherits System.Web.UI.UserControl
        Public Class BindData
            Inherits EventArgs
        End Class
        Event BindDataAtm()
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _arrivaltime As String
        Private _atmnumber As String
        Private _val As Boolean
        Private _billtocustomer As String
        Private _AtmStopType As String
        Protected WithEvents txtstarttime As System.Web.UI.WebControls.Label
        Protected WithEvents txtstoptime As System.Web.UI.WebControls.Label

        Private _atmofficer1name As String
      
        Public Property billtocustomer() As String
            Get
                Return Me.txtbilltocust.Text
            End Get
            Set(ByVal Value As String)
                Me.txtbilltocust.Text = Value
            End Set
        End Property
        Public Property counted() As Boolean
            Get
                Return Me.cbCompleted.Checked
            End Get
            Set(ByVal Value As Boolean)
                cbCompleted.Checked = Value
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
            End Set
        End Property
        Public Property qty() As String
            Get
                Return Me.txtqty.Text
            End Get
            Set(ByVal Value As String)
                txtqty.Text = Value
            End Set
        End Property
        Public Property comodityid() As String
            Get
                Return ddlcomodity.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                ddlcomodity.ClearSelection()
                If Not ddlcomodity.Items.FindByValue(Value) Is Nothing Then
                    ddlcomodity.Items.FindByValue(Value).Selected = True
                End If
            End Set
        End Property
        Public Property pv() As String
            Get
                Return txtvalue.Text
            End Get
            Set(ByVal Value As String)
                txtvalue.Text = Value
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
        Public Property routesheetid() As String
            Get
                Return lblrsid.Text
            End Get
            Set(ByVal Value As String)
                lblrsid.Text = Value
            End Set
        End Property
        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
            End Set
        End Property
        Public Property atmofficer1name() As String
            Get
                Return Me.lblatmoff1.Text
            End Get
            Set(ByVal Value As String)
                lblatmoff1.Text = Value
            End Set
        End Property
        Public Property dailyrunatmid() As String
            Get
                Return Me.lbldratmid.Text
            End Get
            Set(ByVal Value As String)
                lbldratmid.Text = Value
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
        Public Property atmnumber() As String
            Get
                Return Me.lblatme.Text
            End Get
            Set(ByVal Value As String)
                lblatme.Text = Value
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
        Public Property km() As String
            Get
                Return Me.txtkm.Text
            End Get
            Set(ByVal Value As String)
                txtkm.Text = Value
            End Set
        End Property
        Public Property closeseal() As String
            Get
                Return Me.txtcloseseal.Text
            End Get
            Set(ByVal Value As String)
                txtcloseseal.Text = Value
            End Set
        End Property
        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
            End Set
        End Property
        Public Property AtmStopType() As String
            Get
                Return lblAtmStopType.Text
            End Get
            Set(ByVal Value As String)
                lblAtmStopType.Text = Value
            End Set
        End Property
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Label14 As System.Web.UI.WebControls.Label
        Protected WithEvents lblatmoff1 As System.Web.UI.WebControls.Label
        Protected WithEvents txtcloseseal As System.Web.UI.WebControls.TextBox

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Not Page.IsPostBack Then
                ValidateValue()
                BindComodity()
            End If
            lblmesg.Text = ""
            If isupdate = "T" Then
                lbltitle.Text = "You are updating Kiosk Information"
            Else
                lbltitle.Text = "You are Adding Kiosk Information"
            End If
        End Sub
        Sub GetAtmData()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where atmid=" & lbldratmid.Text
            itm = obj.GetATM()

            lbldratmid.Text = itm(0).dailyrunatmid
            lblatme.Text = itm(0).atmnumber
            Me.lblatmoff1.Text = itm(0).atmofficer1name
            Me.txtat.Text = GetTime(itm(0).arrivaltime)
            Me.txtdepttime.Text = ""
            Me.txtcloseseal.Text = ""

            Me.txtkm.Text = _dailyrunatmid
            obj.Dispose()

        End Sub
        Sub BindComodity()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            'obj.WhereClause = "where servicegroupid in " & ConfigurationManager.AppSettings("citservicesgroupid")  
            ''vom
            obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()
            obj.Dispose()
        End Sub
        Public Sub SetRequiredfield(ByVal val As Boolean)
            If val Then
                reqid.Enabled = True
                rangid.Enabled = True
                txtvalue.ReadOnly = False
            Else
                reqid.Enabled = False
                rangid.Enabled = False
                txtvalue.ReadOnly = True
            End If
        End Sub
        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            SetRequiredfield(itm(0).[isamtrequired])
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
        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "hh:mm")
        End Function
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtat.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Arrival Time"");")
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtvalue.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtqty.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtdepttime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Depature Time"");")
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result As Integer

            Dim pval As String
            pval = txtvalue.Text
            If pval = "" Then pval = 0
            Try
                If Page.IsValid = True Then
                    Getvalidsubmit()
                    If (_val = False) Or (_val = True And pval > 0) Then
                        obj.dailyrunatmid = lbldratmid.Text
                        obj.dailyrunid = Request.QueryString("id")
                        obj.km = txtkm.Text
                        obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                        obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                        obj.comodityid = ddlcomodity.SelectedItem.Value.Trim
                        obj.cashrepl = txtvalue.Text.Trim
                        obj.parcelvalue = txtvalue.Text.Trim
                        obj.qty = txtqty.Text.Trim
                        obj.servicetypeid = ddluservice.SelectedItem.Value.Trim
                        obj.AddedBy = Session("UserId")
                        obj.counted = Me.cbCompleted.Checked
                        obj.routesheetid = routesheetid
                        obj.ModifiedBy = Session("UserId")
                        obj.closeseal = "0"
                        obj.auditcount = "0"
                        obj.oprresult = "0"
                        obj.LiablityAmt = "0"
                        obj.swapAmt = txtvalue.Text.Trim
                        obj.repelAmt = "0"
                        If isValidatePrevKM(obj.arrivaltime, obj.km) Then
                            If isupdate = "T" Then
                                Dim res As Integer
                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    If lblAtmStopType.Text = "Atm" Then
                                        result = obj.UpdateATM()
                                    Else
                                        result = obj.UpdateStop()
                                    End If

                                    If result = 0 Then
                                        Me.lblmesg.Text = REC_MODIDIED
                                        RaiseEvent BindDataAtm()
                                    ElseIf result = -3 Then
                                        Me.lblmesg.Text = REC_EXISTS_TIME
                                    ElseIf result = -1 Then
                                        Me.lblmesg.Text = REC_EXISTS
                                    Else
                                        Me.lblmesg.Text = CONTACT_ADMIN
                                    End If
                                ElseIf res = 1 Then
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater or less then prevoiush or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            Else
                                Dim res As Integer
                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    If lblAtmStopType.Text = "Atm" Then
                                        result = obj.InsertATM()
                                    Else
                                        result = obj.InsertStop()
                                    End If
                                    If result = 0 Then
                                        Me.lblmesg.Text = REC_ADDED
                                        RaiseEvent BindDataAtm()
                                    ElseIf result = -3 Then
                                        Me.lblmesg.Text = REC_EXISTS_TIME
                                    ElseIf result = -1 Then
                                        Me.lblmesg.Text = REC_EXISTS
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    ElseIf result = -4 Then
                                        Dim name As String
                                        name = GetAtmStatus(lbldratmid.Text)
                                        '' "Scheduled Call " & CIT.atmnumber & " is Cancelled By " & StatusCnt lblatme
                                        Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
                                        Me.lblmesg.ForeColor = Color.Red
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    Else
                                        Me.lblmesg.Text = CONTACT_ADMIN
                                    End If
                                ElseIf res = 1 Then
                                    'Check Through Dailyrun Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    'Check Through Atm Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater or less then previoush or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            End If
                        End If
                    Else
                        lblmesg.Text = "Parcel value should be greater than 0"
                    End If 'by anand
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
            End Try

        End Sub
        Function FormateTime(ByVal time As String) As String
            Dim tt(1) As String
            tt = Split(time, ":")
            If tt(1) = "" Then
                Return Now.Date & " " & tt(0) & ":00"
            Else
                Return Now.Date & " " & time
            End If

        End Function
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
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function

        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            Getvalid()
        End Sub
        Private Function isValidatePrevKM(arrivaltime As Date, km As Integer) As Boolean
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim ds As New DataSet
            Dim prevdepttime As Date
            Dim prevkm As Integer
            Dim configKM As Integer
            Dim retflag As Boolean = True

            configKM = obj.GetKmConfig()

            obj.dailyrunatmid = lbldratmid.Text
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
    End Class
End Namespace


