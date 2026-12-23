<%@ Page Language="VB" AutoEventWireup="false" CodeFile="approveHO.aspx.vb" Inherits="BASS.approveHO" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link id="Link1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <title>Approve Multiple Hand Over Stops</title>
    <script type="text/javascript" language="javascript">
        function Validation(DGName,ObjMessage1)
        {            
	        var chkcheck = false;
	        var i;
	        for (i=0; i < document.forms[0].elements.length; i++)
	        {
	            if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1))
        	    {
		            if (document.forms[0].elements[i].checked)
		            {
					    chkcheck = true;		
				    }
	            }
	        }
    	    
	        if (!chkcheck)
	        {
			    alert(ObjMessage1)
			    return false;
		    }		    
		}
		
		
		function SelectAll(CheckBoxControl,DGName) 
        {
            if (CheckBoxControl.checked == true) 
            {
                var i;
                for (i=0; i < document.forms[0].elements.length; i++) 
                {
                    if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) 
                    {
                        document.forms[0].elements[i].checked = true;
                    }
                }
            } 
            else 
            {
                var i;
                for (i=0; i < document.forms[0].elements.length; i++) 
                {
                    if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) 
                    {
                        document.forms[0].elements[i].checked = false;
                    }
                }
            }
        }

    </script>
</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0">
                    <asp:Label runat="server" ID="lbltitle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td valign="top" colspan="0">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td class="smlheading" valign="top" width="25%">
                                Billing Customer </td>
                            <td class="smlheading" valign="top" width="25%">
                                City</td>
                            <td class="smlheading" valign="top" width="25%">
                                Stop ID
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                Stop Name
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="25%">
                                <asp:DropDownList ID="ddlbillingcust" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
                                <asp:DropDownList ID="ddlcityname" DataTextField="cityname" DataValueField="cityid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
                                <asp:TextBox runat="server" ID="txtstopid" CssClass="fr4"></asp:TextBox>
                            </td>
                            <td valign="top" width="25%">
                                <asp:TextBox runat="server" ID="txtstopname" CssClass="fr4"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="25%">
                                Branch
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                Customer
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="25%">
                            <asp:DropDownList runat="server" ID="ddlbranch" AutoPostBack="true" CssClass="fr2" DataTextField="branchname"
                                    DataValueField="branchid">
                                </asp:DropDownList>
                                
                            </td>
                            <td valign="top" width="25%">
                                <asp:DropDownList ID="ddlcustomer" DataTextField="customername" DataValueField="customerid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
                            </td>
                            <td valign="top" width="25%">
                                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                    AlternateText="Search" AccessKey="S"></asp:ImageButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="1" colspan="0" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td height="1" colspan="0" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td align="left" height="300" valign="top" colspan="0" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgapprovestop" runat="server" Width="100%" DataKeyField="stopid"
                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                        BorderWidth="0 px" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkall" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                        <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbdesc" runat="server" Text='Stop Name' CommandArgument="ibdesc"
                                        CommandName="stopdesc" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibdesc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibdesc" CausesValidation="False" CommandName="stopdesc"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbtakeoverdate" runat="server" Text='TakeOver Date' CommandArgument="ibtakeoverdate"
                                        CommandName="takeoverdate" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibtakeoverdate" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibtakeoverdate" CausesValidation="False" CommandName="takeoverdate"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbltakoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# SetDate(DataBinder.Eval(Container, "DataItem.takeoverdate"))%>'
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
                <td valign="top" width="100%" colspan="0">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td width="50%" align="right">
                                <input type="submit" runat="server" accesskey="A" id="btnsubmit" value="Submit"  />
                            </td>
                            <td width="5%">
                                <input type="submit" runat="server" accesskey="A" id="btnSubmitexit" value="Submit & Exit" />
                            </td>
                            <td width="45%" align="left">
                                <asp:Button ID="btncancel" runat="server" Text="Cancel" OnClientClick="javascript:window.close();" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" class="normalTextSmallerBold" align="center">
                                &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblmessage" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" align="center">
                    <!--#Include virtual="../../../includes/hotkeylist.inc"-->
                </td>
            </tr>
            <tr height="100%">
                <td align="center">
                    <asp:Label ID="lblcr" Text="(c) Copyright Brinks Arya India Pvt. Ltd." Font-Names="arial"
                        Font-Size="Smaller" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
