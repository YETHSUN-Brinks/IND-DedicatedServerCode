<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HRMasterRun.aspx.vb" Inherits="Run_HolidayRun_HRMasterRun" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body style="margin: 0px;">
    <script language="javascript" type="text/javascript">
        function UserDeleteConfirmation() {
            return confirm("Are you sure you want to delete this ATM from the route?");
        }

        function validation() {
            var Branch = document.getElementById('<%=ddlBranch.ClientID%>').value;
            var RunNo = document.getElementById('<%=ddlRunNo.ClientID %>').value;
            if (Branch == "0") {
                alert("Please select Branch");
                return false;
            }
            if (RunNo == "--Select--") {
                alert("Please select RunNo");
                return false;
            }
            return true;
        }

        function SelectAll(chkVal, idVal, conName) {
            debugger;
            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }
    </script>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   
        <ContentTemplate>
            <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
                <tr>
                    <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                        height="58">
                        <table cellspacing="0" cellpadding="0" border="0" width="100%">
                            <tr>
                                <td width="10%" valign="top">
                                    <asp:Image runat="server" ID="imglogo" />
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
                                                            &nbsp;
                                                        </td>
                                                        <td>
                                                            <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                        </td>
                                                        <td>
                                                            <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                        </td>
                                                        <td>
                                                            <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                        </td>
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
                    <td colspan="2" height="1" bgcolor="#8caee1" style="border-bottom :1px solid black;">
                        <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">
                        <font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;
                        <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">
                        <font face="arial" size="1">&nbsp;E-Routing&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"border="0">&nbsp;
                        Master Run&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;
                        Master Run Creation&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Add Atm To Holiday Run</font>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#8caee1" colspan="2" height="1" valign="top" width="100%">
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td width="50%">
                                    <BA:approveatm ID="approveatm1" runat="server" Visible="true" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div>
                <table id="Table1" class="tan-border" cellspacing="1" cellpadding="1" width="100%"
                    border="0" runat="server">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="100%">
                            <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                <tr>
                                    <td valign="top" align="left" width="10%">
                                        <span style="padding-left: 115px;">Day </span>
                                    </td>
                                    <td valign="top" width="10%">
                                        <asp:DropDownList ID="ddlday" runat="server" CssClass="fr2" AutoPostBack="True" >
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">MON</asp:ListItem>
                                            <asp:ListItem Value="2">TUE</asp:ListItem>
                                            <asp:ListItem Value="3">WED</asp:ListItem>
                                            <asp:ListItem Value="4">THR</asp:ListItem>
                                            <asp:ListItem Value="5">FRI</asp:ListItem>
                                            <asp:ListItem Value="6">SAT</asp:ListItem>
                                            <asp:ListItem Value="7">SUN</asp:ListItem>
                                        </asp:DropDownList>
                                        &nbsp;
                                        <asp:RangeValidator ID="Rangevalidator2" runat="server" 
                                            Display="Dynamic" ErrorMessage="Please select Day" ControlToValidate="ddlday"
                                            Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                                    </td>
                                    <td valign="top" align="center" width="10%">
                                        <span style="padding-left: 100px;">BRANCH </span>
                                    </td>
                                    <td valign="top" width="20%">
                                        <asp:DropDownList ID="ddlBranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                                            DataValueField="branchid" CausesValidation="false" CssClass="fr2">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top" align="center" width="10%">
                                        <span style="padding-left: 50px;">Run No </span>
                                    </td>
                                    <td valign="top" align="left" width="20%">
                                        <asp:DropDownList ID="ddlRunNo" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="12">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                            <asp:Label Text=" Add Atm to Holiday Route" runat="server" Font-Size="Medium" ForeColor="White"
                                ID="Label5"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table cellspacing="2" cellpadding="0" width="100%" border="0">
                                <tr>
                                    <td class="smlheading" valign="top" width="15%">
                                        Billing Customer
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Customer
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Atm Id
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Cust Atm Number
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                                            DataValueField="billtocustomerid" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr4" DataValueField="customerid"
                                            DataTextField="customername" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtCustatm" runat="server" CssClass="fr4"></asp:TextBox>
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" ImageUrl="../../images/search1.gif"
                                            AlternateText="Search"></asp:ImageButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="smlheading" valign="top" width="15%">
                                        Run Type
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Day No
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Run No
                                    </td>
                                    <td class="smlHeading" valign="top" width="15%" >
                                      Machine Type
                                    </td>

                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlRunType" runat="server" CssClass="fr4" DataTextField="runtype"
                                            DataValueField="runtypeid">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlDayNo" runat="server" CssClass="fr2" AutoPostBack="true" >
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">MON</asp:ListItem>
                                            <asp:ListItem Value="2">TUE</asp:ListItem>
                                            <asp:ListItem Value="3">WED</asp:ListItem>
                                            <asp:ListItem Value="4">THR</asp:ListItem>
                                            <asp:ListItem Value="5">FRI</asp:ListItem>
                                            <asp:ListItem Value="6">SAT</asp:ListItem>
                                            <asp:ListItem Value="7">SUN</asp:ListItem>
                                        </asp:DropDownList>
                                        &nbsp;
                                        <asp:RangeValidator ID="Rangevalidator1" runat="server" 
                                            Display="Dynamic" ErrorMessage="Please select Day" ControlToValidate="ddlday"
                                            Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                                    </td>
                                    <td valign="top" >
                                    <asp:DropDownList ID="ddlDailyrun" runat="server" DataTextField="runno"
                                            DataValueField="masterrunid"  ></asp:DropDownList>
                                    
                                    </td>
                                    <td valign="top" >
                                    <asp:DropDownList ID="ddlmachinetype" runat="server" CssClass="fr2"   >
                                     <asp:ListItem Value="0" >--Select--</asp:ListItem>
                                     <asp:ListItem Value="1" >ATM</asp:ListItem>
                                     <asp:ListItem Value="5" >BNA</asp:ListItem>
                                     <asp:ListItem Value="6" >CRM</asp:ListItem>
                                    </asp:DropDownList>
                                    
                                    </td>

                                    <td valign="top" >
                                    <asp:HiddenField ID="Hdnmasterrunid" runat="server" Value="0" />
                                    </td>


                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <%--<tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="White" ID="lblbheader"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="10%">
                            <span class="smlheading">ATM Officer </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="ddlATMOfficer" runat="server" CssClass="fr4" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button runat="server" ID="btnApplytoAll" Text="Apply To ALL" Enabled="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>--%>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                            <div id="dvatm" style="overflow: auto; height: 200px">
                                <asp:DataGrid ID="dgMagrationatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" ShowHeader="true">
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="14px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="35px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="cbatm" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="121px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="121px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbbillcust" runat="server" Text='Billing Customer' CommandArgument="lbbillcust"
                                                    CommandName="customername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblbilltocust"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="121px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="121px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbcust" runat="server" Text='Customer' CommandArgument="ibcust"
                                                    CommandName="customername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblcustname"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmid"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                    Visible="True" />
                                                <asp:HiddenField ID="hndAtmid" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                                    runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="false">
                                            <HeaderStyle HorizontalAlign="left" Width="221px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="221px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmsite" runat="server" Text='ATM Site' CommandArgument="lbatmsite"
                                                    CommandName="atmsite"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmsite"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="True">
                                            <HeaderStyle HorizontalAlign="left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkServiceType" runat="server" Text='Service Type' CommandArgument="iservicetype"
                                                    CommandName="landmarkname"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlServicetype" runat="server" DataTextField="servicetype"
                                                    DataValueField="servicetypeid">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnklocktype" runat="server" Text='Lock Type' CommandArgument="ilocktype"
                                                    CommandName="locktype"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbllocktype"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                                    Visible="True" />
                                             <asp:HiddenField ID="HdnMachinetype" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.stoptypeid") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td width="100%" colspan="2">
                            <table cellspacing="1" cellpadding="1" width="100%">
                                <tr>
                                    <td valign="top" align="left" width="10%">
                                        <asp:Button ID="btnsubmit" runat="server" AccessKey="S" Text="Submit" OnClientClick="return validation()"
                                            Visible="false"></asp:Button>&nbsp;&nbsp;
                                       <%-- <input id="Button1" onclick="cancelme('../mr/mr.aspx')" accesskey="C" type="button"
                                            value="Back" name="lbsubmit" runat="server" visible="false">--%>
                                    </td>
                                    <td valign="top" align="left" width="10%">
                                    </td>
                                    <td width="45%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                            <asp:Label ID="Label1" Text=" Atm List Belong to Holiday Route" runat="server" Font-Size="Medium"
                                ForeColor="White"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="right" width="100%" bgcolor="#ffffff" colspan="2">
                            <div id="Div1">
                                <asp:DataGrid ID="dgMagrationViewatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="False">
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="Center" Width="20px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle CssClass="grid-edit-column" Width="20px"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.masterrunatmid")%>'></asp:Label>
                                                <%--<asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-pencil.gif"
                                                    AlternateText="Delete" CommandName="Edit" CausesValidation="False" ID="ImageButton1">
                                                </asp:ImageButton>--%>
                                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-delete.gif"
                                                    AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" OnClientClick="if (!UserDeleteConfirmation()) return false;" >
                                                </asp:ImageButton>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="121px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="121px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbbillcustviewtest" runat="server" Text='Billing Customer' CommandArgument="lbbillcust"
                                                    CommandName="customername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblbilltocustomer" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="121px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="121px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbcustview" runat="server" Text='Customer' CommandArgument="ibcust"
                                                    CommandName="customername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblcustview"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatmidview" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmidview"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="false">
                                            <HeaderStyle HorizontalAlign="left" Width="20px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="20px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmsiteview" runat="server" Text='ATM Site' CommandArgument="lbatmsite"
                                                    CommandName="atmsite"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmaddressview"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="false">
                                            <HeaderStyle HorizontalAlign="left" Width="30px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="30px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkAtmOfficerview" runat="server" Text='Route' CommandArgument="lbAtmOfficer"
                                                    CommandName="routeno"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblAtmofficeview" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="True">
                                            <HeaderStyle HorizontalAlign="left" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkServiceTypeview" runat="server" Text='Service Type' CommandArgument="iservicetype"
                                                    CommandName="landmarkname"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblservicetype"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnklocktypeview" runat="server" Text='Lock Type' CommandArgument="ilocktype"
                                                    CommandName="locktype"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbllocktypeview1"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                                    Visible="True" />
                                                <asp:HiddenField ID="HdnMachinetype" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.stoptypeid") %>' />  
                                                <asp:HiddenField ID="hndDailyRunId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.masterrunid")%>' />
                                                <asp:HiddenField ID="hndDailyRunAtmId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.masterrunatmid")%>' />
                                                <asp:HiddenField ID="hndAtmidView" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                                    runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                        </td>
                    </tr>
                </table>
		 <table cellspacing="1" cellpadding="1" width="100%">
                     <caption>
                     <tr>
                     <td valign="top" align="Center" width="1%">
                         <input ID="Button1" runat="server" accesskey="C" name="lbsubmit" 
                             onclick="cancelme('../mr/mr.aspx')" type="button" value="Exit" 
                             visible="false">
                         </input>
                      </td>
                         </tr>
                     </caption>
                </table>

            </div>
        </ContentTemplate>
   
    </form>
</body>
</html>
