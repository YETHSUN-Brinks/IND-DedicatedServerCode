<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atminfo" CodeFile="atminfo.aspx.vb" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Atm Information</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="../../../css/styles.css" type="text/css" rel="stylesheet">
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0" width="100%">
    <form id="Form1" method="post" runat="server">
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td valign="top" width="80%">
                <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="center" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="50%">
                            <table class="tan-border" width="100%" border="0">
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label15" runat="server">Branch Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" class="normalTextSmallerBold" width="50%">
                                        Branch:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblcashbranch"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label5" runat="server">ATM Customer Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Bill to Customer:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblBillcustomer"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Service Customer:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblservicecustomer"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Switch:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblswitch"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        B.A.ATM Id:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblbaatmid"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Customer Atm Id:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblcustatmid"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Address:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbladdress"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label6" runat="server">ATM Location Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Location:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbllocation"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Landmark:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbllandmark"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        ATM Site:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblatmsite"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        City:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblcity"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Pin Code:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblpincode"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        TelephoneNo.:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbltele"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Fax No.:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblfaxno"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Time Zone:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lbltz"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label7" runat="server">Important Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Route No:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblrouteno"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Dist K.M.:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbldistkm"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Nearest Atm:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblnratmid"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Nr.Atm Dist K.M.:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblnratmdist"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        grouting status:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblGroutingstatus"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Response Zone:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblrz"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        within munciple limit:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblwithinmunlim"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        TAT Remark:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbltatremark"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        open24x7:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblopen24x7"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Site:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblsite"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        VIP Site:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" >
                                        <asp:Label runat="server" ID="lblISVIP"></asp:Label>
                                    </td>
                                </tr>

                                    <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        DropBox Cheque Pickup :
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblDbCheque"></asp:Label>
                                    </td>
                                </tr>


                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label14" runat="server">Consumables Details</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Journal Printer:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbljournalprinter"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Receipt Printer Type:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblrecieptprintertype"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Ribbon:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblRibbon"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Depository Option:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbldipositoryoption"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="50%">
                            <table class="tan-border" width="100%" border="0">
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label8" runat="server">ATM Machine Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Atm Mfr :
                                    </td>
                                    <td valign="top" bgcolor="#eeeeee" align="left" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblatmfr"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Tech Company:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbltechcomp"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Model:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblatmmodel"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Model Series:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblmodelseries"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Machine Sr.No:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblmachsrno"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="lbltranxmodel1" runat="server" Text="Tranx Model:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lbltranxmodel"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label1" runat="server" Text="Stop Type:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblStoptype"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="hidebnatype" runat="server">
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label16" runat="server" Text="BNA/CRM Machine Type:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblBnamachinetype"></asp:Label>
                                    </td>
                                </tr>
                                <tr >
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label17" runat="server" Text="ATM Insurance Limit:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblinsurancelimit"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label3" runat="server" Text="UPS At Site:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblupsatsite"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label4" runat="server" Text="AC At Site:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblacatsite"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label11" runat="server" Text="No Of AC at site:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblNoofac"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label12" runat="server" Text="UPS Make:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblUPsMake"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="Label13" runat="server" Text="UPS Serial Number:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblUpssrno"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Machine Type:
                                    </td>
                                    <td valign="top" align="left" bgcolor="#eeeeee" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblmachinetype"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Alarm Company:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lblalarmcomp"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Alarm:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblalarm"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Alert Monitored Call:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblalertcall"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label2" runat="server">OTC Lock Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Upper Lock Type:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbllocktype"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Upper Lock Sr. No:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lbllocksr"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Lower Lock Type:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbllowerlocktype"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Lower Lock Sr.No:
                                    </td>
                                    <td align="left" valign="top" class="normalTextSmallerBold">
                                        <asp:Label runat="server" ID="lbllowerlocksrno"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label9" runat="server">ATM Service Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="lblstatusdate" runat="server" Text="Taken Over Date:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lbltodate"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Handed Over Date:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblHandedOverDt">-</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Atm Reason:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblatmreason"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Service Group:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblservicegrp"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Status:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblstatus"></asp:Label>
                                    </td>
                                </tr>
								 <tr>
                                    <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                        Cassette Type:
                                    </td>
                                    <td valign="top" align="left" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblcassette"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                        <asp:Label ID="Label10" runat="server">Other Information</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Feeder Branch:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblFeederBranch"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Within days:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblwithinday"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        <asp:Label ID="lblglhead1" runat="server" Text="GL Head:"></asp:Label>
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblglhead"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        Remarks:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblremakrs"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        added by:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lbladdedby"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        added on:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lbladdedon"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        last modified by:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblmodifiedyby"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                        last modified on:
                                    </td>
                                    <td valign="top" class="normalTextSmallerBold" align="left">
                                        <asp:Label runat="server" ID="lblmodifiedon"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td width="100%" colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" align="center" colspan="2">
                            <input type="button" value="Close Window" onclick="window.close()">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <!--#include File="../../../includes/footer.inc"-->
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
