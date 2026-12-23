Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class atminfo
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents atmreason As System.Web.UI.WebControls.Label

        Protected WithEvents lblmessage As System.Web.UI.WebControls.Label




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''Put user code to initialize the page here
            lbltitle.Text = "ATM Information"
            BindAtmInfo()
        End Sub
        Sub BindAtmInfo()
            Dim o As New BrinksArya.BusinessLogicLayer.Atm
            Dim dr As SqlDataReader
            o.WhereClause = "where atmid=" & Request.QueryString("id")
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' o.WhereClause = "where atmid=1645"
            dr = o.GetAtmView
            Do While dr.Read
                lblcashbranch.Text = dr("cashbranchname")
                lblservicecustomer.Text = dr("customername")
                lblbaatmid.Text = dr("atmnumber")
                lblcustatmid.Text = dr("custatmnumber")
                lbladdress.Text = dr("atmaddress")
                lbllocation.Text = dr("locationname")
                lbllandmark.Text = dr("landmarkname")
                lblcity.Text = dr("cityname")
                lblpincode.Text = dr("pincode")
                lbltele.Text = dr("telephone")
                lblfaxno.Text = dr("faxno")
                ' lblflmbranch.Text = dr("flmbranchname")
                lblrouteno.Text = dr("routeno")
                lblrz.Text = dr("responsezone")
                lbldistkm.Text = dr("distkmfrombranch")
                lblnratmid.Text = dr("nratmnumber")
                lblnratmdist.Text = dr("nearestatmiddistkm")
                lblatmmodel.Text = dr("atmmodel")
                lblmodelseries.Text = dr("atmseries")
                lblmachinetype.Text = dr("atmmachinetype")
                lblswitch.Text = dr("networkname")
                lblatmfr.Text = dr("atmmanufacturer")
                lbltechcomp.Text = dr("techcompanyname")
                lblalarmcomp.Text = dr("alarmcompanyname")
                lblalarm.Text = dr("alarm")
                lblmachsrno.Text = dr("machinesrno")
                lbllocktype.Text = dr("upperlock")
                lbllocksr.Text = dr("upperserial")
                lbllowerlocktype.Text = dr("lowerlock")
                lbllowerlocksrno.Text = dr("lowerserial")
                lblstatus.Text = dr("statusname")
                lblatmsite.Text = dr("atmsite")
                lblservicegrp.Text = dr("servicetype")
                lbltz.Text = dr("timezone")
                lblatmreason.Text = dr("reason")
                lblalertcall.Text = dr("alert_monitored_cell")
                lblwithinday.Text = dr("within_days")
                lblFeederBranch.Text = dr("FeederBranchName")
				lblcassette.Text = dr("swap_nonswap")
                ' lblBnamachinetype.Text = dr("bnacrmmachintype")
                'lbltodate.Text = dr("takeoverdate")
                If (dr("takeoverdate").ToString() <> "1/1/1900 12:00:00 AM") Then
                    lbltodate.Text = objcommon.getBritishFormatDate(dr("takeoverdate"))
                End If

                lblremakrs.Text = dr("remarks")
                If (dr("handoverdate").ToString() <> "1/1/1900 12:00:00 AM") Then
                    lblHandedOverDt.Text = objcommon.getBritishFormatDate(dr("handoverdate"))
                End If

                Me.lbltranxmodel.Text = dr("tranxModel")
                Me.lblglhead.Text = dr("glhead")
                If dr("onoffsite") = True Then
                    lblsite.Text = "On site"
                Else
                    lblsite.Text = "Off site"
                End If

                lblBillcustomer.Text = dr("billtocustomer")

                'lblStoptype.Text = dr("stoptypeid")
                'If dr("stoptypeid") = 5 Then
                '    ' hidebnatype.Visible = True
                '    lblBnamachinetype.Text = dr("bnacrmmachintype")
                'Else
                '    hidebnatype.Visible = False
                'End If
                If dr("stoptypeid") = 5 Then
                    ' hidebnatype.Visible = True
                    lblBnamachinetype.Text = dr("bnacrmmachintype")
                    lblStoptype.Text = dr("stoptypename")
                ElseIf dr("stoptypeid") = 6 Then
                    lblBnamachinetype.Text = dr("bnacrmmachintype")
                    lblStoptype.Text = dr("stoptypename")
                Else
                    hidebnatype.Visible = False
                End If

                lbltatremark.Text = dr("TATRemarks")



                If dr("groutingstatus") = True Then
                    lblGroutingstatus.Text = "YES"
                Else
                    lblGroutingstatus.Text = "NO"
                End If



                If dr("withinmunclimit") = True Then
                    lblwithinmunlim.Text = "YES"
                Else
                    lblwithinmunlim.Text = "NO"
                End If

                If dr("open24x7") = True Then
                    lblopen24x7.Text = "YES"
                Else
                    lblopen24x7.Text = "NO"
                End If



                If dr("isvip") = True Then
                    lblISVIP.Text = "YES"


                Else
                    lblISVIP.Text = "NO"


                End If



                If dr("DBCheque") = True Then
                    lblDbCheque.Text = "YES"


                Else
                    lblDbCheque.Text = "NO"


                End If


                If dr("upsatsite") = 1 Then
                    lblupsatsite.Text = "YES"
                Else
                    lblupsatsite.Text = "NO"
                End If

                If dr("acatsite") = 1 Then
                    lblacatsite.Text = "YES"
                Else
                    lblacatsite.Text = "NO"
                End If

                lblNoofac.Text = dr("noofac")
                lblUPsMake.Text = dr("upsmakename")
                lblUpssrno.Text = dr("upssrno")

                lbljournalprinter.Text = dr("journalprintertype")
                lblrecieptprintertype.Text = dr("recieptprinttype")

                If dr("ribbon") = 1 Then
                    lblRibbon.Text = "YES"
                Else
                    lblRibbon.Text = "NO"
                End If

                If dr("depositoryoption") = 1 Then
                    lbldipositoryoption.Text = "YES"
                Else
                    lbldipositoryoption.Text = "NO"
                End If


                lbladdedby.Text = dr("addedby")
                lbladdedon.Text = objcommon.getBritishFormatDate(dr("addedon"))

                lblmodifiedyby.Text = dr("modifiedby")
                lblmodifiedon.Text = objcommon.getBritishFormatDate(dr("modifiedon"))
                lblinsurancelimit.Text = dr("insurancelimit")

            Loop
        End Sub
    End Class
End Namespace
