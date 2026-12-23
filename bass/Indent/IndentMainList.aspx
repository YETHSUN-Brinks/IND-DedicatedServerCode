<%@ Page Language="VB" AutoEventWireup="false" CodeFile="IndentMainList.aspx.vb" Inherits="IndentMainList" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload and Display Data From Claim File</title>
        <script type="text/javascript">
            var TotalChkBx;
            var Counter;


            function HeaderClick(CheckBox) {
                //Get target base & child control.
                var TargetBaseControl = document.getElementById('<%= dgIndent.ClientID %>');
                var TargetChildControl = "ChkIndent";

                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName("input");

                //Checked/Unchecked all the checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                        Inputs[n].checked = CheckBox.checked;
                //Reset Counter
                Counter = CheckBox.checked ? TotalChkBx : 0;
            }

            function getconfirmDelete(chkVal, idVal, conName) {
                var count = 0;
                var conlength = conName.length;
                var frm = document.forms[0];

                for (i = 0; i < frm.length; i++) {
                    if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {

                        if (frm.elements[i].checked == true) {
                            count = count + 1;
                        }
                    }
                }

                if (count > 0) {
                    if (confirm("Do you want to delete the selected indents ?") == true)
                        return true;
                    else
                        return false;
                }
                else {
                    alert("Please select atleast one indent");
                    return false;
                }
            }
         
           
        </script>
    <link href="../Css/Styles.css" rel="stylesheet" type="text/css" />
    <link href="../Css/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../Css/jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="../Css/lightbox.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
     <table width="100%">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <asp:Label runat="server" ID="lblheader"></asp:Label>
                </td>
            </tr>
            <%--   <tr>
                <td bgcolor="#0066cc" colspan="2" height="1">
                    <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0">
                </td>
            </tr>--%>
            <tr>
                <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="middle">
                                <font face="arial" size="2">
                                    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
                                        href="../default.aspx" title="Home">Home</a></font>&nbsp;
                                    <%-- <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP--%>
                                    <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Indent Details
                                    &nbsp;</font>
                            </td>
                            <td align="right">
                                <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="354" colspan="2">
                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                </td>
            </tr>
        </table>
     <table width="100%"  cellspacing="1" cellpadding="1" width="100%" border="0" class="tan-border"> <%--cellspacing="1" cellpadding="1" width="100%" border="0" class="tan-border"--%>
            <%--<tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" Text="Indent Details" runat="server"></asp:Label>
                </td>
            </tr>--%>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td class="smlheading" valign="top" width="8%">
                                Branch
                            </td>
                            <td class="smlheading" valign="top" width="8%">
                                Billing Customer
                            </td>
                            <td class="smlheading" valign="top" width="8%">
                                Service Customer
                            </td>
                            <td class="smlheading" valign="top" width="20%">
                                Order #
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="20%">
                                <asp:DropDownList DataValueField="branchid" DataTextField="branchname" runat="server"
                                    ID="ddlbranch" AutoPostBack="true" Width="200px">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                                    DataValueField="billtocustomerid" Width="200px" AutoPostBack="True">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlcitcustomer" runat="server" CssClass="fr4" DataTextField="customername"
                                    DataValueField="customerid" Width="200px">
                                </asp:DropDownList>
                            </td>
                            <td width="20%">
                                <asp:TextBox ID="txtOrderNo" runat="server" MaxLength="50"  Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="20%">
                                Cust ATM #
                            </td>
                            <td class="smlheading" valign="top" width="20%">
                                Brinks ATM #
                            </td>
                            <td class="smlheading" valign="top" width="20%">
                                Indent Date
                            </td>
                            <td class="smlheading" valign="top" width="20%">
                                Replinishment Date
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblsearch" Visible="False" runat="server"></asp:Label>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtAtm" MaxLength="30" runat="server"  Width="200px"></asp:TextBox>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtBrinksAtm" MaxLength="30" runat="server"  Width="200px"></asp:TextBox>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtIndentDate" MaxLength="10" runat="server"  Width="200px"></asp:TextBox><asp:RegularExpressionValidator
                                    ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter proper Indent date Ex. 01/02/2005"
                                    ControlToValidate="txtIndentDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td class="smlheading" valign="top" width="20%">
                                <asp:TextBox ID="txtReplinishmentdt" MaxLength="10" runat="server" 
                                    Width="200px"></asp:TextBox><asp:RegularExpressionValidator ID="revsdate" runat="server"
                                        CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Repl. date Ex. 01/02/2005"
                                        ControlToValidate="txtReplinishmentdt" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td width="20%">
                                <asp:ImageButton ID="ibsearch" AccessKey="s" runat="server" AlternateText="Search"
                                    ImageUrl="~/Images/search1.gif" ToolTip="Search"></asp:ImageButton>
                            </td>
                        </tr>
                    </table>
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <%--<tr>
            <td valign="top" bgcolor="#000000" colspan="2" height="1px" >
               <img  src="../Images/0x0.GIF" border="0" height="1px">
            </td>
        </tr>--%>
                        <tr>
                            <td valign="top" bgcolor="#ffffff" colspan="2" height="400">
                                <div style="width: 100%; overflow-x: scroll; overflow-y: hidden; overflow: scroll">
                                    <asp:DataGrid ID="dgIndent" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
                                        DataKeyField="indentid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                        ShowFooter="False" BorderStyle="None" BorderWidth="0 px" CellPadding="2" CellSpacing="0"
                                        Font-Names="verdana" BorderColor="#ffffff" AllowPaging="True" AllowSorting="True"
                                        AutoGenerateColumns="false"> 
                                        <HeaderStyle Font-Bold="True" CssClass="grid-header" ></HeaderStyle> <%--CssClass="grid-header"--%>
                                        <PagerStyle CssClass="smlheading"></PagerStyle>
                                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                        <Columns>
                                            <asp:TemplateColumn HeaderText="" Visible="false">
                                                <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chkBxHeader" onclick="javascript:HeaderClick(this);" runat="server" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox runat="server" ID="ChkIndent" AutoPostBack="False" />
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header"></HeaderStyle>
                                                <HeaderTemplate>
                                                    <asp:ImageButton ID="btnAddIndent" runat="server" ImageUrl="~/Images/new.gif" AccessKey="A"
                                                        Visible='<%#Session("IsAddAllowed")%>' PostBackUrl="~/Indent/AddIndent.aspx" />
                                                </HeaderTemplate>
                                                <ItemStyle CssClass="grid-edit-column" Width="150px"></ItemStyle>
                                                <ItemTemplate>
                                                    <asp:Label ID="hdnlblindentid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.indentid")%>'></asp:Label>
                                                    <asp:HyperLink ID="hledit" AccessKey="E" Visible='<%#Session("IsEditAllowed")%>'
                                                        runat="server" ImageUrl="~/images/icon-pencil.gif" ToolTip="Edit"></asp:HyperLink>
                                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/icon-delete.gif"
                                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                                        CausesValidation="False" ID="cmddel" ToolTip="Delete"></asp:ImageButton>
                                                    <button type="button" style="border: none;" id="resultButton" onclick="window.open('IndentDetails.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.indentid")%>','','width=1000, height=300,top=200,left=300,resizable=1,scrollbars=1')">
                                                        <img alt="View" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                                            margin-left: 5px;" /></button>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="lnkATM" OnClick="SortMe" runat="server" Text='Cust Atm' CommandArgument="ImgATM"
                                                        CommandName="custatmnumber" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgATM" runat="server" AlternateText="Sort" Visible="false"
                                                        CausesValidation="False" CommandArgument="ImgATM" CommandName="custatmnumber">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCustAtmNo" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.custatmnumber")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <%--    VIVEK/24/8/15--%>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="lnkATMnum" OnClick="SortMe" runat="server" Text='Atm No' CommandArgument="ImgATMnum"
                                                        CommandName="custatmnumber" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgATMnum" runat="server" AlternateText="Sort" Visible="false"
                                                        CausesValidation="False" CommandArgument="ImgATMnum" CommandName="custatmnumber">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCustAtmNonum" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmnumber")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <%--       END--%>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkBranch" OnClick="SortMe" runat="server" Text='Branch' CommandArgument="ImgBranch"
                                                        CommandName="branchname" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgBranch" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                        Visible="false" CommandArgument="ImgBranch" CausesValidation="False" CommandName="branchname">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBranch" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'
                                                        CommandName='st'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkBillingCustomer" OnClick="SortMe" runat="server" Text='Billing Cust'
                                                        CommandArgument="ImgBillingCustomer" CommandName="billtocustomer" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgBillingCustomer" runat="server" AlternateText="Sort" Visible="false"
                                                        CommandArgument="ImgBillingCustomer" CausesValidation="False" CommandName="billtocustomer">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBillCust" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.billtocustomer")%>'
                                                        CommandName='st'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkServiceCustomer" OnClick="SortMe" runat="server" Text='Customer'
                                                        CommandArgument="ImgServiceCustomer" CommandName="branchname" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgServiceCustomer" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                        Visible="false" CommandArgument="ImgServiceCustomer" CausesValidation="False"
                                                        CommandName="customername"></asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblServiceCust" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.customername")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkIndentDate" OnClick="SortMe" runat="server" Text='Ind Date'
                                                        CommandArgument="ImgIndentDate" CommandName="indentdate" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgIndentDate" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                        Visible="false" CommandArgument="ImgIndentDate" CausesValidation="False" CommandName="indentdate">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIndetDt" CssClass="normalTextSmaller" runat="server" Text='<%# SetDate(DataBinder.Eval(Container,"DataItem.indentdate"))%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkReplenishmentDate" runat="server" OnClick="SortMe" Text='Repl. Date'
                                                        CommandArgument="ImgReplenishmentDate" CommandName="replenishmentdate" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgReplenishmentDate" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                        Visible="false" CommandArgument="ImgReplenishmentDate" CausesValidation="False"
                                                        CommandName="replenishmentdate"></asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReplinishmentDt" CssClass="normalTextSmaller" runat="server" Text='<%# SetDate(DataBinder.Eval(Container,"DataItem.replenishmentdate"))%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="LnkRequestedAmount" runat="server" OnClick="SortMe" Text='Req. Amt'
                                                        CommandArgument="ImgRequestedAmount" CommandName="requestedamount" ></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgRequestedAmount" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                        Visible="false" CommandArgument="ImgRequestedAmount" CausesValidation="False"
                                                        CommandName="requestedamount"></asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRequestedAmt" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.requestedamount","{0:0}")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl50" runat="server" Text="50" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%-- <asp:LinkButton ID="Lnk50" runat="server"  Text='50' CommandArgument="Img50" 
                                    ></asp:LinkButton>
                                <asp:ImageButton ID="Img50" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img50" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label8" CssClass="normalTextSmaller" runat="server"  Text='<%# DataBinder.Eval(Container,"DataItem.50")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl100" runat="server" Text="100" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%-- <asp:LinkButton ID="Lnk100" runat="server"  Text='100' CommandArgument="Img100"
                                    ></asp:LinkButton>
                                <asp:ImageButton ID="Img100" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img100" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label7" CssClass="normalTextSmaller" runat="server"  Text='<%# DataBinder.Eval(Container,"DataItem.100")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl200" runat="server" Text="200" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%--<asp:LinkButton ID="Lnk500" runat="server"  Text='500' CommandArgument="Img500" 
                                    ></asp:LinkButton>
                                <asp:ImageButton ID="Img500" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img500" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl200d" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.200")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl500" runat="server" Text="500" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%--<asp:LinkButton ID="Lnk500" runat="server"  Text='500' CommandArgument="Img500" 
                                    ></asp:LinkButton>
                                <asp:ImageButton ID="Img500" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img500" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.500")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl1000" runat="server" Text="1000" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%-- <asp:LinkButton ID="Lnk1000" runat="server"  Text='1000' 
                                    CommandName="1000"></asp:LinkButton>
                                <asp:ImageButton ID="Img1000" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img1000" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.1000")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl2000" runat="server" Text="2000" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                    <%-- <asp:LinkButton ID="Lnk1000" runat="server"  Text='1000' 
                                    CommandName="1000"></asp:LinkButton>
                                <asp:ImageButton ID="Img1000" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Img1000" CausesValidation="False" >
                                </asp:ImageButton>--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label15" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.2000")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="205px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="205px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbladdedon" runat="server" Text="Added on" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbadded" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container,"DataItem.addedon")  %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Right" Width="205px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="205px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:Label ID="lblmodion" runat="server" Text="modified on" ForeColor="Black" Font-Bold="false"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbmodifiedon" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container,"DataItem.modifiedon") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <%--    VIVEK/24/8/15--%>
                                            <asp:TemplateColumn>
                                                <HeaderStyle HorizontalAlign="Left" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                                                </HeaderStyle>
                                                <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                                                </ItemStyle>
                                                <HeaderTemplate>
                                                    <asp:LinkButton ID="lnkUploadedby" OnClick="SortMe" runat="server" Text='Uploaded by' ForeColor="Black"
                                                        CommandArgument="ImgUploadedby" CommandName="custatmnumber"></asp:LinkButton>
                                                    <asp:ImageButton ID="ImgUploadedby" runat="server" AlternateText="Sort" Visible="false"
                                                        CausesValidation="False" CommandArgument="ImgUploadedby" CommandName="custatmnumber">
                                                    </asp:ImageButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Lbluploadedby" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.uploadedby")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <%--       END--%>
                                            <%-- <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="Left" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="LnkOrderno" runat="server" OnClick="SortMe" Text='Order #' CommandArgument="ImgOrderno"
                                                    CommandName="orderno"></asp:LinkButton>
                                                <asp:ImageButton ID="ImgOrderno" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                    Visible="false" CommandArgument="Imgorderno" CausesValidation="False" CommandName="orderno">
                                                </asp:ImageButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrderno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.orderno")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>--%>
                                        </Columns>
                                    </asp:DataGrid>
                                </div>
                            </td>
                        </tr>
                        <table frame="border" bgcolor="#ADD8E6">
                            <tr >
                                <td valign="top" colspan="2" width="100%">
                                    <asp:Label ID="Label1" runat="server" Font-Bold="True">Revised Indent Upload Format Sample :</asp:Label>
                                    <asp:LinkButton ID="lnkDownload" runat="server" Text="Download Indent Upload Format"
                                        Font-Underline="True" ForeColor="#0066CC"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr style="border:1px solid black">
                                <td valign="top" colspan="2" width="100%">
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/IndentUpload1.PNG" runat="server" />
                                </td>
                            </tr>
                        </table>
                        </tr>
                        <tr>
                            <td valign="top" colspan="2" width="100%">
                                <input id="lbUpload" accesskey="a" type="button" value="Upload Indent" name="lbUpload"
                                    runat="server">
                                <asp:Button ID="lbDelete" Text="Delete" CausesValidation="False" runat="server" Visible='<%#Session("IsDeleteAllowed")%>' />
                                <%-- <input id="lbDelete" accesskey="d" type="button" causesvalidation="false" value="Delete" name="lbDelete" runat="server"
                        />--%>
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
                            <td align="center" colspan="2" width="100%">
                                <!--#Include virtual="../includes/hotkeylist.inc"-->
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
