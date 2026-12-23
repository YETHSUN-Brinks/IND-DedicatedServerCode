<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OTPDetailPopUp.aspx.cs" Inherits="OTP_OTPDetailPopUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function OnClose() {
            if (window.opener != null && !window.opener.closed) {
                window.opener.HideModalDiv();
            }
        }
        window.onunload = OnClose;
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td valign="top">
                <asp:GridView ID="gvDetail" runat="server" AutoGenerateColumns="false" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" BorderColor="#ffffff"
                    GridLines="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="1px"
                    AllowSorting="True">
                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <RowStyle BackColor="White" Font-Italic="true" />
                    <AlternatingRowStyle BackColor="LightGoldenrodYellow" Font-Italic="true" />
                    <EmptyDataTemplate>
                        <asp:Label ID="Label3" runat="server" Text="There is not Record"></asp:Label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:BoundField DataField="personname" HeaderText="Person Name" />
                        <asp:BoundField DataField="mobilenumber" HeaderText="Mobile No" />
                        <asp:BoundField DataField="messagetext" HeaderText="Message Text" />
                        <asp:BoundField DataField="deliveredon" DataFormatString="{0:dd-MM-yyyy hh:mm}" HeaderText="Delivered On" />
                        <asp:BoundField DataField="senton" DataFormatString="{0:dd-MM-yyyy hh:mm}" HeaderText="Sent On" />
                        <asp:BoundField DataField="carrierstatus" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
                <%--<table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Person Name :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblPersonName" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Mobile No :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblMobileNo" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Message :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Sent On :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblSent" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Delivered On :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblDeliver" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Status :
                        </td>
                        <td class="smlheading" valign="top" width="85%">
                            <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>--%>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
