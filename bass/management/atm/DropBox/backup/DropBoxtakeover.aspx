<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.DropBoxtakeover" CodeFile="DropBoxtakeover.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>

<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Handed Over Approval</font>

</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <%--<input id="datetimepicker" type="text" />--%>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <%--<asp:TextBox ID="txtdatetimepicker" runat="server" ReadOnly="true"></asp:TextBox>
                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/icon-calendar.gif" runat="server" />--%>
                <asptool:CalendarExtender ID="CalendarExtender1" runat="server" 
                    DaysModeTitleFormat="dd/MM/yyyy" Format="dd/MM/yyyy"
                    PopupButtonID="txtHandedoverDate" TargetControlID="txtHandedoverDate">
                </asptool:CalendarExtender>
                <asptool:CalendarExtender ID="CalendarExtender2" runat="server" 
                    DaysModeTitleFormat="dd/MM/yyyy" Format="dd/MM/yyyy"
                    PopupButtonID="txtKeyRecDate" TargetControlID="txtKeyRecDate">
                </asptool:CalendarExtender>
                <asptool:CalendarExtender ID="CalendarExtender3" runat="server" 
                    DaysModeTitleFormat="dd/MM/yyyy" Format="dd/MM/yyyy"
                    PopupButtonID="txtTakenOverDate" TargetControlID="txtTakenOverDate">
                </asptool:CalendarExtender>

                <table cellspacing="2" cellpadding="0" border="0">
                    <tr>
                        <td class="smlheading" valign="top">
                            Atm Id
                        </td>
                        <td class="smlheading" valign="top">
                            Hand Over Date
                        </td>
                        <td class="smlheading" valign="top">
                            Take Over Date
                        </td>
                        <td class="smlheading" valign="top">
                            Key Rec Date
                        </td>
                        <td class="smlheading" valign="top" align="left">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" align="left">
                            Billing Customer
                        </td>
                        <td class="smlheading" valign="top" align="left">
                            Customer
                        </td>
                        <td>
                            Status
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="15%">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtHandedoverDate" runat="server" CssClass="fr4"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="rgtxthandedoverdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtHandedoverDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage="Please enter proper ATM Handed Over date Ex. 01/02/2005" Display="Dynamic">*</asp:RegularExpressionValidator>
                        </td>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtTakenOverDate" runat="server" CssClass="fr4"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="rgtxttakenoverdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtTakenOverDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage="Please enter proper ATM Taken Over date Ex. 01/02/2005" Display="Dynamic">*</asp:RegularExpressionValidator>
                        </td>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtKeyRecDate" runat="server" CssClass="fr4"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="rgtxtkeyrecdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtKeyRecDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage="Please enter proper Key Recieve date Ex. 01/02/2005" Display="Dynamic">*</asp:RegularExpressionValidator>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" AutoPostBack="true" runat="server" CssClass="fr4"
                                DataTextField="branchname" DataValueField="branchid" Width="150px">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td valign="top" width="15%">
                            <asp:DropDownList ID="ddlbilltocustomer" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                runat="server" CssClass="fr4" Width="150px">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td valign="top" width="15%">
                            <asp:DropDownList ID="ddlbank" DataTextField="customername" DataValueField="customerid"
                                runat="server" CssClass="fr4" Width="150px">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Take over request" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Handed over request" Value="4"></asp:ListItem>
                                <asp:ListItem Text="In Active" Value="10"></asp:ListItem>
                                <asp:ListItem Text="Rejected" Value="9"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td valign="top" width="20%">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="atmdbid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" Height="50px"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editDropBoxtakeover.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" Visible='<%#ViewState("isNewTakeOverAllowed")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmdbid")%>'></asp:Label>
                                <asp:Label ID="lblstatusid" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.statusid")%>'
                                    Visible="false"></asp:Label>
                                <asp:ImageButton ID="btnEdit" CommandName="edit" CommandArgument='<%#DataBinder.Eval(Container, "DataItem.atmdbid")%>'
                                    ToolTip="Hand Over" runat="server" Visible='<%#ViewState("isTakeOverEditAllowed") %>'
                                    ImageUrl="~/Images/icon-pencil.gif" />
                                <asp:ImageButton ID="btnHandOver" CommandName="handover" CommandArgument='<%#DataBinder.Eval(Container, "DataItem.atmdbid")%>'
                                    ToolTip="Hand Over" runat="server" Visible='<%#ViewState("isHandOverAllowed") %>'
                                    ImageUrl="~/Images/exit.ICO" />
                                <asp:ImageButton ID="btnApprove" CommandName="approve" CommandArgument='<%#DataBinder.Eval(Container, "DataItem.atmdbid")%>'
                                    ToolTip="Approve" runat="server" ImageUrl="~/Images/approve2.gif" />
                                <asp:ImageButton ID="btnReject" CommandName="reject" CommandArgument='<%#DataBinder.Eval(Container, "DataItem.atmdbid")%>'
                                    ToolTip="Reject" runat="server" ImageUrl="~/Images/icon_Terminate.gif" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblStatus" runat="server" Text='Status' CommandArgument="ibstatus"
                                    CommandName="statusid" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatus" runat="server" ImageUrl="../../../images/up.gif"
                                    Visible="false" CausesValidation="False" ></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text="" CssClass="normalTextSmaller"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                    CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="branchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbilltocustomername" runat="server" Text='Billing Customer' CommandArgument="ibbilltocustomer"
                                    CommandName="billtocustomer" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbilltocustomer" CausesValidation="False" CommandName="billtocustomer"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblgdbillcustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                    CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcustomername" CausesValidation="False" CommandName="customername"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="isreject" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container, "DataItem.isrejected") %>'></asp:Label>
                                <asp:Label ID="lbldgcustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                    CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmid" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtakenover" runat="server" Text='Taken Over Date' CommandArgument="ibtakenover"
                                    CommandName="takeoverdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtakenover" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibtakenover" CausesValidation="False" CommandName="takeoverdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltakenoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# getdate(DataBinder.Eval(Container, "DataItem.takeoverdate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbkeyrec" runat="server" Text='Key Recieve Date' CommandArgument="ibkeyrec"
                                    CommandName="keyrecievedate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibkeyrec" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibkeyrec" CausesValidation="False" CommandName="keyrecievedate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblkeyrecdate" CssClass="normalTextSmaller" runat="server" Text='<%# getdate(DataBinder.Eval(Container, "DataItem.keyRecieveDate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbhandedover" runat="server" Text='Hand Over Date' CommandArgument="ibhandedover"
                                    CommandName="handoverdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibhandedover" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibhandedover" CausesValidation="False" CommandName="handoverdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblhandedoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# getdate(DataBinder.Eval(Container, "DataItem.handoverdate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:BoundColumn DataField="atmreason" HeaderText="Atm Reason">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item normalTextSmaller">
                            </ItemStyle>
                        </asp:BoundColumn>
                        <asp:BoundColumn DataField="Remarks" HeaderText="Remarks">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item normalTextSmaller">
                            </ItemStyle>
                        </asp:BoundColumn>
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
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" CssClass="normalTextSmaller"
                    EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True">
                </asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please enter ATM Handed Over date in (dd-mm-yyyy)"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2" width="100%">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
