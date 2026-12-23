<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AnnexureInfo.aspx.vb" Inherits="BASS.AnnexureInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Stop Feasibility Information</title>
    <link href="../Css/styles.css" type="text/css" rel="stylesheet" />
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form2" method="post" runat="server">
    <table cellspacing="1" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td valign="top" width="80%">
                <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="center" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="background: gray; color : White;font-weight:bold  " >
                            <asp:Label ID="lblheader1" Text="Customer Feasibility Information" Font-Size="Small"  Font-Bold="true"
                                runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="100%">
                            <table width="100%" border="0">
                                <tr>
                                    <td valign="top" align="left" class="boldText" width="30%">
                                        Client Name:
                                    </td>
                                    <td valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblClientName"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Address:
                                    </td>
                                    <td valign="top" class="boldText" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblAddress"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Cash Pickup Limit:
                                    </td>
                                    <td valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblLimit"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        On/Beat Call:
                                    </td>
                                    <td valign="top" class="boldText" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblOnCall"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Requested Date:
                                    </td>
                                    <td valign="top" class="boldText" >
                                        <asp:Label runat="server" ID="lblRequestDt"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="background: gray; color : White;font-weight:bold  " >
                                        <asp:Label ID="lblheader2" Text="Brinks Feasibility Information" Font-Size="Small" Font-Bold="true"
                                            runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Feasible:
                                    </td>
                                    <td valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblFeasible"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        CL/BCL:
                                    </td>
                                    <td valign="top" class="boldText" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblCLBCL"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Service Type:
                                    </td>
                                    <td valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblServiceType"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        KM:
                                    </td>
                                    <td align="left" valign="top" class="boldText" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblKM"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Sol ID:
                                    </td>
                                    <td align="left" valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblSolId"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Agency Limit:
                                    </td>
                                    <td valign="top" class="boldText" bgcolor="#eeeeee">
                                        <asp:Label runat="server" ID="lblAgencyLimit"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" class="boldText" align="left" width="30%">
                                        Charges:
                                    </td>
                                    <td valign="top" class="boldText">
                                        <asp:Label runat="server" ID="lblCharges"></asp:Label>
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
                        <td width="100%" colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" align="center" colspan="2">
                            <input type="button" value="Close Window" onclick="window.close()" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <%--<tr>
            <td align="center" width="100%" colspan="2">
                <!--#include File="../includes/footer.inc"-->
            </td>
        </tr>--%>
    </table>
    </form>
</body>
</html>
