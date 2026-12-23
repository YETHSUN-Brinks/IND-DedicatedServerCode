<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Message.aspx.vb" Inherits="Message" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Message Page</title>
    <link id="Link1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <div>
            <table border="0" width="100%" cellpadding="0" cellspacing="0">
                <tr height="175">
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td width="100%" class="tableHeaderText" align="left" bgcolor="#117fc0">
                        <asp:Label runat="server" ID="lbltitle"></asp:Label>
                    </td>
                </tr>
                <tr height="100">
                    <td>
                        <table border="0" cellpadding="1" cellspacing="1" width="100%">
                            <tr>
                                <td width="10%">
                                    &nbsp;</td>
                                <td width="80%">
                                    <table width="100%" cellpadding="1" cellspacing="1" border="0">
                                        <asp:Repeater ID="rptr" runat="server">
                                            <HeaderTemplate>
                                                <tr>
                                                    <td width="25%" style="font-weight: bold; font-size: 11px; color: #117fc0; border-bottom: #000000 1px solid;
                                                        border-top: #000000 1px solid; font-family: Verdana, Arial, Helvetica, sans-serif"
                                                        bgcolor="#eeeeee">
                                                        Stop Name
                                                    </td>
                                                    <td width="25%" style="font-weight: bold; font-size: 11px; color: #117fc0; border-bottom: #000000 1px solid;
                                                        border-top: #000000 1px solid; font-family: Verdana, Arial, Helvetica, sans-serif"
                                                        bgcolor="#eeeeee">
                                                        Stop Desc
                                                    </td>
                                                    <td width="50%" style="font-weight: bold; font-size: 11px; color: #117fc0; border-bottom: #000000 1px solid;
                                                        border-top: #000000 1px solid; font-family: Verdana, Arial, Helvetica, sans-serif"
                                                        bgcolor="#eeeeee">
                                                        Message
                                                    </td>
                                                </tr>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td width="25%">
                                                        <asp:Label ID="lblstopname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'></asp:Label>
                                                    </td>
                                                    <td width="25%">
                                                        <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'></asp:Label>
                                                    </td>
                                                    <td width="50%">
                                                        <asp:Label ID="lblmessage" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.message")%>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                            <AlternatingItemTemplate>
                                                <tr bgcolor="#eeeeee">
                                                    <td width="25%">
                                                        <asp:Label ID="lblstopname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'></asp:Label>
                                                    </td>
                                                    <td width="25%">
                                                        <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'></asp:Label>
                                                    </td>
                                                    <td width="50%">
                                                        <asp:Label ID="lblmessage" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.message")%>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </AlternatingItemTemplate>
                                        </asp:Repeater>
                                    </table>
                                </td>
                                <td width="10%">
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="1" cellspacing="1" width="100%">
                            <tr>
                                <td width="40%" align="right">
                                    <asp:Button ID="btnclose" runat="server" OnClientClick="javascript:window.close();" Text="Close" />
                                </td>
                                <td width="20%" align="center">
                                    <input type="button" runat="server" name="btnback" id="btnback" onclick="javascript:history.back();" value="Back" />
                                </td>
                                <td width="40%">&nbsp</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
