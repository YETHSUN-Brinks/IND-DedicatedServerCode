<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.stopinfo" CodeFile="stopinfo.aspx.vb" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Stop Information</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="../../../css/styles.css" type="text/css" rel="stylesheet">
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td valign="top" width="80%">
                    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td class="tableHeaderText" align="center" bgcolor="#117fc0" colspan="2">
                                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td width="50%">
                                <table class="tan-border" width="100%" border="0">
                                    <tr>
                                        <td valign="top" align="left" class="normalTextSmallerBold" width="50%">
                                            Branch Name:</td>
                                        <td valign="top" class="normalTextSmallerBold">
                                            <asp:Label runat="server" ID="lblbranchname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" class="normalTextSmallerBold" width="50%">
                                            Branch Code:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblbranchcode"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Service Customer:</td>
                                        <td valign="top" class="normalTextSmallerBold" >
                                            <asp:Label runat="server" ID="lblservicecustomer"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Bill To Customer:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblbilltocustomer"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Stop Id:</td>
                                        <td valign="top" class="normalTextSmallerBold">
                                            <asp:Label runat="server" ID="lblstopid"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Stop Name:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblstopname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Location:</td>
                                        <td valign="top" class="normalTextSmallerBold" >
                                            <asp:Label runat="server" ID="lbllocationname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Address:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lbladdress"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Landmark:</td>
                                        <td valign="top" class="normalTextSmallerBold">
                                            <asp:Label runat="server" ID="lbllandmark"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            City:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblcity"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            State:</td>
                                        <td valign="top" class="normalTextSmallerBold" >
                                            <asp:Label runat="server" ID="lblstate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Pin Code:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblpincode"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            TelephoneNo.:</td>
                                        <td valign="top" class="normalTextSmallerBold" >
                                            <asp:Label runat="server" ID="lbltele"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Mobile.:</td>
                                        <td valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblmobile"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Route No:</td>
                                        <td valign="top" class="normalTextSmallerBold">
                                            <asp:Label runat="server" ID="lblrouteno"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="50%">
                                <table class="tan-border" width="100%" border="0">
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Dist K.M.:</td>
                                        <td valign="top" class="normalTextSmallerBold">
                                            <asp:Label runat="server" ID="lbldistkm"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="50%" class="normalTextSmallerBold">
                                            Status:</td>
                                        <td valign="top" align="left" class="normalTextSmallerBold" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblstatus"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Service Type:</td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" >
                                            <asp:Label runat="server" ID="lblservicetype"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Service Group:</td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblservicegrp"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            Service Sub Group:</td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" >
                                            <asp:Label runat="server" ID="lblservicesubgrp"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="lblstatusdate" runat="server" Text="Taken Over Date:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lbltodate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label1" runat="server" Text="Hand Over Date:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left">
                                            <asp:Label runat="server" ID="lblhodate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label2" runat="server" Text="Taken Over Added By:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lbltoaddedbyname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label3" runat="server" Text="Taken Over Added On:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left">
                                            <asp:Label runat="server" ID="lbltoaddedondate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label4" runat="server" Text="Taken Over Approved By:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lbltoapprovedbyname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label5" runat="server" Text="Taken Over Approved On:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left">
                                            <asp:Label runat="server" ID="lbltoapprovedondate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label6" runat="server" Text="Hand Over Added By:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblhoaddedbyname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label8" runat="server" Text="hand Over Added On:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left">
                                            <asp:Label runat="server" ID="lblhoaddedondate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label10" runat="server" Text="Hand Over Approved By:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left" bgcolor="#eeeeee">
                                            <asp:Label runat="server" ID="lblhoapprovedbyname"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" class="normalTextSmallerBold" align="left" width="50%">
                                            <asp:Label ID="Label12" runat="server" Text="Hand Over Approved On:"></asp:Label></td>
                                        <td valign="top" class="normalTextSmallerBold" align="left">
                                            <asp:Label runat="server" ID="lblhoapprovedondate"></asp:Label>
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
