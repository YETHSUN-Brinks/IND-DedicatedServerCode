<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BurialEod.aspx.cs" Inherits="BurialEod" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
    <script language="javascript" type="text/javascript">
        function divexpandcollapse(divname) {
            var div = document.getElementById(divname);
            document.getElementById("<%# hdnDivcallid.ClientID %>").value = divname;
            var img = document.getElementById('img' + divname);
            var hdnVisibleDivId = document.getElementById("<%# hdnVisibleDiv.ClientID %>")
            if (div != null) {
                if (div.style.display == "none") {
                    div.style.display = "inline";
                    if (hdnVisibleDivId != null) {
                        hdnVisibleDivId.value = "1"
                    }
                    img.src = "../Images/minus1.png";
                } else {
                    div.style.display = "none";
                    img.src = "../Images/plus1.png";
                    if (hdnVisibleDivId != null) {
                        hdnVisibleDivId.value = "0"
                    }
                }
            }
            else {
                if (hdnVisibleDivId != null) {
                    hdnVisibleDivId.value = "0"
                }
            }
        }

        function OpenRollBackWindow(msg) {
            if (confirm(msg) == true) {

                return true;
            }
            else {
                return false;
            }

        }
    </script>
</head>
<body topmargin="0" leftmargin="0" id="mybody">
    <form id="form1" runat="server">
    <asptool:ToolkitScriptManager ID="toolkit1" runat="server">
    </asptool:ToolkitScriptManager>
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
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
                                size="2">&nbsp;<a href="../BurialAccount/BurialEod.aspx" title="Home">Branch EOD</a></font>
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
    <%--  <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"/><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"/><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0"/>&nbsp;Burial&nbsp;
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0"/>&nbsp;Branch EOD&nbsp;--%>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <%--<tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../images/0x0.gif" border="0" height="0">
            </td>
        </tr>--%>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="23%">
                            Branch :
                        </td>
                        <td class="smlheading" valign="top" width="23%">
                            Date :
                        </td>
                        <td class="smlheading" valign="top" width="23%">
                            Flag :
                        </td>
                        <td class="smlheading" valign="top" width="23%">
                            EOD :
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="23%">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <%--mm/dd/yyyy   ValidationExpression="^([0]\d|[1][0-2])\/([0-2]\d|[3][0-1])\/([2][01]|[1][6-9])\d{2}(\s([0-1]\d|[2][0-3])(\:[0-5]\d){1,2})?$"--%>
                        <td valign="top" align="left" width="23%">
                            <asp:TextBox ID="txttransactiondate" runat="server" ValidationGroup="g1" CssClass="fr2" Height="15px"
                                Width="75px" MaxLength="10"> </asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="txttransactiondate" TargetControlID="txttransactiondate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txttransactiondate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" ValidationGroup="g1" Display="Dynamic"> </asp:RegularExpressionValidator>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" Display ="Dynamic" ValidationGroup="g1" SetFocusOnError ="true"  runat="server" CssClass="normalTextSmaller" ControlToValidate="txttransactiondate" ErrorMessage="Please Enter Transaction Date!!" ></asp:RequiredFieldValidator>--%>
                        </td>
                        <td valign="top" align="left" width="23%">
                            <asp:DropDownList ID="ddlFlag" runat="server">
                                <asp:ListItem Text="Day End Process Pending" Value="Pending"></asp:ListItem>
                                <%--<asp:ListItem Text="Day End Process Complete without Approved" Value="Completed"></asp:ListItem>--%>
                                <asp:ListItem Text="Day End Process Complete with Approved" Value="Completed"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="23%">
                            <asp:Button ID="btnEOD" runat="server" ValidationGroup="g1" CssClass="fr2" Width="75px"  Height="20px"
                                Text="Search" OnClick="btnEOD_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="middle"  bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblTitleParentGriddayendprocess" class="smlheading"   Style="margin-left: 350px ;  font-weight:bold " runat="server"
                    Text="Branchwise Pickup Deposit Summary"></asp:Label>
            </td>
        </tr>

        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <%-- <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <%--<table width="100%" style="margin-left: 0px;">
                    <tr style="background-color: #8caee1">
                        <td style="width:20%; text-align: center; border-color: Black; border-width: 1;
                            color: black; font-weight: bold" class="smlHeading ">
                        </td>
                        <td style="width: 24%; text-align: center; border-color: Black; border-width: 1;
                            color: black; font-weight: bold" class="smlHeading ">
                            Pickup
                        </td>
                        <td style="width: 24%; text-align: center; border-color: Black; border-width: 1;
                            color: black; font-weight: bold" class="smlHeading ">
                            Deposit
                        </td>
                        <td style="width: 18%; text-align: center; color: black; border-width: 1; border-color: Black;
                            font-weight: bold" class="smlHeading ">
                            Discripancy
                        </td>
                        <td style="width: 14%; text-align: center; color: black; border-width: 1; border-color: Black;
                            font-weight: bold" class="smlHeading ">
                            Remarks
                        </td>
                    </tr>
                </table>--%>
                <asp:GridView ID="GridBurialDayEnd"  Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" runat="server" OnRowDataBound="GridBurialDayEnd_RowDataBound"
                    OnPageIndexChanging="GridBurialDayEnd_PageIndexChanging" OnSorting="GridBurialDayEnd_Sorting"
                    OnRowCommand="GridBurialDayEnd_RowCommand" OnRowCreated ="GridBurialDayEnd_RowCreated" >
                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <Columns>
                        <asp:TemplateField>
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header" Width="3%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <%-- <a id="link" href="JavaScript:divexpandcollapse('div<%# Eval("transdate") %>');">
                                        <img id="imgdiv<%# Eval("transdate") %>" alt="Plus" width="15px" border="0" src="../Images/plus1.png" />
                                    </a>--%>
                                <asp:Label ID="lblIsAllowToDayEnd" runat="server" CssClass="normalTextSmaller" Visible=" false"
                                    Text='<%# Eval("isAllowToDayEnd") %>'></asp:Label>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/approve2.gif"
                                    AlternateText="Click on Check to End Process" CommandName="Right" CausesValidation="True"
                                    CommandArgument='<%# Container.DataItemIndex %>'  OnClientClick ="return confirm('Are You Sure want to perform End of Day Process of Your Branch?');"  Visible="false" ID="cmdRight">
                                </asp:ImageButton>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../Images/b_redo.gif"
                                    AlternateText="RollBack" CommandName="Rollback"  OnClientClick ="return confirm('Are You Sure want to perform Rollback Process of your Branch?');" CausesValidation="False" Visible="false"
                                    ID="cmdRollback"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Branch"   SortExpression="branchname">
                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px"   CssClass="grid-header"
                                Width="8%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchid" runat="server" Visible="false" CssClass="normalTextSmaller"
                                    Text='<%# Eval("branchid") %>'></asp:Label>
                                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("branchname") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Trans. Date" SortExpression="transdate">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbltransdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("transdate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                      
                        <asp:TemplateField HeaderText="All. PK" HeaderStyle-Wrap="True" SortExpression="AllPickup" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_AllPK" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("AllPickup") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Att. PK" HeaderStyle-Wrap="True" SortExpression="[Attended Pickup]" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_AttPK" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("[Attended Pickup]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PN. PK" HeaderStyle-Wrap="True" SortExpression="[Pending Pickup]" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_PNPK" runat="server" CssClass="normalTextSmaller" Visible='<%# Eval("[Pending Pickup]").ToString()== "0" %>'  Text='<%# Eval("[Pending Pickup]") %>'></asp:Label> 
                                 



                                    <asp:HyperLink runat="server"  ID="hlpendpk"   Text='<%# Eval("[Pending Pickup]")%>' Visible='<%# Eval("[Pending Pickup]").ToString()!= "0" %>'  NavigateUrl= <%#"javascript:_popupWin=window.open('pending.aspx?Branch_ID=" + Eval("branchid") + "&transdate=" + Eval("transdate") + "&BranchName=" + Eval("branchname") + "&flag=" + "PICKUP" + "&title=" + "Pending Pickup" + "','_popupWin','left=30,top=200,width=1400,height=500,resizable=yes,scrollbars=yes');_popupWin.focus()"%> ForeColor="#0066FF"> 
                                     </asp:HyperLink>

                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="All DEP." HeaderStyle-Wrap="True" SortExpression="AllDeposit" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_AllDEP" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("AllDeposit") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Att. DEP" HeaderStyle-Wrap="True" SortExpression="[Attended Deposit]" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_AttDEP" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("[Attended Deposit]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                           <asp:TemplateField HeaderText="PN. DEP" HeaderStyle-Wrap="True" SortExpression="[pending Deposit]" ItemStyle-BackColor="LightSteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="LightSteelBlue"
                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl_PN_DEP" runat="server" CssClass="normalTextSmaller"  Visible='<%# Eval("[pending Deposit]").ToString()== "0" %>'  Text='<%# Eval("[pending Deposit]") %>'></asp:Label>
                           


                                    <asp:HyperLink runat="server"  ID="hlpenddep"   Text='<%# Eval("[pending Deposit]")%>' Visible='<%# Eval("[pending Deposit]").ToString()!= "0" %>'   NavigateUrl= <%#"javascript:_popupWin=window.open('pending.aspx?Branch_ID=" + Eval("branchid") + "&transdate=" + Eval("transdate") + "&BranchName=" + Eval("branchname") + "&flag=" + "Deposit" + "&title=" + "Pending Deposit" + "','_popupWin','left=30,top=200,width=1400,height=500,resizable=yes,scrollbars=yes');_popupWin.focus()"%> ForeColor="#0066FF"> 
                                     </asp:HyperLink>
                            
                            
                            </ItemTemplate>
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Dep.Slip Amt" HeaderStyle-Wrap="True" SortExpression="[Pickup Amount Dep. Slip]" ItemStyle-BackColor="Yellow">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"  BackColor="Yellow"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldepopickupamount" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "Pickup Amount Dep. Slip") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actual Amt" SortExpression="[Pickup Amount Phy]"  ItemStyle-BackColor="Yellow">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Yellow"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblphypickupamount" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("[Pickup Amount Phy]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText=" Discr." SortExpression="[pickup discripancy]" ItemStyle-BackColor="Yellow">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Yellow"
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldiff" runat="server" CssClass="normalTextSmaller" Visible="true" Text='<%# Eval("[pickup discripancy]") %>'></asp:Label>

                                


                                   

                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Discr. Entered"  Visible="false" SortExpression="[Pickup Discrepancy Entered]">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblPhydiscrepancyamount" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Pickup Discrepancy Entered]") %>'></asp:Label>
                                     
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Disc. Pending for Clear"  SortExpression="[Pickup Discrepancy Pending]"  ItemStyle-BackColor="Yellow">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Yellow"
                                Width="6%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblPhydiscrepancyamountPending" runat="server"  Visible='<%# Eval("[Pickup Discrepancy Pending]").ToString()== "0" %>' CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Pickup Discrepancy Pending]") %>'></asp:Label>
                                    <asp:HyperLink runat="server"  ID="hppickupdescr"   Text='<%# Eval("[Pickup Discrepancy Pending]")%>'  Visible='<%# Eval("[Pickup Discrepancy Pending]").ToString()!= "0" %>' NavigateUrl= <%#"javascript:_popupWin=window.open('Descrepency.aspx?Branch_ID=" + Eval("branchid") + "&transdate=" + Eval("transdate") + "&BranchName=" + Eval("branchname") + "&flag=" + "PICKUP" + "&title=" + "Pickup Discrepancy Pending" + "','_popupWin','left=20,top=200,width=1400,height=500,resizable=yes,scrollbars=yes');_popupWin.focus()"%> ForeColor="#0066FF"> 
                                     </asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Dep. Amount" SortExpression="[Deposit Amount Dep Slip]" ItemStyle-BackColor="Wheat">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Wheat"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldepositamount" runat="server" CssClass="normalTextSmaller" Text=' <%#  Eval("[Deposit Amount Dep Slip]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actual Amt" SortExpression="[Deposit Amount Phy]" ItemStyle-BackColor="Wheat">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Wheat"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblActualdepositamount" runat="server" CssClass="normalTextSmaller"
                                    Text=' <%#Eval("[Deposit Amount Phy]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Discr." SortExpression="[Deposit Discrepancy]" ItemStyle-BackColor="Wheat">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Wheat"
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDepositdiscrdiffamount" Visible="true" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Deposit Discrepancy]") %>'></asp:Label>

                                 


                                     


                                 

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Disc. Pending For Clear" SortExpression="[Deposit Discrepancy pending]" ItemStyle-BackColor="Wheat">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Wheat"
                                Width="6%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDepositdiscrepancyamountPending"  Visible='<%# Eval("[Deposit Discrepancy pending]").ToString()== "0" %>' runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Deposit Discrepancy pending]") %>'></asp:Label>

                                    <asp:HyperLink runat="server"  ID="hpdepdescrepency"   Text='<%# Eval("[Deposit Discrepancy pending]")%>' ForeColor="#0066FF"  Visible='<%# Eval("[Deposit Discrepancy pending]").ToString()!= "0" %>' NavigateUrl= <%#"javascript:_popupWin=window.open('Descrepency.aspx?Branch_ID=" + Eval("branchid") + "&transdate=" + Eval("transdate") + "&BranchName=" + Eval("branchname") + "&flag=" + "Deposit" + "&title=" + "Deposit Discrepancy Pending" + "','_popupWin','left=20,top=200,  width=1400,height=500,resizable=yes,scrollbars=yes');_popupWin.focus()"%>> 
                                     </asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Discr. Entered" Visible="false" SortExpression="[Deposit Discrepancy Entered]">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDepositdiscrepancyamount" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Deposit Discrepancy Entered]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="Conso." Visible ="false" SortExpression="consolidateddiscripancy">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblconsolidateddiscripancy" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("consolidateddiscripancy") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Total Disc." SortExpression="[Total Discrepancy]" ItemStyle-BackColor="Orange">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Orange"
                                Width="6%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblTotdiscrepancyamount" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("[Total Discrepancy]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Disc. Pending for Clear" SortExpression="Pending_Descr_amt" ItemStyle-BackColor="Orange">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" BackColor="Orange"
                                Width="6%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblPendingDiscrEntry" runat="server" CssClass="normalTextSmaller"
                                    Text='<%# Eval("Pending_Descr_amt") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <%-- <asp:TemplateField Visible="false"  HeaderText="Remarks">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblremarks" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("remarks") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField   HeaderText="Dep. As Per Branch" ItemStyle-BackColor="SteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" ForeColor="Black" BackColor="SteelBlue"
                                Width="7%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDep_as_Per_Branch" runat="server" CssClass="normalTextSmaller" Text='<%#Eval("[Deposit Amount Phy]") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                          <asp:TemplateField   HeaderText="Dep. As Per bank Statement" ItemStyle-BackColor="SteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" ForeColor="Black" BackColor="SteelBlue"
                                Width="13%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDep_as_Per_BnkStatement" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Deposit As Per Bank Statement") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField   HeaderText="Diff." ItemStyle-BackColor="SteelBlue">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" ForeColor="Black" BackColor="SteelBlue"
                                Width="9%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDifference" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Branch Bank Statement Deposit Diff") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <tr>
                                    <td colspan="100%">
                                        <div id="div<%# Eval("transdate") %>" style="display: none; position: relative; left: 70px;
                                            overflow: auto">
                                            <asp:Label ID="lblTitleChildGriddayendprocess" Style="margin-left: 200px" runat="server"
                                                Text="By Billing Customer Pickup & Deposit Summary"></asp:Label>
                                            <asp:GridView ID="gvChildGrid" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                                GridLines="Both" OnRowCommand="gvChildGrid_OnRowCommand" BorderStyle="None" Font-Names="verdana"
                                                BorderWidth="0 px" BorderColor="#ffffff" EnableViewState="True" HeaderStyle-BackColor="#eeeeee"
                                                Width="90%">
                                                <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header" />
                                                <PagerStyle CssClass="smlheading"></PagerStyle>
                                                <AlternatingRowStyle CssClass="grid-alternate-item" />
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" Width="25%" VerticalAlign="Top" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="label1" runat="server" CssClass="smlheading" Text="Billing Customer"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            <%-- <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Billing Customer' CausesValidation="false"
                                                                    OnClick="SortMe" CommandArgument="ibbilltocustomer" CommandName="billtocustomer"></asp:LinkButton>
                                                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                    OnClick="SortMe" Visible="false" CommandArgument="ibbilltocustomer" CommandName="billtocustomer"
                                                                    CausesValidation="False"></asp:ImageButton>--%>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                                                CausesValidation="false" CommandArgument='<%# Bind("billtocustomer") %>' CommandName="billtocustomer"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel2" runat="server" CssClass="smlheading" Text="Depo.Pickup Amount"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblpickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickupamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel11" runat="server" CssClass="smlheading" Text="PhyPickup Amt"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPhypickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phypickupamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel3" runat="server" CssClass="smlheading" Text="Deposit Amount"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbldepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "depositamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel12" runat="server" CssClass="smlheading" Text="PhyPickDiscrAmt"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPhypickupdiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phydiscrepancyamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel4" runat="server" CssClass="smlheading" Text="Depo. Discrp. Amt"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbldiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depositdiscramount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel5" runat="server" CssClass="smlheading" Text="Bank Amount" Font-Bold="false"
                                                                ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblstatementamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statementamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel13" runat="server" CssClass="smlheading" Text="TotalDiscrAmt"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbldiscrepancyamount1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Totaldiscrepancyamount")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                        </HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                        </ItemStyle>
                                                        <HeaderTemplate>
                                                            <asp:Label ID="lablel6" runat="server" Visible="false" CssClass="smlheading" Text="Trans Date"
                                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltransdate" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "transdate")%>'
                                                                runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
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
    <asp:HiddenField ID="hdnBilltocustomername" runat="server" Value="0" />
    <asp:HiddenField ID="hdnBilltocustomerid" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransdate" runat="server" Value="0" />
    <asp:HiddenField ID="hdnDivcallid" runat="server" Value="" />
    <asp:HiddenField ID="hdnVisibleDiv" runat="server" Value="0" />
    </form>
</body>
</html>
