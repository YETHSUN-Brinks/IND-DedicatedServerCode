<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rsDataNotExist.aspx.vb"
    Inherits="BASS.rsDataNotExist" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
     <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0">
                <asp:Label ID="lbltitle" runat="server">CBR Data Entry Not Done</asp:Label></td>
        </tr> 
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="dailyrunatmid" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmnumber" runat="server" Text='Atm Number' CommandArgument="ibrd"
                                    CommandName="atmnumber" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmnumber" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmnumber" CommandName="atmnumber" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Billing Customer' CommandArgument="ibbilltocustomer"
                                    CommandName="billtocustomer" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibbilltocustomer" CommandName="billtocustomer"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="7%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                    CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                    Visible="false" CommandArgument="ibcustomername" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                    Visible="true" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbservicetype" runat="server" Text='Service Type' CommandArgument="ibservicetype"
                                    CommandName="servicetype" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibservicetype" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="servicetype" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                    Visible="True"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="LblText"  CssClass="normalTextSmaller" runat="server"  ForeColor="red" Text="Please complete CBR entry of above atm." Font-Size="Medium"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="CmdBack" Text="Back" OnClientClick="javascript:window.history.back(1); return false;" runat="server" />
            </td>
        </tr>
    </table>
</asp:Content>
