<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.routelist" CodeFile="routelist.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;e-Security<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Lock Access<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Close Lock</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function popUpWinLock(fileName) {
            window.open("popup/" + fileName, '', 'top=200,left=200,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=750,height=475;')
            return false;
        }

    </script>

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="10%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            ATM ID
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Run Date
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Run No
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Day
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Route
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Shift
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtatm" Width="85%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtrunno" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtday" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtshift" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
       
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="dailyrunatmid" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="30">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle Width="5%" HorizontalAlign="left" CssClass="grid-edit-column"></ItemStyle>
                            <ItemTemplate>
                                <asp:ImageButton ID="ibedit" runat="server" CausesValidation="False" AlternateText="Close Lock"
                                    ImageUrl="../images/doorin1.gif" Visible='<%# Session("IsCloseRouteAllowed")%>'>
                                </asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrd" runat="server" Text='Branch' CommandArgument="ibrd" CommandName="rundate"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrd" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibrd" CommandName="rundate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                                <asp:Label ID="lblatmoff1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1id")%>'
                                    Visible="false" />
                                <asp:Label ID="lblresp1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rsp1")%>'
                                    Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvehicle" runat="server" Text='Rundate' CommandArgument="ibvehicle"
                                    CommandName="rundate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvehicle" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibvehicle" CommandName="rundate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrundate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                                <asp:Label ID="lblopeninterface" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.openinterfaceid")%>'
                                    Visible="false" />
                                <asp:Label ID="lblcloseinterface" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.closeinterfaceid")%>'
                                    Visible="false" />
                                <asp:Label ID="lbllock" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                    Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrunno" runat="server" Text='Run No' CommandArgument="ibrunno"
                                    CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../Images/up.gif"
                                    Visible="false" CommandArgument="ibrunno" CommandName="runno" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmids")%>'
                                    Visible="False" />
                                <asp:Label ID="lblflmcallid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.flmcallid")%>'
                                    Visible="False" />
                                <asp:Label ID="lbldailyrunatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'
                                    Visible="false" />
                                <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbst" runat="server" Text='Atm ID' CommandArgument="ibst" CommandName="atmnumber"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibst" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="atmnumber" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                                <asp:Label ID="lblcloseseal" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.closeseal")%>'
                                    Visible="false" />
                                <asp:Label ID="lblauditcount" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.auditcount")%>'
                                    Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblt" runat="server" Text='Lock Type' CommandArgument="iblt"
                                    CommandName="locktypecode" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="iblt" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="iblt" CommandName="locktypecode" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbllockcode" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                    Visible="True" />
                                <asp:Label ID="lbllockid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypeid")%>'
                                    Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbslt" runat="server" Text='Call Status' CommandArgument="ibslt"
                                    CommandName="statusname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibslt" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibslt" CommandName="statusname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblsname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbsllt" runat="server" Text='Lock Status' CommandArgument="ibsllt"
                                    CommandName="islockclose" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibsllt" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibsllt" CommandName="islockclose" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblclosest" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                    Visible="True" />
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
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
