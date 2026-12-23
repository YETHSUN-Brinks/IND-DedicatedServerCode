<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.billcustemail" MasterPageFile="~/MPBASSMain.master"
    CodeFile="billcustemail.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Customer<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Billing Cust<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0">&nbsp;Bill To Cust Email</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="25%">
                            Billing Customer Name</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbillcust" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="S"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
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
                <asp:DataList ID="dlbc" Width="100%" DataKeyField="billtocustomerid" BorderColor="#ffffff"
                    Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None" ShowFooter="true"
                    EnableViewState="True" HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="#ffffff"
                    runat="server">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderTemplate>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="10%">
                                    <asp:HyperLink ID="hladd" AccessKey="A" Visible='<%#Session("IsAddAllowed")%>' runat="server"
                                        ImageUrl="../../../images/new.gif" Text="Add" NavigateUrl="billcustemailid.aspx?flg=1"></asp:HyperLink>
                                </td>
                                <td width="90%">
                                    <asp:LinkButton ID="lbbillcust" runat="server" Text='Billing Customer' CommandArgument="ibbillcust"
                                        CommandName="BillToCustomer" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbillcust" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibbillcust" CausesValidation="False" CommandName="BillToCustomer"
                                        OnClick="SortMe"></asp:ImageButton>
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table id="Parent" runat="server" width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td>
                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td valign="top" width="10%" align="left">
                                                <asp:ImageButton runat="server" Visible=false EnableViewState="False"
                                                    ImageUrl="../../../images/icon-delete.gif" AlternateText="Delete" CommandName="Delete"
                                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                            </td>
                                            <td valign="top" width="75%" align="left">
                                                <asp:Label runat="server" ID="lblbillcust" Visible="True" CssClass="normalTextSmallerBold"
                                                    Text='<%#DataBinder.Eval(Container,"DataItem.BillToCustomer")%>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table cellspacing="2" cellpadding="1" width="90%" align="right" bgcolor="#ffffff"
                                        border="0">
                                        <tr>
                                            <td valign="top">
                                                <asp:DataList ID="dlbc1" DataKeyField="bcustmailid" runat="server" BorderColor="#ffffff" CellSpacing="0"  OnItemCommand="dlbc1_ItemCommand" OnItemDataBound="dlbc1_ItemDataBound"
                                                    DataSource='<%# bindBillToCustDt(DataBinder.Eval(Container.DataItem, "billtocustomerid")) %>'
                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="True" GridLines="Both" >
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr class="normalTextSmallerBold">
                                                                <td valign="top" align="center" width="10%">
                                                                    &nbsp;
                                                                </td>
                                                                <td valign="top" width="5%">
                                                                   
                                                                </td>
                                                                <td valign="top" width="15%">
                                                                    City
                                                                </td>
                                                                <td valign="top" width="30%">
                                                                    ToEmail
                                                                </td>
                                                                <td valign="top" width="30%">
                                                                    CcEmail
                                                                </td>
                                                                 <td valign="top" width="10%">
                                                                   
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" id="child" runat="server" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td align="center" width="10%" valign=top>
                                                                    <asp:Label ID="lblganid1" runat="server" Visible="False" Text='' />
                                                                    <asp:ImageButton runat="server" ImageUrl="../../../images/icon-delete.gif" AlternateText="Delete"
                                                                        CausesValidation="False" ID="cmddel2" CommandName="Delete"  CommandArgument='<%# DataBinder.Eval(Container.DataItem,"bcustmailid")%>'
                                                                         Visible="True"></asp:ImageButton>
                                                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                                                </td>
                                                                <td valign="top" width="5%" align="Left">
                                                                    <asp:Label ID="lblbcustmailid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.bcustmailid")%>' Visible="false" />
                                                                </td>
                                                                <td valign="top" width="15%" align="Left">
                                                                    <asp:Label ID="lblsrcust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.cityname")%>' />
                                                                </td>
                                                                <td valign="top" width="30%" align="Left">
                                                                    <asp:TextBox ID="TextBox1" MaxLength="500" width="95%" TextMode=MultiLine  Rows="3" CssClass="FR2" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.email")%>' style="visibility:visible" />
                                                                    <asp:regularexpressionvalidator id="revemail" Runat="server" CssClass="normalTextSmaller" ControlToValidate="TextBox1"
										                            ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator>
										                            <asp:RequiredFieldValidator ID="rfvemail" runat="server" CssClass="normalTextSmaller" ControlToValidate="TextBox1" ErrorMessage="Please enter email Id" Display="Dynamic"></asp:RequiredFieldValidator>
                                                                </td>
                                                                <td valign="top" width="30%" align="Left">
                                                                    <asp:TextBox ID="TextBox2" MaxLength="500" width="95%" TextMode=MultiLine Rows="3" CssClass="FR2" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.ccemail")%>' style="visibility:visible"/>
                                                                    <asp:regularexpressionvalidator id="Regularexpressionvalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="TextBox2"
										                            ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator>
                                                                </td>
                                                                 <td valign="top" width="10%" align="Left">                                                                   
                                                                     <asp:ImageButton ID="btnupdate" ImageUrl="~/Images/icon-floppy.gif" CommandName='Update'  runat="server"   AlternateText="Update" CausesValidation="False" />
                                                                </td>
                                                            </tr> 
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:DataList>
            </td>
        </tr>
        <tr height="50">
            <td>
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;</td>
                        <td width="60%">
                            <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
                        <td align="right" width="40%">
                            <asp:DropDownList runat="server" ID="ddlpages" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="center" colspan="2">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
