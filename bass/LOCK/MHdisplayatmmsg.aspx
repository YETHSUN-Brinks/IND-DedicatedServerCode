<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MHdisplayatmmsg.aspx.vb" Inherits="BASS.MHdisplayatmmsg"
    Title="Atm Status" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Atm Status Page</title>
    <link href="../Css/Styles.css" runat="server" rel="Stylesheet" type="text/css" />
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <tr>
                <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td valign="top" bgColor="#117fc0" class="tableHeaderText" >
                    <asp:Panel ID="pnlsearch" runat="server" Visible="false">
                        <table cellspacing="2" cellpadding="0" border="0" width="100%">
                            <tr>
                                <td class="smlheading" valign="top" width="10%">
                                    Status
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    Lock Type
                                </td>
                                <td width="80%">
                                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                            </tr>
                            <tr>
                                <td valign="top" width="10%">
                                    <asp:DropDownList ID="ddlstatus" runat="server">
                                        <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Open In eCall" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Reassign" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Last Combination" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Sucessfully Open" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="Error" Value="5"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:DropDownList ID="ddllocktype" runat="server">
                                        <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="CENCON" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SNG" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td width="80%">
                                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                        AccessKey="S"></asp:ImageButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                </td>
                <tr>
                    <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                        <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
                </tr>
            <tr>
                <td height="1" colspan="2" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgatm" runat="server" Width="100%" DataKeyField="dailyrunatmid"
                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="False">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="10%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="10%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbbranchname" runat="server" Text="Branch"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbllbbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cashbranchname")%>'
                                        Visible="True" />
                                      <%--<asp:Label ID="lblflag" CssClass="normalTextSmaller" Visible=false runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.flag")%>' />--%>
                                       <asp:Label ID="lbllocktype" CssClass="normalTextSmaller" Visible=false runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktype")%>'/>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="13%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item"
                                    Width="13%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbatmnumber" runat="server" Text="Atm Number"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="10%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="10%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbrundate" runat="server" Text="Run Date"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrundate" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rundate")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="10%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="10%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbrunno" runat="server" Text="Run No"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="57%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="57%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lberrdesc" runat="server" Text="Err Desc."></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblerrdesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.errdesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                        HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" align="center">
                    <!--#Include virtual="../includes/hotkeylist.inc"-->
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
