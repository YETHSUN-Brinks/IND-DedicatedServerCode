<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BurialProvisionalToActual.aspx.cs"
    Inherits="BurialAccount_BurialProvisionalToActual" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <script type="text/javascript">
        function Validate() {

            var isValid = false;

            isValid = Page_ClientValidate("g1");

                        if (isValid) {

                            isValid = Page_ClientValidate('g2');

                        }

            // alert(isValid);
            return isValid;

        }
//        $(document).ready(function () {

//            $("[id$=GridProvisionalData] input[id*='CheckAll']").click(function () {

//                for (var i = 0; $('#GridProvisionalData  tr').length > i; i = i + 1) {
//                    $("#GridProvisionalData tbody  tr:eq(" + i + ") input[id*='CheckRow']:checkbox").attr("checked", $(this).is(':checked'));

//                    if ($("#GridProvisionalData tbody  tr:eq(" + i + ") input[id*='CheckRow']").is(":checked")) {


//                    }



//                }
//            });
//        });
    </script>
</head>
<body topmargin="0" leftmargin="0" bottommargin="0" rightmargin="0">
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td>
                <asptool:ToolkitScriptManager ID="toolkit1" runat="server">
                </asptool:ToolkitScriptManager>
            </td>
        </tr>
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
        <tr>
            <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td colspan="2" align="left" valign="top">
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="ListingOfBurialToCustomer.aspx" title="Home">Listing Customer</a></font>
                        </td>
                        <td>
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
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="middle" bgcolor="#ffffff">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblTitleParentGridburialtocustomer" class="smlheading" Style="margin-left: 400px;
                    font-weight: bold" runat="server" Text="Provisional Pickup Stops"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <div style="max-height: 300px; overflow: auto">
                    <asp:GridView ID="GridProvisionalData" Width="100%" HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="Black"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana"  BorderWidth="0 px" AllowSorting="false"
                        BorderColor="#ffffff" AllowPaging="false" runat="server" 
                        onrowcommand="GridProvisionalData_RowCommand" 
                        onrowdatabound="GridProvisionalData_RowDataBound">
                        <HeaderStyle  Width="80px" ForeColor="Black"   BorderColor="Black" CssClass="grid-header" />
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingRowStyle CssClass="grid-alternate-item" />
                        <EmptyDataTemplate>
                            No Record Exist!!</EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                    Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                <%--    <asp:CheckBox ID="CheckAll" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                        runat="server" />--%>
                                </HeaderTemplate>
                                <ItemTemplate>
                                  <%--  <asp:CheckBox ID="CheckRow" runat="server" />--%>
                                    <asp:ImageButton ID="imageConvert" Visible="false" ToolTip="Convert from provisional to actual" ImageUrl="../Images/convert.png" CommandName="Convert"  runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Stop name" SortExpression="stopname">
                                <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                    Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                  <asp:Label ID="lblConvert" runat="server" Visible="false"  CssClass="normalTextSmaller" Text='<%# Eval("CAN_CONVERT") %>'></asp:Label>
                                    <asp:Label ID="lblStopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Burial Date" SortExpression="burialdate">
                                <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                    Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblBurialdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Burialdate","{0:dd/MM/yyyy}") %>'></asp:Label>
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
                            <asp:TemplateField HeaderText="Brinks Deposit" SortExpression="brinks_deposit">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                    Width="4%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblbrinksdeposit" runat="server" class="amt" CssClass="normalTextSmaller"
                                        Text='<%# Eval("brinks_deposit") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Deposit Amount" SortExpression="DEPOSIT_AMT">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                    Width="4%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lbldepositamount" runat="server" class="amt" CssClass="normalTextSmaller"
                                        Text='<%# Eval("DEPOSIT_AMT") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Deposit Date"   SortExpression="deposit_date">
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px"   CssClass="grid-header"
                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldepositdate" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("deposit_date","{0:dd/MM/yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField HeaderText="Shortages" SortExpression="Shortages">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                    Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblShortages" runat="server" CssClass="normalTextSmaller" Visible="true"
                                        Text='<%# Eval("Shortages") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Overages" SortExpression="Overages">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                    Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lbloverages" runat="server" CssClass="normalTextSmaller" Visible="true"
                                        Text='<%# Eval("Overages") %>'></asp:Label>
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
            <td valign="top" colspan="2" align="center">
          
                &nbsp;
                <asp:Button ID="Button1" runat="server" Text="Cancel" PostBackUrl="~/BurialAccount/ListingOfBurialToCustomer.aspx" />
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
