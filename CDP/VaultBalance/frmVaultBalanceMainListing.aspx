<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="frmVaultBalanceMainListing.aspx.vb" Inherits="BASS.frmVaultBalanceMainListing" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Rule&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">

        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">Billing Customer
                        </td>
                        <td class="smlheading" valign="top" width="13%" style="padding-left: 10px;">Branch
                        </td>
                        <td class="smlheading" valign="top" width="7%" style="padding-left: 10px;">From Date
                        </td>

                        <td class="smlheading" valign="top" width="7%" style="padding-left: 10px;">To Date  </td>

                        <td width="40%">&nbsp;
                        </td>
                    </tr>
                    <tr>

                        <td valign="top" width="20%">
                            <asp:DropDownList ID="ddlbilltocust" runat="server" Width="100%" DataTextField="billtocustomer" DataValueField="billtocustomerid" Enabled="false" Style="font-weight: bold;">
                                <asp:ListItem Text="NKGSB" Value="71" Selected="True"></asp:ListItem>
                            </asp:DropDownList>
                        </td>


                        <td valign="top" width="25%" style="padding-left:10px;">
                            <asp:DropDownList ID="ddlbranch" runat="server" Width="100%" DataTextField="branchname" DataValueField="branchid" Enabled="true" Style="font-weight: bold;">
                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
								<asp:ListItem Text="MUMBAI BYCULLA" Value="6"></asp:ListItem>
								<asp:ListItem Text="PUNE" Value="32" ></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td valign="top" width="7%" style="padding-left: 10px;">
                            <asp:TextBox ID="txtFromdate" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top" width="7%" style="padding-left: 10px;">
                            <asp:TextBox ID="txtTodate" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td width="40%" align="center">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                AccessKey="s"></asp:ImageButton>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                        </td>

                    </tr>
                </table>
            </td>
        </tr>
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
                <asp:DataGrid ID="dgVaultEntry" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField="vaultid">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="7%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl="/cdp/vaultbalance/Frmvaultentry.aspx"
                                    ImageUrl="../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>

                            </HeaderTemplate>

                            <ItemTemplate>

                                <asp:HyperLink runat="server" ID="hldiscrepancy"></asp:HyperLink>
                                
                                 <asp:LinkButton runat="server" ID="ViewDataEntry" OnClick="ViewDataEntry" Visible="true" 
    CommandArgument='<%# Eval("vaultid").ToString() + "," + Convert.ToString(Eval("vaultdate")) + "," + Convert.ToString(Eval("branchid")) %>'>
    <img src="../Images/Eye.png" style="height:15px; cursor:pointer;" alt="ViewDataEntry"/>
</asp:LinkButton>
                                <asp:LinkButton runat="server" ID="ViewMis" OnClick="ViewMis" Visible="true" CommandArgument='<%# Eval("vaultdate") %>'> <img src="../Images/icon_detail.gif" style="height:15px; cursor:pointer;" alt="ViewMis"/>  </asp:LinkButton>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                <asp:HiddenField ID="hdnvaultid" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "vaultid")%>' />


                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Billing Customer' CausesValidation="false"
                                    CommandArgument="ibbilltocustomer" CommandName="billtocustomer" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibbilltocustomer" CommandName="billtocustomer" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="15%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch Name' CausesValidation="false"
                                    CommandArgument="ibbranchname" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvaultdate" runat="server" Text='Vault Date' CausesValidation="false"
                                    CommandArgument="ibvaultdate" CommandName="vaultdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvaultdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvaultdate" CommandName="vaultdate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvaultdate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vaultdate")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvaultOpening" runat="server" Text='Opening' CausesValidation="false"
                                    CommandArgument="ibvaultOpening" CommandName="vaultOpening" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvaultOpening" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvaultOpening" CommandName="vaultOpening" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvaultOpening" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vaultOpening")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvaultIn" runat="server" Text='Pickup' CausesValidation="false"
                                    CommandArgument="ibvaultIn" CommandName="vaultIn" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvaultIn" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvaultIn" CommandName="vaultIn" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvaultIn" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickup")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvaultOut" runat="server" Text='Delivery/Deposit' CausesValidation="false"
                                    CommandArgument="ibvaultOut" CommandName="vaultOut" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvaultOut" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvaultOut" CommandName="vaultOut" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvaultOut" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DeliveryDeposit")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvaultClosing" runat="server" Text='Closing' CausesValidation="false"
                                    CommandArgument="ibvaultClosing" CommandName="vaultClosing" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvaultClosing" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvaultClosing" CommandName="vaultClosing" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvaultClosing" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vaultClosing")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
                <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
