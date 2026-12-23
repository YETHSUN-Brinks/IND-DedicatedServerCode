<%--<%@ Page Language="VB" AutoEventWireup="false" CodeFile="displaylockstatus.aspx.vb" MasterPageFile="~/MPBASSMain.master" 
    Inherits="BASS.displaylockstatus" %>--%>
    <%@ Page Language="VB" AutoEventWireup="false" CodeFile="displaylockstatus.aspx.vb" Inherits="BASS.displaylockstatus" %>
    <%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Pre Lock Status</title>
    <link id="Link1" href="../Css/Styles.css" runat="server" rel="Stylesheet" type="text/css" />
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="form1" runat="server">
<%--<asp:content id="Content1" contentplaceholderid="CPH1" runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></font> 
						
</asp:content>--%>
<%--<asp:content id="Content2" contentplaceholderid="CPH2" runat="Server"> --%>
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <tr>
                <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td valign="top"  class="tableHeaderText" width="100%" >
                    <asp:Panel ID="pnlsearch" runat="server" Visible="true">
                        <table cellspacing="2" cellpadding="0" border="0" width="100%">
                            <tr>
                                <td class="smlheading" valign="top" width="20%">
                                    Branch
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    Date
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    Atm Number
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    Lock Type
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    System
                                </td>
                                <td width="40%">
                                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                            <td class="smlheading" valign="top" width="20%">
                                    <asp:DropDownList ID="ddlbranch" Width="180px" runat="server" DataValueField="branchid" DataTextField="branchname"></asp:DropDownList>
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    <asp:TextBox ID="txtdate" runat="server" Width="80PX"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmallerBold"  Display="None" ErrorMessage="Please enter proper Date(DD/MM/YYYY)." ControlToValidate="txtdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                                </td>
                                <td class="smlheading" valign="top" width="10%">
                                    <asp:TextBox ID="txtatmnumber" runat="server" Width="100PX"></asp:TextBox>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:DropDownList ID="ddllocktype" runat="server">
                                        <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="CENCON" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SNG" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:DropDownList ID="ddlsystem" runat="server">
                                        <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="eRouting" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="eCall" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td width="40%">
                                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                        AccessKey="S"></asp:ImageButton>
                                        &nbsp;
                                    <asp:Button ID ="CmdHome" Text ="Home" runat="server" />
                                        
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
                        BorderStyle=Ridge CellPadding="2" CellSpacing="1" Font-Names="verdana" BorderWidth="0 px"
                        AllowSorting="True" BorderColor="#e1e1e1" AllowPaging="true">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="20%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="20%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbbranchname" runat="server" Text="Branch"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbllbbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="10%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-first-item"
                                    Width="10%"></ItemStyle>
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
                                    Width="8%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="8%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbdatee" runat="server" Text="Date"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.transactiondate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="5%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="5%"></ItemStyle>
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
                                    Width="5%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="5%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbrspid" runat="server" Text="RSPID"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrspid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rspid")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="8%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="8%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbdispid" runat="server" Text="DISP.ID"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldispid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dispid")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="8%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="8%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblocktype" runat="server" Text="Lock Type"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbllocktype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktype")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="5%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="5%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbsystem" runat="server" Text="System"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblsystem" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.systemname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="10%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="10%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbreturndesc1" runat="server" Text="Transaction"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblreturndesc1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Transactiontype")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"
                                    Width="21%"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"
                                    Width="21%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbreturndesc" runat="server" Text="Lock Status"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblreturndesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.returndesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>                             
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr><td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" runat="server" CssClass="normalTextSmallerBold" DisplayMode="List" EnableClientScript="True"
                        HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <%--<td valign="top" colspan="2" align="center">
                    <!--#Include virtual="../includes/hotkeylist.inc"-->
                </td>--%>
            </tr>
        </table>
        
       <%--</asp:content>--%>
       
</form>
</body>
</html>
