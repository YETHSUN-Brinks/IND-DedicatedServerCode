Imports System.Data.SqlClient

Namespace BASS
    Public Class BGVS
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
        Private _IsNotFirst As Boolean = False


        'Public Property IsNotFirst() As Boolean
        '    Get
        '        Return Convert.ToInt32(lblF.Text)
        '    End Get
        '    Set(ByVal Value As Integer)
        '        lblPrevKm.Text = Convert.ToString(Value)
        '    End Set
        'End Property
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
        Public Property arrivaldate() As String
            Get
                Return Me.txtstartdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstartdate.Text = Value
            End Set
        End Property
        Public Property arrivaltime() As String
            Get
                Return Me.Txtarriavaltime.Text
            End Get
            Set(ByVal Value As String)
                Me.Txtarriavaltime.Text = Value
            End Set
        End Property
        Public Property Depturetime() As String
            Get
                Return Me.txtdepturetime.Text
            End Get
            Set(ByVal Value As String)
                Me.txtdepturetime.Text = Value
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
        Public Property km() As String
            Get
                Return Me.txtkm.Text
            End Get
            Set(ByVal Value As String)
                txtkm.Text = Value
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
        Public Property service() As String
            Get
                Return lbltitle.Text
            End Get
            Set(ByVal Value As String)
                lbltitle.Text = Value
            End Set
        End Property
        Public Property atmofficer() As String
            Get
                Return lblatmoff1.Text
            End Get
            Set(ByVal Value As String)
                lblatmoff1.Text = Value
            End Set
        End Property
        Public Property arrivaldatebgvs() As String
            Get
                Return Me.txtstartdate.Text

            End Get
            Set(ByVal Value As String)
                Me.txtstartdate.Text = Value
            End Set
        End Property
        Public Property departuredatebgvs() As String
            Get
                Return Me.txtstopdate.Text

            End Get
            Set(ByVal Value As String)
                Me.txtstopdate.Text = Value
            End Set
        End Property
        Public Property Caseidbgvs() As String
            Get
                Return Me.lblArrive.Text

            End Get
            Set(ByVal Value As String)
                Me.lblArrive.Text = Value
            End Set
        End Property
        Public Property Startime() As String
            Get
                Return Me.lblstarttime.Text

            End Get
            Set(ByVal Value As String)
                Me.lblstarttime.Text = Value
            End Set
        End Property
        Public Property Endtime() As String
            Get
                Return Me.lblEndtime.Text

            End Get
            Set(ByVal Value As String)
                Me.lblEndtime.Text = Value
            End Set
        End Property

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
               


            End If
            lblmesg.Text = ""
            'Txtarriavaltime.Text = lblstarttime.Text
            'txtdepturetime.Text = lblEndtime.Text
        End Sub
        Public Shared Function GetUSFormatDate(Britishdate As String) As String
            Dim birthDate As String = Britishdate
            Dim split = birthDate.Split("/"c)
            Return (split(1) + "/" + split(0) + "/" + split(2))
        End Function
        ' Return True if the string contains only digits.
        Private Function AllDigits(ByVal txt As String) As Boolean
            Dim ch As String
            Dim i As Integer

            AllDigits = True
            For i = 1 To Len(txt)
                ' See if the next character is a non-digit.
                ch = Mid$(txt, i, 1)
                If ch < "0" Or ch > "9" Then
                    ' This is not a digit.
                    AllDigits = False
                    Exit For
                End If
            Next i
        End Function
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Try

                'If lblatmoff1.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Atm Office Is Blank');", True)

                'End If
                'If txtkm.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Enter Km');", True)
                '    Return
                'End If
                'If txtstartdate.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Enter Arrival Date');", True)
                '    Return
                'End If
                'If txtstopdate.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Enter Departure Date');", True)
                '    Return
                'End If
                'If ddloprresult.SelectedValue = "0" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Select Action');", True)
                '    Return
                'End If
                'If lblArrive.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Caseid Not found');", True)
                '    Return
                'End If
                'If Txtarriavaltime.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Enter Arrival Time');", True)
                '    Return
                'End If
                'If txtdepturetime.Text = "" Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Please Departure Time');", True)
                '    Return
                'End If

                'Dim RemoveArrivaltime As String
                'RemoveArrivaltime = Txtarriavaltime.Text.Replace(":", "")

                'Dim V As Boolean = AllDigits(RemoveArrivaltime)
                'If (V = False) Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Do not Enter Letters');", True)
                '    Return
                'End If
                'Dim RemoveDeptime As String
                'RemoveDeptime = txtdepturetime.Text.Replace(":", "")
                'Dim D As Boolean = AllDigits(RemoveDeptime)
                'If (D = False) Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Do not Enter Letters');", True)
                '    Return
                'End If

                'Dim RouteStartTime = lblstarttime.Text
                'Dim RouteEndTime = lblEndtime.Text

                'If (Txtarriavaltime.Text < lblstarttime.Text) Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Arrival Time Cannot Less than, Route Start Time');", True)
                '    Return
                'End If
                ''If (txtdepturetime.Text < lblEndtime.Text) Then
                ''    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Departure Time Cannot Less than Arrival Time ');", True)
                ''    Return
                ''End If
                'If (txtdepturetime.Text > lblEndtime.Text) Then
                '    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Departure Time Cannot Greater than Route Departure Time ');", True)
                '    Return
                'End If




                'Dim arrivaltime = GetUSFormatDate(Txtarriavaltime.Text.Trim)
                'Dim departuretime = GetUSFormatDate(txtstopdate.Text.Trim)
                Dim ArvlDate As String = GetUSFormatDate(txtstartdate.Text)
                Dim Dptdate As String = GetUSFormatDate(txtstopdate.Text)

                Dim DtA = ArvlDate + " " + Txtarriavaltime.Text
                Dim DtD = Dptdate + " " + txtdepturetime.Text






                Dim bgvid As String = Request.QueryString("id")
                'Dim InsertQuery As String = String.Format("Sp_UpdateBGVS_RS_Details '{0}',{1},{2},'{3}','{4}'", bgvid, lblArrive.Text, km, ArvlDate, Dptdate)
                Dim InsertQuery As String = String.Format("Sp_UpdateBGVS_RS_Details '{0}','{1}',{2},{3},'{4}','{5}'", ddloprresult.SelectedValue, bgvid, lblArrive.Text, km, DtA, DtD)
                Dim constr As String = System.Configuration.ConfigurationManager.AppSettings("connectionString")
                Dim con As New SqlConnection(constr)
                con.Open()
                Dim cmd As New SqlCommand(InsertQuery, con)
                cmd.Parameters.AddWithValue("@StatusId", ddloprresult.SelectedValue)
                cmd.Parameters.AddWithValue("@DailyrunId", bgvid)
                cmd.Parameters.AddWithValue("@CaseId", lblArrive.Text) 'Caseid
                cmd.Parameters.AddWithValue("@KM", km)
                cmd.Parameters.AddWithValue("@ArivalDate", DtA)
                cmd.Parameters.AddWithValue("@DeptDate", DtD)
                Dim intcount As Int32 = cmd.ExecuteNonQuery()
                If intcount > 0 Then
                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alertMessage", "alert('Details Inserted Successfully');", True)
                End If

            Catch ex As Exception

            End Try


        End Sub
        Public Shared Function GetData(query As String) As DataTable
            'string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            Dim constr As String = System.Configuration.ConfigurationManager.AppSettings("connectionString")

            Using con As New SqlConnection(constr)

                Using cmd As New SqlCommand()

                    cmd.CommandText = query

                    Using sda As New SqlDataAdapter()

                        cmd.Connection = con

                        sda.SelectCommand = cmd

                        Using ds As New DataSet()

                            Dim dt As New DataTable()

                            sda.Fill(dt)


                            Return dt

                        End Using

                    End Using

                End Using
            End Using

        End Function
        Private Function isValidatePrevKM(arrivaltime As Date, km As Integer) As Boolean
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim ds As New DataSet
            Dim prevdepttime As Date
            Dim prevkm As Integer
            Dim configKM As Integer
            Dim retflag As Boolean = True

            configKM = obj.GetKmConfig()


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
        'Private Function isAcceptZeroReplAmount(isamtrequired As Boolean, cbrtype As String, repl As String) As Boolean
        '    Dim ret As Boolean = True
        '    If cbrtype = "NO CBR" Then
        '        If isamtrequired = True And repl = "0" Then
        '            ret = False
        '        Else
        '            ret = True
        '        End If
        '    Else
        '        ret = True
        '    End If
        '    Return ret
        'End Function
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
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error pages
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function
        ' CHECK FOR STOP DETAIL ENTRY-----------------------END----------------------------------
    End Class

End Namespace
