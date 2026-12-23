<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.drmultipleamt" CodeFile="drmultipleamt.aspx.vb" %>

<html>
<head>
    <title>Update Multiple Amount</title>
    <meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
    <meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
    <meta content="JavaScript" name="vs_defaultClientScript">
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
    <link href="../../css/styles.css" type="text/css" rel="stylesheet">
    <!--#Include virtual="../../js/global.js" -->


</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <tr>
                <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                    <img src="../../images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td valign="top">
                    <table cellspacing="2" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td class="smlheading" valign="top" width="20%">Run Date</td>
                            <td class="smlheading" valign="top" width="20%">Run No</td>
                            <td class="smlheading" valign="top" width="20%">Branch</td>
                            <td class="smlheading" valign="top" width="20%">Customer</td>
                            <td width="20%">
                                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                                </asp:TextBox>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtrunno" Width="75%" runat="server" CssClass="fr2">
                                </asp:TextBox>
                            </td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                    DataValueField="branchid" AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlcst" runat="server" CssClass="fr2" DataTextField="customername"
                                    DataValueField="customerid">
                                </asp:DropDownList>
                            <td width="20%">
                                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                    AlternateText="Search" AccessKey="s"></asp:ImageButton>
                            </td>
                        </tr>
                    </table>
                </td>
                <tr>
                    <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                        <img src="../../images/0x0.gif" border="0" height="1"></td>
                </tr>
            <tr>
                <td height="1" colspan="2" bgcolor="#000000" valign="top">
                    <img src="../../images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgatm" DataKeyField="dailyrunatmid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="false" PageSize="25">
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="20%" CssClass="grid-header"  VerticalAlign="Middle"></HeaderStyle>
                                 <ItemStyle Width="10%" CssClass="grid-first-item" VerticalAlign="Middle" HorizontalAlign="Left"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                        CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller" Visible="true" Text='<%#DataBinder.Eval(Container, "DataItem.branchname")%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                             <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Middle">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbrundate" runat="server" Text='Run Date' CommandArgument="ibrunno"
                                        CommandName="rundate" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrundate" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                        Visible="false" CommandArgument="ibrundate" CommandName="rundate" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrundate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Middle">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbrunno" runat="server" Text='Run No' CommandArgument="ibrunno"
                                        CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                        Visible="false" CommandArgument="ibrunno" CommandName="runno" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="30%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="30%" CssClass="grid-first-item" VerticalAlign="Middle">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbvehicle" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                        CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibcustomername" CommandName="customername" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Middle">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbst" runat="server" Text='ATM Number' CommandArgument="ibst" CommandName="atmnumber"
                                        OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibst" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibst" CommandName="atmnumber" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblst" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <FooterStyle Wrap="true" HorizontalAlign="Left" Width="15%" VerticalAlign="Middle">
                                </FooterStyle>
                                <ItemStyle HorizontalAlign="Left" Width="75px" CssClass="grid-first-item" VerticalAlign="Top">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbedt" runat="server" Text='Atm Amt' CommandArgument="ibedt"
                                        CommandName="atmamount" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibedt" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibedt" CommandName="atmamount" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="lbledt" CssClass="normalTextSmaller" MaxLength="10" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmamount")%>'
                                        Visible="True" Width="90%" />
                                </ItemTemplate>
                                <FooterTemplate>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr>
                <td align="center" >
                    <input runat="server" id="ibsubmit" name="Submit" value="Update"  type="submit" />&nbsp;&nbsp;&nbsp; 
                    <input runat="server" id="ibsubmitexit" name="ibsubmitexit" value="Update & Exit"  type="submit" />&nbsp;&nbsp;&nbsp; 
                    <input runat="server" id="btnclose" name="btnclose" value="Close"  type="button" onclick="javascript:window.close();" />     
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                        DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
