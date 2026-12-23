<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="frmeodlisting.aspx.vb" Inherits="BASS.frmeodlisting" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Cash Processing Disc.&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">

        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="32%">Branch
                        </td>
                        <td class="smlheading" valign="top" width="30%">From EOD Date
                        </td>
                        <td class="smlheading" valign="top" width="30%">To EOD Date
                        </td>
                        <td width="10%">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="18%">
                            <asp:DropDownList ID="ddlbranch" runat="server" Width="100%" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" width="10%">
                            <asp:TextBox ID="txtfromeoddate" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top" width="10%">
                            <asp:TextBox ID="txttoeoddate" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td width="10%" align="center">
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
                <asp:DataGrid ID="dgeod" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField="eodid">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>

                            <ItemTemplate>
                                <asp:HyperLink runat="server" ImageUrl="~/Images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>'
                                    ID="hldelete"></asp:HyperLink>

                                <asp:HiddenField ID="hdneodid" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "eodid")%>' />
                                <asp:HiddenField ID="hdnisrollbackiconvisible" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "isRollbackIconVisible")%>' />

                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="15%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch' CausesValidation="false"
                                    CommandArgument="ibbranchname" CommandName="billtocustomer" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbeoddate" runat="server" Text='EOD Date' CausesValidation="false"
                                    CommandArgument="ibeodate" CommandName="eoddate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibeoddate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibeoddate" CommandName="eoddate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbleoddate" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "eoddate")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbgeneratedon" runat="server" Text='Generated On' CausesValidation="false"
                                    CommandArgument="ibgeneratedon" CommandName="generatedon" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibgeneratedon" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibgeneratedon" CommandName="generatedon" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblgeneratedon" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "generatedon")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbisRollbacked" runat="server" Text='Rollbacked' CausesValidation="false"
                                    CommandArgument="ibisRollbacked" CommandName="isRollbacked" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibisRollbacked" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibisRollbacked" CommandName="isRollbacked" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblisRollbacked" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "isRollbacked")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="15%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrollbackedBy" runat="server" Text='Rollbacked By' CausesValidation="false"
                                    CommandArgument="ibrollbackedBy" CommandName="rollbackedBy" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrollbackedBy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibrollbackedBy" CommandName="rollbackedBy" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrollbackedBy" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "rollbackedBy")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrollbackedon" runat="server" Text='Rollbacked On' CausesValidation="false"
                                    CommandArgument="ibrollbackedon" CommandName="rollbackedon" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrollbackedon" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibrollbackedon" CommandName="rollbackedon" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrollbackedon" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "rollbackedon")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtimeinterval" runat="server" Text='Time Interval' CausesValidation="false"
                                    CommandArgument="ibtimeinterval" CommandName="timeinterval" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibtimeinterval" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibtimeinterval" CommandName="timeinterval" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltimeinterval" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "timeinterval")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="18%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="18%" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrollbackremarks" runat="server" Text='Rollback Remarks' CausesValidation="false"
                                    CommandArgument="ibrollbackremarks" CommandName="rollbackremarks" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrollbackremarks" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibrollbackremarks" CommandName="rollbackremarks" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrollbackremarks" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "rollbackremarks")%>'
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
