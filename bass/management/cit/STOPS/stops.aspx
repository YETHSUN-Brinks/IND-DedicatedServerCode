<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Stops" MasterPageFile="~/MPBASSMain.master"
    CodeFile="Stops.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Stop Detail </font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
 <script type="text/javascript" >

     function attachphonenuber(stopid, billtocustomerid, billtocustomer, branchid, customerid) {
         //alert(billtocustomerid);
         window.open("attachmobilenumber.aspx?stopid=" + stopid + "&billtocustomerid=" + billtocustomerid + "&billtocustomer=" + billtocustomer + "&branchid=" + branchid + "&customerid=" + customerid, '', 'top=20,left=10,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1350,height=650;');

     }
  </script>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Stop ID</td>
                        <td class="smlheading" valign="top" width="15%">
                            Stop Name</td>
                        <td class="smlheading" valign="top" align="left" width="25%">
                            Billing Customer</td>
                        <td class="smlheading" valign="top" width="15%">
                            Branch</td>
                        <td class="smlheading" valign="top" align="left" width="25%">
                            Customer Name</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:TextBox runat="server" ID="txtstopid" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox runat="server" ID="txtstopname" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid" AutoPostBack="false">
                            </asp:DropDownList></td>
                        <td valign="top">
                            <asp:TextBox ID="txtnetwork" runat="server" Visible="false" CssClass="fr4" MaxLength="50"></asp:TextBox>
                            <asp:DropDownList runat="server" ID="ddlbranch" CssClass="fr2" DataTextField="branchname"
                                AutoPostBack="false" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcitcustomer" runat="server" CssClass="fr4" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Customer Code</td>
                        <td class="smlheading" valign="top" width="15%">
                            Account No</td>
                        <td class="smlheading" valign="top" width="30%">
                            Hierarchy Code  &nbsp;&nbsp; Dealer Code &nbsp;&nbsp; Status</td>
                        <td class="smlheading" valign="top" width="15%">
                            City</td>
                        <td class="smlheading" valign="top" width="15%">
                            State
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox runat="server" ID="txtcustcode" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox runat="server" ID="txtaccno" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox runat="server"  ID="txthrcode" CssClass="fr4"></asp:TextBox>&nbsp;
                             <asp:TextBox runat="server"  Width="84"  ID="txtdealercode" CssClass="fr4"></asp:TextBox>&nbsp;
                            <asp:DropDownList ID="ddlstatus" DataTextField="statusname" DataValueField="statusid"
                                runat="server" CssClass="fr2">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcityname" DataTextField="cityname" DataValueField="cityid"
                                runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlstatename" DataTextField="statename" DataValueField="stateid"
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
                <asp:DataGrid ID="dgcitloc" runat="server" Width="100%" DataKeyField="stopid" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderWidth="0 px"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="120px"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editstops.aspx?flg=1' ImageUrl="../../../images/new.gif"
                                    Visible='<%#Session("IsAddAllowed")%>' AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.stopid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:HyperLink runat="server" ID="hlaccess" ImageUrl="../../../Images/a.gif" ToolTip='Stop Accessories'></asp:HyperLink>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                     <asp:HyperLink runat="server" ToolTip="Assign Mobile Number and Email-Id" Visible="true" ImageUrl="~/Images/mobile.png"
                                    ID="hlattachnumber"></asp:HyperLink> 
                                                                   
                                     <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/Download-512.png"
                                    Visible="true" AlternateText="Download LOI" CommandName="DownloadLOI"
                                    CausesValidation="False" ID="cmdDownloadLOI" Height="24px" ToolTip="Download LOI Document" ></asp:ImageButton>

                                <asp:HyperLink ID="hlTransferStop" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/action_forward.gif" AccessKey="E"></asp:HyperLink>


                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbrachname" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                    CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcustname" runat="server" Text='Stop ID' CommandArgument="ibcustname"
                                    CommandName="stopid" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcustname" CausesValidation="False" CommandName="stopid"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcustname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'
                                    Visible="True" />
                                    <%--'11082016--%>

                                    <asp:Label ID="lblFilname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Loi_name")%>'
                                    Visible="false" /> 
                                    <asp:Label ID="lblFilepath" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Loi_path")%>'
                                    Visible="false" /> 

                                     <asp:Label ID="lblstopid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopid")%>'
                                    Visible="false" /> 
                                    <asp:Label ID="lblbilltocustomerid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomerid")%>'
                                    Visible="false" /> 
                                     <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                    Visible="false" /> 
                                     <asp:Label ID="lblbranchid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'
                                    Visible="false" /> 
                                       <asp:Label ID="lblcustomerid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customerid")%>'
                                    Visible="false" /> 
                                      <%--'11082016--%>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="280px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="280px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbdesc" runat="server" Text='Stop Name' CommandArgument="ibdesc"
                                    CommandName="stopdesc" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibdesc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibdesc" CausesValidation="False" CommandName="stopdesc"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbloc" runat="server" Text='Location' CommandArgument="ibloc"
                                    CommandName="locationname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibloc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibloc" CausesValidation="False" CommandName="locationname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnloc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcityname" runat="server" Text='City' CommandArgument="ibcityname"
                                    CommandName="cityname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcityname" CausesValidation="False" CommandName="cityname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatename" runat="server" Text='Status' CommandArgument="ibstatename"
                                    CommandName="statusname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatename" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibstatename" CausesValidation="False" CommandName="statusname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'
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
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                    HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
