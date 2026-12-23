<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TodaysRoute.aspx.vb" Inherits="BASS.TodaysRoute" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Todays Generated Routes</title>
    <link rel="stylesheet" type="text/css" href="../../Css/Styles.css">

    <script language="javascript">
   
    </script>

</head>
<body bottommargin="0" topmargin="0" leftmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td class="smlheading" valign="top" width="25%" align="center">
                    Run Date</td>
                <td class="smlheading" valign="top" width="25%" align="left">
                    Route</td>
                <td class="smlheading" valign="top" width="25%" align="center">
                    Branch
                </td>
                <td class="smlheading" valign="top" width="15%" align="left">&nbsp;&nbsp;&nbsp;&nbsp;
                    Completed
                </td>
                <td width="10%">
                </td>
            </tr>
            <tr>
                <td class="smlheading" valign="top" width="25%">&nbsp;&nbsp;
                    <asp:TextBox ID="txtrundate" runat="server" Width="80%" CssClass="fr2"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmallerBold"
                        ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                        ErrorMessage=" Date Format(DD/MM/YYYY)" Display="Dynamic">
                    </asp:RegularExpressionValidator>
                </td>
                <td valign="top" width="25%">
                    <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>
                    <asp:RangeValidator ID="rgvroute" runat="server" CssClass="normalTextSmallerBold"
                        ControlToValidate="txtroute" Display="Dynamic" Type="Integer" MinimumValue="0"
                        MaximumValue="99999" ErrorMessage="Please enter only nos"></asp:RangeValidator></td>
                <td class="smlheading" valign="top" width="20%">
                    <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" DataValueField="branchid"
                        CssClass="fr2">
                    </asp:DropDownList>
                </td>
                <td class="smlheading" valign="top" width="15%">&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlcompleted" runat="server" CssClass="fr2">
                        <asp:ListItem Value="-1">--Select--</asp:ListItem>
                        <asp:ListItem Value="0">No</asp:ListItem>
                        <asp:ListItem Value="1">Yes</asp:ListItem>
                    </asp:DropDownList></td>
                <td width="10%">
                    <asp:Label ID="lblsearch" runat="server" Visible="false"></asp:Label>
                    <asp:ImageButton ID="ibsearch" runat="server" ImageUrl="../../Images/search1.gif"
                        AccessKey="s"></asp:ImageButton></td>
            </tr>
           <tr>
                <td height="1" colspan="5" valign="top" bgcolor="#ffffff">
                    <img src="../../images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="5" bgcolor="#000000" valign="top">
                <img src="../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        </table>
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="3">
                    <asp:DataGrid ID="dgnowroute" runat="server" Width="100%" DataKeyField="dailyrunid"
                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="true" PageSize="25">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbrd" runat="server" Text='Run Date' CommandArgument="ibrd" CommandName="rundate"
                                        OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrd" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibrd" CommandName="rundate" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrundate1" CssClass="normalTextSmaller" runat="server" Text='<%# ConvertFormatDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                        CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbrt" runat="server" Text='Route No' CommandArgument="ibrt" CommandName="routeno"
                                        OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrt" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibrt" CommandName="routeno" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcom" runat="server" Text='Completed' CommandArgument="ibcom"
                                        CommandName="isclose" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcom" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="lbcom" CommandName="isclose" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblisclose" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid></td>
            </tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <input id="btnclose" accesskey="c" type="button" causesvalidation="false" value="Close"
                        onclick="window.close();" runat="server" name="btnclose" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
