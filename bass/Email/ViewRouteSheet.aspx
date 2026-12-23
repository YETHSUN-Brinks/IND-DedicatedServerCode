<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewRouteSheet.aspx.vb"
    Inherits="Run_RS_RPT_ViewRouteSheet" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Routesheet Report</title>
    <link id="LINK1" href="../Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" border="0" width="100%">
            <tr>
                <td align="left" valign="top" width="100%">
                    <asp:Label ID="hdnrun" runat="server" Text='Route No' Visible="false" />
                    <asp:Panel ID="png" runat="server">
                        <asp:Repeater ID="atm" runat="server">
                            <ItemTemplate>
                                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                    <tr>
                                        <td align="left" valign="top" width="100%">
                                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                                <tr>
                                                    <td width="10%">
                                                        <asp:Label ID="Label1" Font-Bold="true" runat="server" Text='Route No :' Visible="True" /></td>
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblbranchname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="10%">
                                                    </td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label2" Font-Bold="true" runat="server" Text='Run Date :' Visible="True" />
                                                    </td>
                                                    <td width="5%" align="left">
                                                        <asp:Label ID="Label3" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label4" Font-Bold="true" runat="server" Text='Branch :' Visible="True" /></td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label5" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label67" Font-Bold="true" runat="server" Text='Vehicleno :' Visible="True" /></td>
                                                    <td width="25%" colspan="3">
                                                        <asp:Label ID="Label68" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.vehicleno")%>'
                                                            Visible="True" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="10%">
                                                        <asp:Label ID="Label6" Font-Bold="true" runat="server" Text='Crew1 :' Visible="True" /></td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label7" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.fname")%>'
                                                            Visible="True" />
                                                        <asp:Label ID="Label8" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.lname")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="10%">
                                                    </td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label15" Font-Bold="true" runat="server" Text='Crew2 :' Visible="True" /></td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label16" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2fname")%>'
                                                            Visible="True" />
                                                        <asp:Label ID="Label17" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2lname")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label13" Font-Bold="true" runat="server" Text='Gunman1 :' Visible="True" /></td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label14" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.g1fname")%>'
                                                            Visible="True" />
                                                        <asp:Label ID="Label26" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.g1lname")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label22" Font-Bold="true" runat="server" Text='Gunman2 :' Visible="True" /></td>
                                                    <td width="25%" colspan="3">
                                                        <asp:Label ID="Label23" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.g2fname")%>'
                                                            Visible="True" />
                                                        <asp:Label ID="Label25" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.g2lname")%>'
                                                            Visible="True" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="10%">
                                                        <asp:Label ID="Label9" Font-Bold="true" runat="server" Text='Cellno1 :' Visible="True" /></td>
                                                    <td width="10%" align="left" >
                                                        <asp:Label ID="Label10" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cellnumber1")%>' Visible="True" />
                                                    </td>
                                                    <td width="10%">
                                                    </td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label18" Font-Bold="true" runat="server" Text='Cellno2 :' Visible="True" /></td>
                                                    <td width="5%" align="left" >
                                                        <asp:Label ID="Label19" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cellnumber2")%>' Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label20" Font-Bold="true" runat="server" Text='Driver :' Visible="True" /></td>
                                                    <td width="45%" colspan="5">
                                                        <asp:Label ID="Label21" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dfname")%>'
                                                            Visible="True" />
                                                        <asp:Label ID="Label24" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dlname")%>'
                                                            Visible="True" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="10%">
                                                        <asp:Label ID="Label27" Font-Bold="true" runat="server" Text='Start Date :' Visible="True" /></td>
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="Label28" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.starttime"))%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="10%">
                                                    </td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label33" Font-Bold="true" runat="server" Text='End Date :' Visible="True" /></td>
                                                    <td width="5%" align="left">
                                                        <asp:Label ID="Label34" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.endtime"))%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label29" Font-Bold="true" runat="server" Text='Km Out :' Visible="True" /></td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label30" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.kmout"))%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="5%">
                                                    </td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label35" Font-Bold="true" runat="server" Text='Km in :' Visible="True" /></td>
                                                    <td width="25%" colspan="3">
                                                        <asp:Label ID="Label36" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.kmin"))%>'
                                                            Visible="True" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="10%">
                                                        <asp:Label ID="Label31" Font-Bold="true" runat="server" Text='Loader1 :' Visible="True" /></td>
                                                    <td width="10%">
                                                        <asp:Label ID="Label32" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.loader1name")%>'
                                                            Visible="True" />
                                                    </td>
                                                    <td width="10%">
                                                    </td>
                                                    <td width="5%">
                                                        <asp:Label ID="Label37" Font-Bold="true" runat="server" Text='Loader2 :' Visible="True" /></td>
                                                    <td width="65%" colspan="8">
                                                        <asp:Label ID="Label38" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.loader2name")%>'
                                                            Visible="True" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" width="100%">
                                            <asp:Repeater ID="atmdetails" runat="server" DataSource='<%# Session("Itm1")%>'>
                                                <HeaderTemplate>
                                                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                                        <tr>
                                                            <td height="1" bgcolor="black" colspan="13" valign="top">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label1565633" Font-Bold="true" runat="server" Text='ATM ID' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label39" Font-Bold="true" runat="server" Text='Site Name' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label40" Font-Bold="true" runat="server" Text='Service Type' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label41" Font-Bold="true" runat="server" Text='Km' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label42" Font-Bold="true" runat="server" Text='Arr Time' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label43" Font-Bold="true" runat="server" Text='Dep Time' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label44" Font-Bold="true" runat="server" Text='Codes' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label45" Font-Bold="true" runat="server" Text='Close Seal' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label46" Font-Bold="true" runat="server" Text='Audit Count' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label47" Font-Bold="true" runat="server" Text='Liability Amt' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label48" Font-Bold="true" runat="server" Text='Swap Amt' Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label49" Font-Bold="true" runat="server" Text='Repl Amt' Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label50" Font-Bold="true" runat="server" Text='Parcel val' Visible="True" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="1" bgcolor="black" colspan="13" valign="top">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table cellspacing="2" cellpadding="0" border="0" width="100%">
                                                        <tr>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label51" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label52" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label53" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label54" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.km"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label55" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.arrivaltime"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label56" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.departuretime"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label57" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.pin1")%>'
                                                                    Visible="True" />
                                                                <asp:Label ID="Label64" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.pin2")%>'
                                                                    Visible="True" />
                                                                <asp:Label ID="Label65" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.pin3")%>'
                                                                    Visible="True" />
                                                                <asp:Label ID="Label66" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.pin4")%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label58" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.closeseal"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label59" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.auditcount"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label60" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.atmamount"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label61" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.swapamount"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="10%" align="left">
                                                                <asp:Label ID="Label62" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.repleamount"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                            <td width="5%" align="left">
                                                                <asp:Label ID="Label63" runat="server" Text='<%# GetNo(DataBinder.Eval(Container, "DataItem.parcelvalue"))%>'
                                                                    Visible="True" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
