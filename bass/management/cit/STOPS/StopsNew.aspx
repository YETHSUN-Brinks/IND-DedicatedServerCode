<%@ Page Language="VB" AutoEventWireup="false" CodeFile="StopsNew.aspx.vb" Inherits="BASS.StopsNew"  %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Edit Stop</title>
    <link href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />

    <script language="javascript" type="text/javascript">
    var DEL_MSG="Do You want to delete this record?";
    var ROLLBACK_MSG="Do You want to rollback this record?";
    var APPROVE_MSG="Do You want to approve this record?";
    
        function OpenWindow(Path)
        {
            window.open(Path,'','top=110,left=100,toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=575;')
            return false;
        }
        function OpenWindow1(Path)
        {
            window.open(Path,'','top=150,left=225,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=400,height=300;')
            return false;
        }
        
        function OpenWindow2(Path)
        {
            window.open(Path,'','top=150,left=225,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=700,height=350;')
            return false;
        }
        
        function getconfirm(MSG)
	    {
		    if (confirm(MSG)==true)
			    return true;
		    else 
			    return false;
	    }
	
    </script>

</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td>
                                <asp:Image runat="server" ID="imglogo" ImageUrl="~/Images/logo.gif" Height="58" Width="80" />
                            </td>
                            <td width="100%">
                                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                    <tr>
                                        <td width="100%" align="center">
                                            <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tr>
                                                    <td width="70%">
                                                        &nbsp;</td>
                                                    <td>
                                                        <a href="#" runat="server" id="athelp" title="Help">Help</a></td>
                                                    <td>
                                                        <a href="#" title="Contact" runat="server" id="atcontact">Contact</a></td>
                                                    <td>
                                                        <a href="../../../logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a></td>
                                                    <td class="li">
                                                        <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                        </b>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="1" bgcolor="#0066cc" colspan="2" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td colspan="0" valign="top" width="30%">
                                <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                    border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
                                        alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                        border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                            border="0">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                                border="0">&nbsp;Stop Detail </font>
                            </td>
                            <td colspan="0" width="70%"><BA:approveatm id="approveatm1" visible=True runat=server /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" bgcolor="#0066cc" height="1">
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
                                <asp:TextBox ID="txtnetwork" runat="server" Visible="false" CssClass="fr2" MaxLength="50"></asp:TextBox>
                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlbranch" CssClass="fr2" DataTextField="branchname"
                                    DataValueField="branchid">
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
                            <td class="smlheading" valign="top" width="15%">
                                Hierarchy Code &nbsp;&nbsp; Status</td>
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
                                <asp:TextBox runat="server" ID="txthrcode" CssClass="fr4"></asp:TextBox>&nbsp;
                                <asp:DropDownList ID="ddlstatus" DataTextField="statusname" DataValueField="statusid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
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
                    <asp:DataGrid ID="dgstop" runat="server" Width="100%" DataKeyField="stopid" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderWidth="0 px"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="14%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="14%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:ImageButton ID="imgapproveTOmul" runat="server" EnableViewState="true" ImageUrl="../../../images/approve2.gif"
                                        Visible="true" AlternateText="ApproveTOmul" CommandName="ApproveTOmul" ToolTip="Approve Multiple TakenOver Stop"
                                        CausesValidation="False" OnClientClick="return OpenWindow('approveTO.aspx');"></asp:ImageButton>
                                    <asp:ImageButton ID="imgapproveHOmul" runat="server" EnableViewState="true" ImageUrl="../../../images/approve.gif"
                                        Visible="true" AlternateText="ApproveHOmul" CommandName="ApproveHOmul" ToolTip="Approve Multiple HandOver Stop"
                                        OnClientClick="return OpenWindow('approveHO.aspx');" CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgrejectTOmul" runat="server" EnableViewState="true" ImageUrl="../../../images/delete_16x16.gif"
                                        Visible="true" AlternateText="RejectTOmul" CommandName="RejectTOmul" ToolTip="Reject Multiple TakenOver Stop"
                                        OnClientClick="return OpenWindow('RejectTO.aspx');" CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgrejectHOmul" runat="server" EnableViewState="true" ImageUrl="../../../images/icon_Terminate.gif"
                                        Visible="true" AlternateText="RejectHOmul" ToolTip="Reject Multiple HandOver Stop"
                                        CommandName="RejectHOmul" CausesValidation="False" OnClientClick="return OpenWindow('RejectHO.aspx');">
                                    </asp:ImageButton>
                                    <asp:ImageButton ID="imgaddHOmul" runat="server" EnableViewState="true" ImageUrl="../../../images/note_new.gif"
                                        Visible="true" AlternateText="AddHoMul" CommandName="AddHoMul" ToolTip="Add Multiple HandOver Stop"
                                        OnClientClick="return OpenWindow('AddHO.aspx');" CausesValidation="False"></asp:ImageButton>
                                    <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editstops.aspx?flg=1' ToolTip="Add New Stop"
                                        ImageUrl="../../../images/new.gif" Visible="true" AccessKey="A"></asp:HyperLink>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.stopid")%>'></asp:Label>
                                    <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../../../Images/icon_detail.gif"
                                        Visible="true" AlternateText="Detail" ToolTip="View Details" CommandName="Detail"
                                        CausesValidation="False" ID="imgdetail"></asp:ImageButton>
                                    <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../../../images/icon-delete.gif"
                                        Visible="true" AlternateText="Delete" CommandName="Delete" CausesValidation="False"
                                        ID="cmddel"></asp:ImageButton>
                                    <asp:HyperLink ID="hledit" runat="server"   Visible="true" ImageUrl="../../../images/icon-pencil.gif"
                                        NavigateUrl="~/management/cit/STOPS/editstops.aspx?flg=2" AccessKey="E"></asp:HyperLink>
                                        <!--<asp:ImageButton ID="ibedit" runat="server"  EnableViewState="true" ImageUrl="../../../images/icon-pencil.gif"
                                        Visible="true" AlternateText="Edit" CommandName="Edit" ToolTip="Edit Stop"
                                         CausesValidation="False"></asp:ImageButton>-->
                                    <asp:ImageButton ID="imgaddHO" runat="server"  EnableViewState="true" ImageUrl="../../../images/note_new.gif"
                                        Visible="true" AlternateText="AddHo" CommandName="AddHo" ToolTip="Add HandOver Stop"
                                         CausesValidation="False"></asp:ImageButton>
                                         <asp:ImageButton ID="imgeditHO" runat="server" EnableViewState="true" ImageUrl="../../../images/edit_16x16.gif"
                                        Visible="false" AlternateText="EditHo" CommandName="EditHo" ToolTip="Edit HandOver Stop"
                                         CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgrejectTO" runat="server" EnableViewState="true" ImageUrl="../../../images/delete_16x16.gif"
                                        Visible="true" AlternateText="RejectTO" CommandName="RejectTO" ToolTip="Reject TakenOver Stop"
                                        CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgrejectHO" runat="server" EnableViewState="true" ImageUrl="../../../images/icon_Terminate.gif"
                                        Visible="true" AlternateText="RejectHO" ToolTip="Reject HandOver Stop" CommandName="RejectHO"
                                        CausesValidation="False" ></asp:ImageButton>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbrachname" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                        CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                        Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                        Visible="True" />
                                        <asp:Label ID="lblisapproved" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isApproved")%>'
                                        Visible="false" />
                                        <asp:Label ID="lblisrejected" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isRejected")%>'
                                        Visible="false" />
                                        <asp:Label ID="lblishandoverrequest" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.ishandoverrequest")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbstopname" runat="server" Text='Stop ID' CommandArgument="ibstopname"
                                        CommandName="stopname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibstopname" CausesValidation="False" CommandName="stopname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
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
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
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
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbstatusname" runat="server" Text='Status' CommandArgument="ibstatusname"
                                        CommandName="statusname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstatusname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibstatusname" CausesValidation="False" CommandName="statusname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatusname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbTOdate" runat="server" Text='TO Date' CommandArgument="ibTOdate"
                                        CommandName="handoverdate" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibTOdate" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibTOdate" CausesValidation="False" CommandName="handoverdate"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblTOdate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.takeoverdate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbHOdate" runat="server" Text='HO Date' CommandArgument="ibHOdate"
                                        CommandName="handoverdate" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibHOdate" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibHOdate" CausesValidation="False" CommandName="handoverdate"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblHOdate" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.handoverdate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Right" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" HorizontalAlign="Right" Width="8%"></ItemStyle>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgapproveTO" runat="server" EnableViewState="true" ImageUrl="../../../images/approve2.gif"
                                        Visible="true" AlternateText="ApproveTO" CommandName="ApproveTO" ToolTip="Approve TakenOver Stop"
                                        CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgapproveHO" runat="server" EnableViewState="true" ImageUrl="../../../images/approve.gif"
                                        Visible="true" AlternateText="ApproveHO" ToolTip="Approve HandOver Stop" CommandName="ApproveHO"
                                        CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="imgrollback" runat="server" EnableViewState="true" ImageUrl="../../../images/callback.gif"
                                        Visible="true" AlternateText="RollBack" ToolTip="RollBack Stop" CommandName="RollBack"
                                        CausesValidation="False"></asp:ImageButton>
                                    <asp:Label ID="lblstatusid"  runat="server"  Visible="false"  Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'></asp:Label>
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
    </form>
</body>
</html>
