<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Batchlisting.aspx.vb" Inherits="BASS.StopEntry"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Entry&nbsp;</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <script language="javascript" src="../Ajax/JS/52.js"></script>

    <script language="javascript">

    </script>

    <table cellspacing="2" cellpadding="0" border="0" width="100%">
        <tr>
            <td class="smlheading" valign="top" width="25%">
                Branch
            </td>
            <td class="smlheading" valign="top" width="25%">
                From Date
            </td>
            <td class="smlheading" valign="top" width="20%">
                To Date
            </td>
            <td class="smlheading" valign="top" width="20%">
                Batch No</td>
            <td class="smlheading" valign="top" width="10%">
            </td>
            <td>
                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                    DataValueField="branchid">
                </asp:DropDownList>
            </td>
            <td valign="top" align="left" width="20%">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                    ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">                               
                </asp:RegularExpressionValidator>
            </td>
            <td valign="top" align="left" width="20%">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                    ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">
                </asp:RegularExpressionValidator>
            </td>
            <td valign="top" align="left" width="30%">
                <asp:DropDownList ID="ddlbatchno" runat="server" CssClass="fr2" Width="40%" DataTextField="batchnumber"
                    DataValueField="batchnumber">
                </asp:DropDownList>
            </td>
            <td width="10%">
                <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif"
                    AlternateText="Search"></asp:ImageButton>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:DataGrid ID="dgcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" DataKeyField="batchmasterid"
                    BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="15%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="imgbt" runat="server" ToolTip="Add Batch" ImageUrl="~/Images/new.gif"
                                    NavigateUrl="~/BATCH/BatchGenerate.aspx" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:HyperLink runat="server" ID="cmdview" ImageUrl="../images/icon_detail.gif" title="View Details"
                                    Style="cursor: hand" />
                                <asp:HyperLink ID="cmdadd" runat="server" ToolTip="Add Pickup" ImageUrl="~/Images/new.gif" />
                                <asp:HyperLink ID="cmdedit" runat="server" ToolTip="Edit Batch" ImageUrl="~/Images/icon-pencil.gif" />
                                <asp:ImageButton ID="cmddel" runat="server" CommandName="Delete" ToolTip="Cancel Batch"
                                    ImageUrl="~/Images/icon-delete.gif" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbranch" CausesValidation="false" runat="server" Text='Branch'
                                    CommandArgument="ibbranch" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="lbbranch" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbatchid" CssClass="normalTextSmaller" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "batchmasterid")%>'
                                    runat="server" />
                                <asp:Label ID="lblbranchid" CssClass="normalTextSmaller" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "branchid")%>'
                                    runat="server" />
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbatchno" CausesValidation="false" runat="server" Text='Batch No'
                                    CommandArgument="ibbatchno" CommandName="batchnumber" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbatchno" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="lbbatchno" CommandName="batchnumber"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcdpid" Visible="false" CssClass="normalTextSmaller" runat="server" />
                                <asp:Label ID="lblbatchnumber" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "batchnumber")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbatchdate" CausesValidation="false" runat="server" Text='Batch Date'
                                    CommandArgument="ibbatchdate" CommandName="batchdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbatchdate" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="lbbatchdate" CommandName="batchdate"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbatchdate" CssClass="normalTextSmaller" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "batchdate"))%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbatchfromdate" runat="server" Text='From Date' CausesValidation="false"
                                    CommandArgument="ibbatchfromdate" CommandName="batchfromdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbatchfromdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="lbbatchfromdate" CommandName="batchfromdate"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbatchfromdate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "batchfromdate"))%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbatchtodate" runat="server" Text='To Date' CausesValidation="false"
                                    CommandArgument="ibbatchtodate" CommandName="batchtodate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbatchtodate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="lbbatchtodate" CommandName="batchtodate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbatchtodate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "batchtodate"))%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbpikcupcount" runat="server" Text='Total Pickup' CausesValidation="false"
                                    CommandArgument="ibpikcupcount" CommandName="pikcupcount" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibpikcupcount" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="lbpikcupcount" CommandName="pikcupcount" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblpikcupcount" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "pikcupcount")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                <div id="oDiv" style="left: 100px; visibility: hidden; position: absolute; top: 4px;">
                </div>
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
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="100%" valign="bottom">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%">
                                        <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
