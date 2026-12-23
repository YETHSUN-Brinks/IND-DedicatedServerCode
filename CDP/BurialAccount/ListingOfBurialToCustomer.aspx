<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListingOfBurialToCustomer.aspx.cs" MaintainScrollPositionOnPostback="true"  Inherits="BurialAccount_ListingOfBurialToCustomer" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title></title>
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
     <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet"/>
        <script type="text/javascript">
      function Validate() {

            var isValid = false;
          
            isValid = Page_ClientValidate("g1");

//            if (isValid) {

//                isValid = Page_ClientValidate('g2');

//            }

           // alert(isValid);
            return isValid;
        
        }
        </script>
</head>
<body topmargin="0" leftmargin="0" bottommargin ="0" rightmargin="0">

    <form id="form1" runat="server">
 
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
    <tr><td> <asptool:ToolkitScriptManager ID="toolkit1" runat="server">
    </asptool:ToolkitScriptManager></td></tr>
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="../images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" valign="top">
                            <asp:Image runat="server" ID="imglogo" ImageUrl="~/Images/logo.gif" />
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
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr >
            <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0"  width="100%">
                    <tr>
                        <td colspan="2" align="left"  valign="top">
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
                                <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="ListingOfBurialToCustomer.aspx" title="Home">Listing Customer</a></font>
                        </td>
                        <td >
                            <%--<BA:approveatm ID="Approveatm1"  Visible ="true" runat="server"/>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
      <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td bgcolor="#ffffff" width="80%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td align="center">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">

        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                         <td class="smlheading" valign="top" width="20%">
                           Billing Customer :
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                           Provisional/Actual:
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                           Burial From Date :
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                           Burial To Date :
                        </td>
                       
                        <td class="smlheading" valign="top" width="20%">
                           
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="23%">
                          <asp:DropDownList ID="ddlBillToCustomer" runat="server" CssClass="fr2" Width="90%"
                                DataTextField="Billtocustomer" DataValueField="Billtocustomerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="23%">
                          <asp:DropDownList ID="ddl_prov_actual" runat="server" CssClass="fr2" Width="90%"  >
                              <asp:ListItem Selected="True" Text ="Actual" Value=0></asp:ListItem>
                              <asp:ListItem Text ="Provisional" Value=1></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <%--mm/dd/yyyy   ValidationExpression="^([0]\d|[1][0-2])\/([0-2]\d|[3][0-1])\/([2][01]|[1][6-9])\d{2}(\s([0-1]\d|[2][0-3])(\:[0-5]\d){1,2})?$"--%>
                        <td valign="top" align="left" width="23%">
                            <asp:TextBox ID="fromBurialdate" runat="server" ValidationGroup="g1" CssClass="fr2" Height="15px"
                                Width="75px" MaxLength="10"> </asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="fromBurialdate" TargetControlID="fromBurialdate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionfrompickupdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="fromBurialdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" ValidationGroup="g1" Display="Dynamic"> </asp:RegularExpressionValidator>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator1" Display ="Dynamic" ValidationGroup="g1" SetFocusOnError ="true"  runat="server" CssClass="normalTextSmaller" ControlToValidate="fromBurialdate" ErrorMessage="Please Enter From Pickup Date !!" ></asp:RequiredFieldValidator>
                        </td>
                          <td valign="top" align="left" width="23%">
                            <asp:TextBox ID="toburialdate" runat="server" ValidationGroup="g1" CssClass="fr2" Height="15px"
                                Width="75px" MaxLength="10"> </asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender2" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="toburialdate" TargetControlID="toburialdate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressiontopickupdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="toburialdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" ValidationGroup="g1" Display="Dynamic"> </asp:RegularExpressionValidator>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display ="Dynamic" ValidationGroup="g1" SetFocusOnError ="true"  runat="server" CssClass="normalTextSmaller" ControlToValidate="toburialdate" ErrorMessage="Please Enter To Pickup Date!!" ></asp:RequiredFieldValidator>
                        </td>
                      
                        <td valign="top" align="left" width="23%">
                            <asp:Button ID="btnSearch" runat="server" ValidationGroup="g1" CssClass="fr2" 
                                Width="75px"  Height="20px"
                                Text="Search" OnClientClick="return Validate()" onclick="btnSearch_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="middle"  bgcolor="#ffffff">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblTitleParentGridburialtocustomer" class="smlheading"   Style="margin-left: 400px ;  font-weight:bold " runat="server"
                    Text="BillToCustomerWise Pickup Stops"></asp:Label>
            </td>
        </tr>

        <tr>
            <td height="1" colspan="2"  valign="top">
                <asp:Button ID="btnActualburial" runat="server" PostBackUrl="../BurialAccount/BurialToCustomer.aspx" Text="Add Actual Burial" />
                &nbsp;&nbsp;
                <asp:Button ID="btnProvisionalBurial" runat="server" 
                    PostBackUrl="../BurialAccount/ProvisionalBurialtoCust.aspx"  
                    Text="Add Provisional Burial" />
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
              <div style=" max-height: 300px; overflow: auto">
                <asp:GridView ID="GridListBurialtoCustomer"  Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="false" runat="server" 
                      onrowdatabound="GridListBurialtoCustomer_RowDataBound" onsorting="GridListBurialtoCustomer_Sorting" 
                    >
                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <EmptyDataTemplate>No Record Exist!!</EmptyDataTemplate>
                    <Columns>
                          
                        <asp:TemplateField>
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header" Width="1%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                 <asp:ImageButton   PostBackUrl="../BurialAccount/BurialToCustomer.aspx"  Visible ="false"   ID='ImgAddNew'  runat="server" ToolTip="Add"   ImageUrl="../images/new.gif" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                 <asp:ImageButton runat="server" EnableViewState="true" ToolTip="Actual Burial" ImageUrl="../Images/icon-pencil.gif"
                                   AlternateText="Edit" CommandName="Edit" Visible = "false"   PostBackUrl='<%# "../BurialAccount/BurialToCustomer.aspx?hid="+Eval("Headerid") %>'  CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                   <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../Images/icon-pencil.gif"
                                   AlternateText="Edit" CommandName="Edit" Visible = "false" ToolTip ="Provisional Burial"   PostBackUrl='<%# "../BurialAccount/ProvisionalBurialtoCust.aspx?hid="+Eval("Headerid") %>'  CausesValidation="False" ID="imgProv_burial"></asp:ImageButton>
                                      <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../Images/convert.png"
                                   AlternateText="Convert in Actual" CommandName="Convert" Visible = "false" ToolTip ="Convert from Provisional to Actual"   PostBackUrl='<%# "../BurialAccount/BurialProvisionalToActual.aspx?hid="+Eval("Headerid") %>'  CausesValidation="False" ID="imageConvert"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <%-- <asp:TemplateField  HeaderText="Branch"   SortExpression="branchname" >
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px"   CssClass="grid-header"
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                               
                                <asp:Label ID="lblbranchid" Visible ="false"  runat="server" Text='<%# Eval("branchid") %>'></asp:Label>
                                <asp:Label ID="lblbranchname" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("branchname") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField  HeaderText="BillToCustomer"   SortExpression="billtocustomer" >
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px"   CssClass="grid-header"
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblbilltocustomer" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("Billtocustomer") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Burial Date"   SortExpression="burialdate">
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px"   CssClass="grid-header"
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblBurialdate" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("Burialdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Burial Amount" HeaderStyle-Wrap="True" SortExpression="burialamount">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblBurialAmount" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("burialamount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                        <asp:TemplateField HeaderText="Pickup Deposit Slip Amt" SortExpression="pickupamount_depslip" >
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" 
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                               
                              <asp:Label ID="lblPickupDepAmt" runat="server" class="amt" CssClass="normalTextSmaller" Text='<%# Eval("pickupamount_depslip") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <asp:TemplateField HeaderText="Actual Pickup Amount" SortExpression="pickupamount_phy" >
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" 
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                               
                              <asp:Label ID="lblActualPickupAmount" runat="server" class="amt" CssClass="normalTextSmaller" Text='<%# Eval("pickupamount_phy") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Shortages"  SortExpression="Shortages">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" 
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblShortages" runat="server" CssClass="normalTextSmaller" Visible="true" Text='<%# Eval("Shortages") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>
                          <asp:TemplateField HeaderText="Overages"  SortExpression="Overages">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" 
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbloverages" runat="server" CssClass="normalTextSmaller" Visible="true" Text='<%# Eval("Overages") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
                </div> 
            </td>
        </tr>
         <tr>
            <td>
                &nbsp;&nbsp;&nbsp;&nbsp;
            </td>
          </tr>
          <tr>
            <td colspan="2" align="center">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblcr" Font-Names="arial" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
