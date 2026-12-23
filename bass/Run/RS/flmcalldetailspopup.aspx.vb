Imports BASS
Partial Class Run_RS_flmcalldetailspopup
    Inherits System.Web.UI.Page

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Getflmcaldetails()


    End Sub


    Sub Getflmcaldetails()
        Dim objs As New BrinksArya.BusinessLogicLayer.DailyRun


        Dim callid As String = Request.QueryString("flmcallid")
        objs.flmcallid = Request.QueryString("flmcallid")
        '"FBE64FEF-D160-4760-8D23-000000042CC9"


        Dim data As DataSet = objs.GetFlmCallDetails()
        dgprbsol.DataSource = objs.Getproblamsolution()
        dgprbsol.DataBind()

        dgbaipl.DataSource = objs.Getbaiplremarks()
        dgbaipl.DataBind()

        dgcust.DataSource = objs.Getcustomerremarks()
        dgcust.DataBind()

        Dim flm As String = data.Tables(0).Rows(0)("flmcallid")
        lblcustomername.Text = data.Tables(0).Rows(0)("customername")
        lblswitchname.Text = data.Tables(0).Rows(0)("networkname")
        lblstopid.Text = data.Tables(0).Rows(0)("atmnumber")
        lblatmlevel.Text = data.Tables(0).Rows(0)("atmlevel").ToString()
        lblcuststopid.Text = data.Tables(0).Rows(0)("custatmnumber")
        lblagency.Text = data.Tables(0).Rows(0)("agencyname")
        lblbranch.Text = data.Tables(0).Rows(0)("branchname")
        lblcity.Text = data.Tables(0).Rows(0)("cityname")
        lbllocation.Text = data.Tables(0).Rows(0)("locationname")
        lbllandmark.Text = data.Tables(0).Rows(0)("landmarkname")
        lbladdress.Text = data.Tables(0).Rows(0)("atmaddress")
        lblsitename.Text = data.Tables(0).Rows(0)("atmsite")
        lblcalltpe.Text = data.Tables(0).Rows(0)("callgroup")
        If data.Tables(0).Rows(0)("downtime").ToString() = "1/1/1900 12:00:00 AM" Then

            lbldowndt.Text = ""
        Else
            lbldowndt.Text = Format(data.Tables(0).Rows(0)("downtime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        If data.Tables(0).Rows(0)("dispatchtime").ToString() = "1/1/1900 12:00:00 AM" Then

            lbldispatchdt.Text = ""
        Else
            lbldispatchdt.Text = Format(data.Tables(0).Rows(0)("dispatchtime"), "dd/MM/yyyy h:mm:ss tt")

        End If

        If data.Tables(0).Rows(0)("notifytime").ToString() = "1/1/1900 12:00:00 AM" Then

            lblnotifydt.Text = ""
        Else
            lblnotifydt.Text = Format(data.Tables(0).Rows(0)("notifytime"), "dd/MM/yyyy h:mm:ss tt")
        End If
        If data.Tables(0).Rows(0)("accepttime").ToString() = "1/1/1900 12:00:00 AM" Then
            lblacceptdt.Text = ""
        Else
            lblacceptdt.Text = Format(data.Tables(0).Rows(0)("accepttime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        If data.Tables(0).Rows(0)("Acktime").ToString() = "1/1/1900 12:00:00 AM" Then
            lblackdt.Text = ""
        Else
            lblackdt.Text = Format(data.Tables(0).Rows(0)("Acktime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        If data.Tables(0).Rows(0)("arrivaltime").ToString() = "1/1/1900 12:00:00 AM" Then
            lblarrivaldt.Text = ""
        Else
            lblarrivaldt.Text = Format(data.Tables(0).Rows(0)("arrivaltime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        If data.Tables(0).Rows(0)("restoretime").ToString() = "1/1/1900 12:00:00 AM" Then

            lblrestdt.Text = ""
        Else
            lblrestdt.Text = Format(data.Tables(0).Rows(0)("restoretime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        If data.Tables(0).Rows(0)("departuretime").ToString() = "1/1/1900 12:00:00 AM" Then
            lbldepatdt.Text = ""
        Else
            lbldepatdt.Text = Format(data.Tables(0).Rows(0)("departuretime"), "dd/MM/yyyy h:mm:ss tt")
        End If

        'lbldowndt.Text = Format(data.Tables(0).Rows(0)("downtime"), "dd/MM/yyyy h:mm:ss tt")
        'lbldispatchdt.Text = Format(data.Tables(0).Rows(0)("dispatchtime"), "dd/MM/yyyy h:mm:ss tt")
        'lblnotifydt.Text = Format(data.Tables(0).Rows(0)("notifytime"), "dd/MM/yyyy h:mm:ss tt")
        'lblacceptdt.Text = Format(data.Tables(0).Rows(0)("accepttime"), "dd/MM/yyyy h:mm:ss tt")
        'lblackdt.Text = Format(data.Tables(0).Rows(0)("Acktime"), "dd/MM/yyyy h:mm:ss tt")
        'lblarrivaldt.Text = Format(data.Tables(0).Rows(0)("arrivaltime"), "dd/MM/yyyy h:mm:ss tt")
        'lblrestdt.Text = Format(data.Tables(0).Rows(0)("restoretime"), "dd/MM/yyyy h:mm:ss tt")
        'lbldepatdt.Text = Format(data.Tables(0).Rows(0)("departuretime"), "dd/MM/yyyy h:mm:ss tt")
        lblcustodianname.Text = data.Tables(0).Rows(0)("custodianname")
        lblcustcell.Text = data.Tables(0).Rows(0)("custodiancell")
        lblcustodian1.Text = data.Tables(0).Rows(0)("custodianname1").ToString()
        lblcustcell1.Text = data.Tables(0).Rows(0)("custodiancell1")
        lblcnby.Text = data.Tables(0).Rows(0)("networkempname")
        lblcustticn.Text = data.Tables(0).Rows(0)("tokenno")
        lbldisnumber.Text = data.Tables(0).Rows(0)("complaintno")
        lblcallstatus.Text = data.Tables(0).Rows(0)("NewStatus")
        lbldistkmbranch.Text = data.Tables(0).Rows(0)("distkmfrombranch")
        lblreason.Text = data.Tables(0).Rows(0)("reason")
        lblopen24x7.Text = data.Tables(0).Rows(0)("open24x7")
        lblsitertime.Text = data.Tables(0).Rows(0)("siterestrictiontime")
        lblruleenabled.Text = data.Tables(0).Rows(0)("isRuleEnabled")
        lbltatremarks.Text = data.Tables(0).Rows(0)("TATRemarks")

    End Sub

End Class
