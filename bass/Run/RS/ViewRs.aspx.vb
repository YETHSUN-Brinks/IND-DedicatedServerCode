Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class ViewRs
        Inherits System.Web.UI.Page
        Dim sv As FarPoint.Web.Spread.SheetView
        Dim sv1 As FarPoint.Web.Spread.SheetView
        Dim ddlcomodity As New FarPoint.Web.Spread.ComboBoxCellType
        Private dVal As Integer
        Public constr As String = "Data Source=10.195.20.10;user id=eRouting;password=eRouting;Initial catalog=ebass"

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents atmreason As System.Web.UI.WebControls.Label
        Protected WithEvents Label1 As System.Web.UI.WebControls.Label





        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Not Page.IsPostBack Then
                'Call rsDisplay("5CE78B29-53E7-407B-AD7A-23922F11D26C") 'Request.QueryString("id"))
                Call bindbranch()
                BindRoute(-1)
                ddlbranch.ClearSelection()
                btnupdate.Attributes.Add("onClick", "return ValidSpread();")
                'FpSpread1.Attributes.Add("onDataChanged", "return validateform();")
                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                End If
                Me.txtkmin.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                Me.txtkmout.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                Me.txtstarttime.Attributes.Add("OnKeyPress", ONLY_TIME)
                Me.txtstoptime.Attributes.Add("OnKeyPress", ONLY_TIME)
                'btnsubmit.Visible = Session("ISViewPending")
                'lbncomplted.Visible = Session("ISViewCompleted")
                Me.btnheader.Attributes.Add("onClick", "return validate();")
                lblsearch.Text = "" 'Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"
                Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                BindRSList("Nothing")
                'BindSpread()
                'FpSpread1.CommandBar.Visible = False
                'InitSpread()
            End If
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindvehicle(ByVal vehicleid As Integer)
            Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            objvehicle.WhereClause = "where branchid=" & lblbranchid.Text.Trim

            Me.ddlvehicle.DataSource = objvehicle.Getvehicle(True)
            Me.ddlvehicle.DataBind()

            If vehicleid > 0 Then
                Me.ddlvehicle.ClearSelection()
                If Not ddlvehicle.Items.FindByValue(vehicleid) Is Nothing Then
                    Me.ddlvehicle.Items.FindByValue(vehicleid).Selected = True
                End If
            End If
            objvehicle.Dispose()
        End Sub
        Sub bindEmployee(ByVal driverid As Integer, ByVal gunman1 As Integer, ByVal gunman2 As Integer, ByVal loader1 As Integer, ByVal loader2 As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where branchid=" & lblbranchid.Text.Trim
            Dim aremp, arloader As New ArrayList

            Me.ddldriver.DataSource = objemp.GetEmpDriver(True)
            Me.ddldriver.DataBind()


            If driverid > 0 Then
                Me.ddldriver.ClearSelection()
                If Not ddldriver.Items.FindByValue(driverid) Is Nothing Then
                    Me.ddldriver.Items.FindByValue(driverid).Selected = True
                End If
            End If
            aremp = objemp.GetEmpGunman(True)
            Me.ddlgunman1.DataSource = aremp
            Me.ddlgunman1.DataBind()

            If gunman1 > 0 Then
                Me.ddlgunman1.ClearSelection()
                If Not ddlgunman1.Items.FindByValue(gunman1) Is Nothing Then
                    Me.ddlgunman1.Items.FindByValue(gunman1).Selected = True
                End If
            End If

            Me.ddlgunman2.DataSource = aremp
            Me.ddlgunman2.DataBind()

            If gunman2 > 0 Then
                Me.ddlgunman2.ClearSelection()
                If Not ddlgunman2.Items.FindByValue(gunman2) Is Nothing Then
                    Me.ddlgunman2.Items.FindByValue(gunman2).Selected = True
                End If
            End If

            arloader = objemp.GetEmpLoader(True)
            Me.ddlloader1.DataSource = arloader
            Me.ddlloader1.DataBind()

            If loader1 > 0 Then
                Me.ddlloader1.ClearSelection()
                If Not ddlloader1.Items.FindByValue(loader1) Is Nothing Then
                    Me.ddlloader1.Items.FindByValue(loader1).Selected = True
                End If
            End If

            Me.ddlloader2.DataSource = arloader
            Me.ddlloader2.DataBind()

            If loader2 > 0 Then
                Me.ddlloader2.ClearSelection()
                If Not ddlloader2.Items.FindByValue(loader2) Is Nothing Then
                    Me.ddlloader2.Items.FindByValue(loader2).Selected = True
                End If
            End If
            objemp.Dispose()

        End Sub

        Sub rsDisplay(ByVal dailyrunid As String)
            Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            objrsdailyrun.WhereClause = " where dailyrunid='" & dailyrunid & "'"
            Dim str, st As Date

            objreder = objrsdailyrun.GetDailyRun
            If objreder.Count > 0 Then
                Me.lblbranch.Text = objreder(0).branchname
                lblbranchid.Text = objreder(0).branchid
                Me.lblrunno.Text = objreder(0).runno
                Me.lblatmoff1.Text = objreder(0).fname
                Me.lblatmoff2.Text = objreder(0).atmoff2fname
                Me.txtkmin.Text = objreder(0).kmin
                Me.txtkmout.Text = objreder(0).kmout
                str = objreder(0).starttime()
                Me.txtstartdate.Text = Format(str, "dd/MM/yyyy")
                Me.txtstarttime.Text = Format(str, "HH:mm")
                st = objreder(0).endtime()
                Me.txtstoptime.Text = Format(st, "HH:mm")
                Me.txtstopdate.Text = Format(st, "dd/MM/yyyy")

                Call bindvehicle(objreder(0).vehicleid)
                Call bindEmployee(objreder(0).driver, objreder(0).gunman1, objreder(0).gunman2, objreder(0).loader1id, objreder(0).loader2id)
            Else
                Call bindEmployee(-1, -1, -1, -1, -1)
            End If

            objrsdailyrun.Dispose()

        End Sub
        Public Sub BindSpread(ByVal dailyrunid As String)
            ' FpSpread1.ScrollBarBaseColor = Color.LightSteelBlue
            sv = FpSpread1.ActiveSheetView
            Dim objrslist As New BrinksArya.BusinessLogicLayer.RouteSheetAtm '.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            objrslist.dailyrunid = dailyrunid '"5CE78B29-53E7-407B-AD7A-23922F11D26C"
            Dim ds As New DataSet
            ds = objrslist.GetDataSetAtm()
            Dim imagecell As New FarPoint.Web.Spread.HyperLinkCellType()
            FpSpread1.Pager.Position = FarPoint.Web.Spread.PagerPosition.TopCommandBar
            FpSpread1.Pager.Mode = FarPoint.Web.Spread.PagerMode.Both
            FpSpread1.Pager.BackColor = Color.Beige
            FpSpread1.Pager.Align = HorizontalAlign.Right

            
            sv.DataSource = ds


            sv.DataKeyField = "dailyrunatmid"
            Dim dm As FarPoint.Web.Spread.Model.DefaultSheetDataModel = CType(FpSpread1.ActiveSheetView.DataModel, FarPoint.Web.Spread.Model.DefaultSheetDataModel)
            imagecell.ImageUrl = "../../images/icon-pencil-x.gif"
            imagecell.NavigateUrl = "atmcancel.aspx?flg=2&id=" & dm.GetKey(0) & "&lid=3" '& 3
            imagecell.Target = "ATM Cancel"
            sv.AutoGenerateColumns = False

            sv.Columns(0).CellType = imagecell 'New FarPoint.Web.Spread.ImageCellType("../../images/icon-pencil-x.gif")

            sv.Columns(1).DataField = "atmnumber"
            sv.Columns(1).Locked = True
            sv.Columns(2).DataField = "atmsite"
            sv.Columns(2).Locked = True
            sv.Columns(3).DataField = "servicegroupid"
            sv.Columns(3).Visible = False
            sv.Columns(4).DataField = "servicetypeid"
            sv.Columns(5).DataField = "arrivaltime"
            sv.Columns(6).DataField = "atime"
            sv.Columns(7).DataField = "departuretime"
            sv.Columns(8).DataField = "dtime"
            sv.Columns(9).DataField = "km"
            sv.Columns(10).DataField = "comodityid"
            sv.Columns(11).DataField = "oprresult"
            sv.Columns(12).DataField = "quantity"
            sv.Columns(13).DataField = "parcelvalue"
            sv.Columns(14).DataField = "auditcount"
            sv.Columns(15).DataField = "closeseal"
            sv.Columns(16).DataField = "iscounted"
            sv.Columns(17).DataField = "atmofficer1name"
            sv.Columns(17).Locked = True
            sv.Columns(18).DataField = "dailyrunatmid"
            sv.Columns(18).Visible = False
            sv.Columns(19).DataField = "stoptypeid"
            sv.Columns(19).Visible = False
            sv.Columns(20).DataField = "upperlockid"
            sv.Columns(21).DataField = "servicetypeid"
            sv.Columns(20).Visible = False
            sv.Columns(21).Visible = False
            sv.Columns(22).DataField = "comodityid"
            sv.Columns(22).Visible = False
            sv.Columns(24).Visible = False
            sv.Columns(25).Visible = False
            sv.Columns(26).Visible = False
            sv.Columns(27).Visible = False
            sv.Columns(23).Visible = False





        End Sub

        Public Sub SetColumnHeader()
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 0, "")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 1, "ATM Number")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 2, "ATM Site ")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 4, "Service Type")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 5, "Arrival Date")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 6, "Arrival Time")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 7, "Departure Date")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 8, "Departure Time")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 9, "KM")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 10, "Commodity")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 11, "Operation Result")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 12, "Quantity")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 13, "Parcel Value")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 14, "Audit Count")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 15, "Close Seal")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 16, "Counted")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 17, "ATM Officer")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 19, "stoptypeid")
            FpSpread1.ActiveSheetView.ColumnHeaderDataModel.SetValue(0, 20, "upperlockid")


        End Sub
        Sub InitSpread()


            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim cb As New FarPoint.Web.Spread.ComboBoxCellType
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype


            obj.WhereClause = "where servicegroupid =" & FpSpread1.ActiveSheetView.Columns(3).DataField
            cb.DataSource = obj.Getservicetype(True)
            cb.ShowButton = True
            cb.DataTextField = "servicetype"
            cb.DataValueField = "servicetypeid"
            cb.UseValue = True


            Dim oprresult As New FarPoint.Web.Spread.ComboBoxCellType
            Dim objrs As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim items(2) As FarPoint.Web.Spread.ListItem
            Dim item As New FarPoint.Web.Spread.ListItem
            item.Text = "Successful-0"
            item.Value = "1"
            items(0) = item
            item = New FarPoint.Web.Spread.ListItem
            item.Text = "Operation Failed-F"
            item.Value = "2"
            items(1) = item
            item = New FarPoint.Web.Spread.ListItem
            item.Text = "Oper Code Not Attempted-Z"
            item.Value = "3"
            items(2) = item
            oprresult.ListItems = items
            oprresult.ShowButton = True
            oprresult.UseValue = True
            ddlcomodity.DataSource = objrs.GetComodityC(False)
            ddlcomodity.ShowButton = True
            ddlcomodity.DataTextField = "comodity"
            ddlcomodity.DataValueField = "comodityid"
            ddlcomodity.UseValue = True

            Dim picType As New FarPoint.Web.Spread.RegExpCellType
            Dim rexp As New FarPoint.Web.Spread.RegExpCellType
            picType.ErrorMessage = "Enter a valid Date ex-01/01/2005"
            picType.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"

            rexp.ErrorMessage = "Enter a Valid Time "
            rexp.ValidationExpression = "([01]?[0-9]|[2][0-3])(:)([0-5][0-9])"

            Dim intRowCount As Int16
            For intRowCount = 0 To FpSpread1.ActiveSheetView.RowCount - 1
                FpSpread1.ActiveSheetView.Cells(intRowCount, 4).CellType = cb
                'FpSpread1.ActiveSheetView.SetText(intRowCount, 2, FpSpread1.ActiveSheetView.Cells(intRowCount, 4).Text)

                FpSpread1.ActiveSheetView.Cells(intRowCount, 10).CellType = ddlcomodity
                FpSpread1.ActiveSheetView.Cells(intRowCount, 11).CellType = oprresult
                'FpSpread1.ActiveSheetView.Cells(intRowCount, 9).Text = 0
                ''FpSpread1.ActiveSheetView.SetText(intRowCount, 7, FpSpread1.ActiveSheetView.Cells(intRowCount, 3).Value)
                'FpSpread1.ActiveSheetView.SetText(intRowCount, 10, FpSpread1.ActiveSheetView.Cells(intRowCount, 11).Text)
                'FpSpread1.ActiveSheetView.SetText(intRowCount, 21, 1)
                ''this is for validation
                Dim intcell As New FarPoint.Web.Spread.IntegerCellType
                FpSpread1.ActiveSheetView.Cells(intRowCount, 12).CellType = intcell
                FpSpread1.ActiveSheetView.Cells(intRowCount, 13).CellType = intcell
                FpSpread1.ActiveSheetView.Cells(intRowCount, 14).CellType = intcell
                FpSpread1.ActiveSheetView.Cells(intRowCount, 15).CellType = intcell
                FpSpread1.ActiveSheetView.Cells(intRowCount, 5).CellType = picType
                FpSpread1.ActiveSheetView.Cells(intRowCount, 7).CellType = picType
                FpSpread1.ActiveSheetView.Cells(intRowCount, 6).CellType = rexp

                FpSpread1.ActiveSheetView.Cells(intRowCount, 8).CellType = rexp


            Next

            Call GetVisibleControl()
            Call SetColumnHeader()


            sv = FpSpread1.ActiveSheetView
            If IsPostBack Then
                sv.AllowSort = True
            End If


            Dim nstyledata As New FarPoint.Web.Spread.NamedStyle("StyleData")
            Dim nstyleheaders As New FarPoint.Web.Spread.NamedStyle("StyleHeaders")

            'Define the styles for the Data portion
            nstyledata.Font.Name = "arial"
            nstyledata.Font.Size = FontUnit.XSmall
            nstyledata.Parent = "DataAreaDefault"

            'Define the styles for the Header portion
            nstyleheaders.Font.Name = "arial"
            nstyleheaders.Font.Size = FontUnit.XSmall
            nstyleheaders.Parent = "HeaderDefault"

            'Set the styles
            FpSpread1.ActiveSheetView.DefaultStyle.Parent = "StyleData"
            FpSpread1.ActiveSheetView.ColumnHeader.DefaultStyle.Parent = "StyleHeaders"
            FpSpread1.ActiveSheetView.RowHeader.DefaultStyle.Parent = "StyleHeaders"


            '3 different ways to add styles to the NamedStyleCollection
            'Method 1 for adding styles
            FpSpread1.NamedStyles.Add(nstyledata)
            FpSpread1.NamedStyles.Add(nstyleheaders)


            FarPoint.Web.Spread.DefaultSkins.GetAt(13).Apply(FpSpread1.Sheets(0))

        End Sub
        Public Sub GetVisibleControl()
            Dim intRowCount As Int16
            Dim picType As New FarPoint.Web.Spread.LabelCellType
            Dim range1 As FarPoint.Web.Spread.Cell



            For intRowCount = 0 To FpSpread1.ActiveSheetView.RowCount - 1
                If FpSpread1.ActiveSheetView.Cells(intRowCount, 20).Text = 2 And FpSpread1.ActiveSheetView.Cells(intRowCount, 19).Text = 1 Then '(Cencon)
                    range1 = FpSpread1.ActiveSheetView.Cells(intRowCount, 1)
                    range1.Note = "This is Cencon ATM"
                    Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                    Dim oi As Integer

                    o.dailyrunatmid = FpSpread1.Cells(intRowCount, 18).Text
                    oi = o.IslockOpen
                    Dim str As String
                    str = "N/A Lock Not Open"
                    If oi = 1 Then
                        FpSpread1.ActiveSheetView.Cells(intRowCount, 14).CellType = New FarPoint.Web.Spread.GeneralCellType
                        'FpSpread1.ActiveSheetView.SetValue(intRowCount, 14, str)
                    End If
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 10).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).CellType = picType

                    FpSpread1.ActiveSheetView.Cells(intRowCount, 12).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 13).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 10).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 12).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 13).BackColor = Color.Cyan
                ElseIf (FpSpread1.ActiveSheetView.Cells(intRowCount, 20).Text = 1 Or FpSpread1.ActiveSheetView.Cells(intRowCount, 20).Text = 3) And FpSpread1.ActiveSheetView.Cells(intRowCount, 19).Text = 1 Then '(fixed or sng)
                    If FpSpread1.ActiveSheetView.Cells(intRowCount, 20).Text = 1 Then
                        range1 = FpSpread1.ActiveSheetView.Cells(intRowCount, 1)
                        range1.Note = "This is Fixed ATM"
                        FpSpread1.ActiveSheetView.Cells(intRowCount, 11).CellType = picType
                        FpSpread1.ActiveSheetView.Cells(intRowCount, 11).BackColor = Color.Cyan
                    Else
                        range1 = FpSpread1.ActiveSheetView.Cells(intRowCount, 1)
                        range1.Note = "This is SNG ATM"

                    End If

                    FpSpread1.ActiveSheetView.Cells(intRowCount, 12).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 13).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 12).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 13).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).BackColor = Color.Cyan


                ElseIf FpSpread1.ActiveSheetView.Cells(intRowCount, 19).Text = 3 Then
                    range1 = FpSpread1.ActiveSheetView.Cells(intRowCount, 1)
                    range1.Note = "This is Kisok ATM"
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).BackColor = Color.Cyan
                ElseIf FpSpread1.ActiveSheetView.Cells(intRowCount, 19).Text = 2 Then
                    range1 = FpSpread1.ActiveSheetView.Cells(intRowCount, 1)
                    range1.Note = "This is CIT Stop"
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 11).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).CellType = picType
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 14).BackColor = Color.Cyan
                    FpSpread1.ActiveSheetView.Cells(intRowCount, 15).BackColor = Color.Cyan
                End If
            Next
        End Sub

        Protected Sub btnupdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnupdate.Click
            FpSpread1.SaveChanges()
            Dim ds As DataSet = FpSpread1.Sheets(0).DataSource
            Dim ival As Integer
            ' RowEndEdit(ds, FpSpread1)
            ival = UpdateDataSet(ds)
            Call BindRSList(Nothing)
        End Sub
        Public Function cmdUpdate() As SqlCommand
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim con As New SqlConnection(constr)
            Dim cmdUpdPubInfo As SqlCommand
            cmdUpdPubInfo = New SqlCommand()
            cmdUpdPubInfo.Connection = con
            cmdUpdPubInfo.CommandType = CommandType.StoredProcedure
            cmdUpdPubInfo.CommandText = "SP_UpdateRouteSheetWithS"

            Dim sqlParm(18) As SqlParameter

            sqlParm(0) = New SqlParameter("@dailyrunatmid", SqlDbType.BigInt)
            sqlParm(0).SourceColumn = "dailyrunatmid"
            sqlParm(0).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(0))

            sqlParm(1) = New SqlParameter("@dailyrunid", SqlDbType.VarChar)
            sqlParm(1).Value = lbldailyrunid.Text
            sqlParm(1).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(1))

            sqlParm(2) = New SqlParameter("@km", SqlDbType.Int)
            sqlParm(2).SourceColumn = "km"
            sqlParm(2).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(2))

            sqlParm(3) = New SqlParameter("@arrivaltime", SqlDbType.VarChar)
            sqlParm(3).SourceColumn = "arrivaltime"
            sqlParm(3).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(3))

            sqlParm(4) = New SqlParameter("@atime", SqlDbType.VarChar)
            sqlParm(4).SourceColumn = "atime"
            sqlParm(4).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(4))

            sqlParm(5) = New SqlParameter("@departuretime", SqlDbType.VarChar)
            sqlParm(5).SourceColumn = "departuretime"
            sqlParm(5).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(5))

            sqlParm(6) = New SqlParameter("@dtime", SqlDbType.VarChar)
            sqlParm(6).SourceColumn = "dtime"
            sqlParm(6).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(6))

            sqlParm(7) = New SqlParameter("@stoptypeid", SqlDbType.Int)
            sqlParm(7).SourceColumn = "stoptypeid"
            sqlParm(7).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(7))

            sqlParm(8) = New SqlParameter("@closeseal", SqlDbType.NVarChar)
            sqlParm(8).SourceColumn = "closeseal"
            sqlParm(8).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(8))

            sqlParm(9) = New SqlParameter("@auditcount", SqlDbType.NVarChar)
            sqlParm(9).SourceColumn = "auditcount"
            sqlParm(9).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(9))

            sqlParm(10) = New SqlParameter("@servicetypeid", SqlDbType.Int)
            sqlParm(10).SourceColumn = "servicetypeid"
            sqlParm(10).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(10))

            sqlParm(11) = New SqlParameter("@counted", SqlDbType.Int)
            sqlParm(11).SourceColumn = "iscounted"
            sqlParm(11).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(11))

            sqlParm(12) = New SqlParameter("@comodityid", SqlDbType.Int)
            sqlParm(12).SourceColumn = "comodityid"
            cmdUpdPubInfo.Parameters.Add(sqlParm(12))

            sqlParm(13) = New SqlParameter("@oprresult", SqlDbType.VarChar)
            sqlParm(13).SqlValue = "1"
            sqlParm(13).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(13))

            sqlParm(14) = New SqlParameter("@modifiedby", SqlDbType.Int)
            sqlParm(14).SqlValue = "1"
            sqlParm(14).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(14))

            sqlParm(15) = New SqlParameter("@dailyrunstopid", SqlDbType.BigInt)
            sqlParm(15).SourceColumn = "dailyrunatmid"
            sqlParm(15).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(15))

            sqlParm(16) = New SqlParameter("@parcelvalue", SqlDbType.BigInt)
            sqlParm(16).SourceColumn = "parcelvalue"
            sqlParm(16).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(16))

            sqlParm(17) = New SqlParameter("@quantity", SqlDbType.Int)
            sqlParm(17).SourceColumn = "quantity"
            sqlParm(17).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(17))

            sqlParm(18) = New SqlParameter("@ADDEDBY", SqlDbType.Int)
            sqlParm(18).SqlValue = "1"
            sqlParm(18).SourceVersion = DataRowVersion.Current
            cmdUpdPubInfo.Parameters.Add(sqlParm(18))



            Return cmdUpdPubInfo
        End Function
        Public Function UpdateDataSet(ByVal myDataSet As DataSet) As Integer
            If Not myDataSet.HasChanges(DataRowState.Modified) Then
                Return 0
                Exit Function
            End If

            Dim xDataSet As DataSet
            Dim Ival As Integer
            Ival = myDataSet.GetChanges(DataRowState.Modified).Tables(0).Rows.Count
            xDataSet = myDataSet.GetChanges(DataRowState.Modified)


            If xDataSet.HasErrors Then
            End If
            Dim SqlAdp As New SqlDataAdapter
            SqlAdp.UpdateCommand = cmdUpdate()


            Try
                Dim dval As Integer = SqlAdp.Update(xDataSet)
                If dval = 0 Then
                    Me.lblmessage.Text = REC_MODIDIED
                ElseIf dval = -3 Then
                    Me.lblmessage.Text = REC_EXISTS_TIME
                ElseIf dval = -1 Then
                    Me.lblmessage.Text = REC_EXISTS
                    'Else
                    '    Me.lblmessage.Text = CONTACT_ADMIN
                End If

            Catch ex As Exception
                Response.Write(ex.Message)
            End Try
            Return Ival
        End Function

        Protected Sub FpSpread1_ActiveRowChanged(ByVal sender As Object, ByVal e As FarPoint.Web.Spread.SpreadCommandEventArgs) Handles FpSpread1.ActiveRowChanged
            Dim str As String = e.CommandArgument.ToString()

        End Sub

        Protected Sub FpSpread1_UpdateCommand(ByVal sender As Object, ByVal e As FarPoint.Web.Spread.SpreadCommandEventArgs) Handles FpSpread1.UpdateCommand
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim arrivaldate As New DateTime
            Dim i As Integer = e.CommandArgument
            sv1 = e.SheetView

            Dim colcnt As Integer
            Dim strvalue, ddate, adate, atime, dtime As String
            colcnt = e.EditValues.Count - 1
            For i = 0 To colcnt
                If Not Object.ReferenceEquals(e.EditValues.Item(i), FarPoint.Web.Spread.FpSpread.Unchanged) Then
                    strvalue = e.EditValues.Item(i)
                End If
            Next
            If Not Object.ReferenceEquals(e.EditValues.Item(7), FarPoint.Web.Spread.FpSpread.Unchanged) Then
                ddate = e.EditValues.Item(7)
                If ddate.Equals("") Then
                    ddate = FpSpread1.ActiveSheetView.Cells(e.CommandArgument, 7).Text
                End If
            End If
            If Not Object.ReferenceEquals(e.EditValues.Item(3), FarPoint.Web.Spread.FpSpread.Unchanged) Then
                adate = e.EditValues.Item(3)
                If adate.Equals("") Then
                    ddate = FpSpread1.ActiveSheetView.Cells(e.CommandArgument, 3).Text
                End If
            End If
            If Not Object.ReferenceEquals(e.EditValues.Item(5), FarPoint.Web.Spread.FpSpread.Unchanged) Then
                atime = e.EditValues.Item(5)
                If atime.Equals("") Then
                    atime = FpSpread1.ActiveSheetView.Cells(e.CommandArgument, 5).Text
                End If
            End If
            If Not Object.ReferenceEquals(e.EditValues.Item(8), FarPoint.Web.Spread.FpSpread.Unchanged) Then
                dtime = e.EditValues.Item(8)
                If dtime.Equals("") Then
                    dtime = FpSpread1.ActiveSheetView.Cells(e.CommandArgument, 8).Text
                End If
            End If

            'arrivaldate = objcommon.GetUSFormatDate(sv1.(e.CommandArgument, 7))







        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal objPass As Boolean)
            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then

                    ' objdrrs.atmid = Request.QueryString("id")
                    objdrrs.dailyrunid = lbldailyrunid.Text
                    objdrrs.vehicleid = Me.ddlvehicle.SelectedItem.Value
                    objdrrs.driver = Me.ddldriver.SelectedItem.Value
                    objdrrs.gunman1 = Me.ddlgunman1.SelectedItem.Value
                    objdrrs.gunman2 = Me.ddlgunman2.SelectedItem.Value
                    objdrrs.loader1id = Me.ddlloader1.SelectedItem.Value
                    objdrrs.loader2id = Me.ddlloader2.SelectedItem.Value

                    objdrrs.starttime = objcommon.GetUSFormatDate(Me.txtstartdate.Text.Trim & "  " & Me.txtstarttime.Text.Trim)
                    objdrrs.endtime = objcommon.GetUSFormatDate(Me.txtstopdate.Text.Trim & " " & Me.txtstoptime.Text.Trim)

                    objdrrs.kmout = IIf(Me.txtkmout.Text = "", 0, Me.txtkmout.Text.Trim)
                    objdrrs.kmin = IIf(Me.txtkmin.Text = "", 0, txtkmin.Text.Trim)
                    objdrrs.ModifiedBy = Session("UserId")

                    lblmessage.Text = ""

                    dVal = objdrrs.EditDailRunRS()
                    If dVal >= 0 Then
                        lblmessage.Text = REC_MODIDIED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = CONTACT_ADMIN
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        objdrrs.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("rslist.aspx")
                        End If
                    Else
                        If objPass = True Then
                            Server.Transfer("rslist.aspx?id=" & Request.QueryString("id"))
                        End If
                    End If
                End If
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Sub BindRoute(ByVal cashbranchid As Integer)
            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim ScriptString As StringBuilder = New StringBuilder
            Dim i As Integer = 0

            objrunno.WhereClause = " where   branchid=" & cashbranchid & "and iscompleted=1 and isclose in (0,2)"


            Me.ddlroute.DataSource = objrunno.GetDailyRun(True)
            Me.ddlroute.DataBind()
            objrunno.Dispose()
            objcommon.Dispose()
        End Sub

        Protected Sub btnheader_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnheader.Click
            Call SubmitValue(False, False)
        End Sub
        Private Sub btnaddatm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddatm.Click
            Server.Transfer("../tr/traddatm.aspx?flg=1&drid=" & lbldailyrunid.Text)
        End Sub
        Private Sub btnaddstop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddstop.Click
            Server.Transfer("../tr/traddstop.aspx?flg=1&drid=" & lbldailyrunid.Text)
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindRoute(ddlbranch.SelectedItem.Value)
        End Sub
        Private Overloads Sub BindRSList(ByVal ComandName As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common


            Dim str, st As Date
            If lblsearch.Text = "" Then
                objrsdailyrun.WhereClause = " where dailyrunid= '" & Request.QueryString("id") & "'"
                lbldailyrunid.Text = Request.QueryString("id")
            Else
                objrsdailyrun.WhereClause = lblsearch.Text & " and iscompleted=1 and isclose in (0,2) "
            End If

            objreder = objrsdailyrun.GetDailyRun()
            If objreder.Count > 0 Then
                lbldailyrunid.Text = objreder(0).dailyrunid
                Me.lblbranch.Text = objreder(0).branchname
                lblbranchid.Text = objreder(0).branchid
                Me.lblrunno.Text = objreder(0).runno
                Me.lblatmoff1.Text = objreder(0).fname
                Me.lblatmoff2.Text = objreder(0).atmoff2fname
                Me.txtkmin.Text = objreder(0).kmin
                Me.txtkmout.Text = objreder(0).kmout
                str = objreder(0).starttime()
                Me.txtstartdate.Text = Format(str, "dd/MM/yyyy")
                Me.txtstarttime.Text = Format(str, "HH:mm")
                st = objreder(0).endtime()
                Me.txtstoptime.Text = Format(st, "HH:mm")
                Me.txtstopdate.Text = Format(st, "dd/MM/yyyy")

                Call bindvehicle(objreder(0).vehicleid)
                Call bindEmployee(objreder(0).driver, objreder(0).gunman1, objreder(0).gunman2, objreder(0).loader1id, objreder(0).loader2id)
                BindSpread(objreder(0).dailyrunid)
                FpSpread1.CommandBar.Visible = False
                InitSpread()
                objrsdailyrun.Dispose()
                Hyperlink1.NavigateUrl = "rsatmtr.aspx?flg=1&id=" & lbldailyrunid.Text
            Else
                Call bindEmployee(-1, -1, -1, -1, -1)
            End If


        End Sub
        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            strQuery.Append(Session("BRANCH_IDS"))
            ' Search on Location
            Try
                If Not Me.rundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                End If

                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If
                If Not Me.ddlroute.SelectedItem.Value = " " Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno= '" & ObjCommon.StringHandler(ddlroute.SelectedValue) & "'") Else strQuery.Append(" and runno = '" & ObjCommon.StringHandler(ddlroute.SelectedValue) & "'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindRSList(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsea

    End Class
End Namespace
