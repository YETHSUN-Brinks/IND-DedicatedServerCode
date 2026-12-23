<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cdp_CashProcessing_Entry.aspx.cs"
    ValidateRequest="false" EnableEventValidation="false" EnableSessionState="ReadOnly"
    EnableViewState="true" Inherits="STOPS_Cdp_CashProcessing_Entry" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title></title>
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script src="http://jqueryui.com/ui/jquery.ui.datepicker.js"></script>
    <script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
    <script type="text/javascript" src="../jquery/jquery.ui.timepicker.js"></script>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <link href="../Css/cashprocessing.css" rel="stylesheet" />
    <style type="text/css">
        .Height {
            height: 20px;
        }

        .Height1 {
            height: 25px;
        }

        .modal {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }

        .center1 {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 84px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

        .ui-datepicker {
            font-size: 8pt !important;
        }

        .err {
            color: red;
        }

        #TableDenomination {
            height: 100%;
            height: 100%;
        }

        .style1 {
            width: 10%;
        }

        .style7 {
            width: 7%;
        }

        .style8 {
            width: 8%;
        }

        .style9 {
            width: 11%;
        }

        .style11 {
            width: 9%;
        }

        table1234 {
            border-collapse: collapse;
            border-spacing: 0;
        }

        .style112 {
            width: 20%;
        }
       
        

    </style>
</head>
<script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src="../jquery/jquery.ui.timepicker.js"></script>
<script type="text/javascript" src="../Js/CashProcessing.js"></script>



<body style="background: #a2c1c1">
    <form id="form1" runat="server">
        <div style="height: 934px">
            <table width="100%" border="0" style="height: 1213px">
                <tr>
                    <td colspan="6" align="left" bgcolor="#8caee1" valign="top">
                        <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                            color="blue" size="2">&nbsp;<a href="../Default.aspx" title="Home">Home</a></font>&nbsp;
                    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                        size="2">&nbsp;<a title="Cash Processing">Cash Processing</a></font>
                    </td>
                </tr>
                <td colspan="4">
                    <table width="100%" id="SearhHeader" border="0">
                        <tr style="height: 15px" class="Height">
                            <td width="100%">
                                <table width="100%" border="0">
                                    <tr>
                                        <td valign="middle" width="10%">
                                            <span class="litxt">Branch : <font color="red"><b>*</b></font></span>
                                        </td>
                                        <td valign="middle" width="15%">Bill Cust:
                                        </td>
                                        <td valign="middle" width="15%">Customer :
                                        </td>
                                        <td valign="middle" width="10%">
                                            <span class="litxt">Date of Pickup :<font color="red"> <b>*</b></font></span>
                                        </td>
                                        <td valign="middle" width="10%">Route No :
                                        </td>
                                        <td valign="middle" width="30%">Stop Name :
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 15px" class="Height">
                            <td width="100%">
                                <table width="100%" border="0">
                                    <tr>
                                        <td valign="middle" width="10%">
                                            <asp:DropDownList ID="ddlBranch" runat="server" Height="22px" AutoPostBack="true"
                                                Width="124px" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td valign="middle" width="15%">
                                            <asp:DropDownList ID="ddlBillingCustomer" AutoPostBack="true" Height="22px" runat="server"
                                                Width="162px" OnSelectedIndexChanged="ddlBillingCustomer_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td valign="middle" width="15%">
                                            <asp:DropDownList ID="ddlCustomer" Width="157px" runat="server" Height="22px">
                                            </asp:DropDownList>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:TextBox ID="txtDtPickup" runat="server" AutoPostBack="false" Width="94px" OnTextChanged="txtDtPickup_TextChanged"></asp:TextBox>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:DropDownList ID="ddlRouteNo" Height="22px" runat="server" Width="151px">
                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td valign="middle" width="30%">
                                            <asp:TextBox ID="txtStopName" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 8px" class="Height">
                            <%--background:#E3F9F9;--%>
                            <td width="100%">
                                <table width="100%" border="0">
                                    <tr>
                                        <td valign="middle" width="10%">Dep-Slip No:
                                        </td>
                                        <td valign="middle" width="10%">Scratch Card No :
                                        </td>
                                        <td valign="middle" width="10%">Seal No :
                                        </td>
                                        <td valign="middle" width="10%">Pickup Amount :
                                        </td>
                                        <td valign="middle" width="10%">CCV/NON CCV :
                                        </td>
                                        <td valign="middle" width="50%"></td>
                                       </td>
                                    </tr>
                                </table>
                            </td>
                        </tr> 
                <%--part 1--%>
                        <tr style="height: 8px" class="Height">
                            <td width="100%">
                                <table width="100%" border="0">
                                    <tr>
                                        <td valign="middle" width="10%">
                                            <asp:TextBox ID="txtDepSlipNo" runat="server" Width="100px"></asp:TextBox>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:TextBox ID="txtScrachCardNo" Width="100px" runat="server"></asp:TextBox>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:TextBox ID="txtSealNo" Width="100px" runat="server"></asp:TextBox>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:TextBox ID="txtpickupAmount" Width="100px" runat="server"></asp:TextBox>
                                        </td>
                                        <td valign="middle" width="10%">
                                            <asp:DropDownList ID="ddlccvnonccv" runat="server">
                                                <asp:ListItem Selected="True" Text="Both" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="CCV" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="NON CCV" Value="2"></asp:ListItem>
                                            </asp:DropDownList>                                            
                                        </td>
                                        <td valign="middle" align="center" width="50%">
                                            <asp:Button ID="btnstopnames" runat="server" Text="Search" OnClick="btnstopnames_Click"
                                                OnClientClick="return CheckFilter();" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
                <tr align="left" style="background: #E3F9F9; height: 20px">
                    <td width="100%">
                        <table width="100%" border="0">
                            <tr>
                                <td align="left" valign="top" width="25%">Bill To Cust :<asp:Label ID="lblBillToCustomer" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="top" width="25%">
                                    <%-- class="BorderBottom"--%>
                                Cust Name :<asp:Label ID="lblCustName" TabIndex="25" MaxLength="10" Text="0" class="AllowNumber"
                                    runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="top" width="20%">
                                    <%-- class="BorderBottom"--%>
                                Branch Name :
                                <asp:Label ID="lblBranchName" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="top" width="20%">
                                    <%-- class="BorderBottom"--%>
                                Scratch Card No :<asp:Label ID="lblScratchCardNo" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="top" width="20%">
                                    <%-- class="BorderBottom"--%>
                                    CCV : <asp:Label ID="lblccv" Text="NA" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr align="left" style="background: #E3F9F9; height: 20px">
                    <td width="100%">
                        <table width="100%" border="0">
                            <tr>
                                <td align="left" valign="bottom" width="25%">DSB NAME :<asp:Label ID="lbldsbName" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="bottom" width="25%">Seal No :<asp:Label ID="lblSealNo" MaxLength="8" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="bottom" width="20%">Dep.Slip No :<asp:Label ID="lblDepSlpNo" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="bottom" width="20%">Client Code :<asp:Label ID="lblClientCode" Text="0" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="bottom" width="10%">Pickup Time :<asp:Label ID="lblpickupTime" Text="0" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="background: #E3F9F9">
                    <td width="100%">
                        <table width="100%" border="0" style="height: 964px">
                            <tr>
                                <td valign="top" class="style112">
                                    <table width="100%" border="0">
                                        <tr>
                                            <td width="100%">
                                                <table width="100%" border="0">
                                                    <tr>
                                                        <td>
                                                            <b>Pending Seal</b>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div style="overflow: scroll; width: 300px; height: 400px;">
                                                                <asp:GridView ID="GridStopName" PageSize="15" AllowPaging="True" Width="100%" DataKeyNames="cdpsealid"
                                                                    HeaderStyle-BackColor="#eeeeee" ShowFooter="True" GridLines="None" AutoGenerateColumns="False"
                                                                    BorderStyle="None" CellPadding="2" Font-Names="verdana" BorderWidth="0px" AllowSorting="True"
                                                                    BorderColor="White" runat="server" OnRowDataBound="GridStopName_RowDataBound"
                                                                    OnSelectedIndexChanged="GridStopName_SelectedIndexChanged" OnSorting="GridStopName_Sorting"
                                                                    OnPageIndexChanging="GridStopName_PageIndexChanging" BackColor="White" EnableModelValidation="false"
                                                                    Style="margin-right: 0px">
                                                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass=".grid-headerCDP123" />
                                                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="StopName" SortExpression="stopname">
                                                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:HiddenField ID="hdncdpsealid" Value='<%# Eval("cdpsealid") %>' runat="server" />
                                                                                <asp:Label ID="lblStopName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("stopname") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Seal No" SortExpression="SealNo">
                                                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDSBName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("sealno") %>'></asp:Label>
                                                                                <%--   <asp:Label ID="lblDepSlipNo" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("depslipno") %>'></asp:Label>
                                                                                       <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>--%>
                                                                                <asp:HiddenField ID="hdnsealno" Value='<%# Eval("sealno") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="ClientCode" SortExpression="ClientCode">
                                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="TotalAmt" SortExpression="pickupamount">
                                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                               <%-- <asp:Label ID="lblTotalAmt" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickupamount","{0:n}") %>'></asp:Label>--%>
                                                                                <asp:Label ID="lblTotalAmt" runat="server" CssClass="normalTextBigBold"  Text='<%# Eval("pickupamount","{0:n}") %>' OnClientClick="showTotalInTextBox(this); return false;"></asp:Label>
                  
                   
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
         <%--part 2--%>
                                            <td width="80%">
                                                <table width="100%" border="0">
                                                    <tr>
                                                        <td>
                                                            <b>Completed Seal</b>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div style="overflow: scroll; width: 300px; height: 400px;">
                                                                <asp:GridView ID="GridStopName1" PageSize="15" AllowPaging="True" Width="25%" DataKeyNames="cdpsealid"
                                                                    HeaderStyle-BackColor="#eeeeee" ShowFooter="True" GridLines="None" AutoGenerateColumns="False"
                                                                    BorderStyle="None" CellPadding="2" Font-Names="verdana" BorderWidth="0px" AllowSorting="True"
                                                                    BorderColor="White" runat="server" OnRowDataBound="GridStopName1_RowDataBound"
                                                                    OnSorting="GridStopName1_Sorting" OnSelectedIndexChanged="GridStopName1_SelectedIndexChanged"
                                                                    OnPageIndexChanging="GridStopName1_PageIndexChanging" BackColor="White" EnableModelValidation="false"
                                                                    Style="margin-right: 0px">
                                                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass=".grid-headerCDP123" />
                                                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="StopName" SortExpression="stopname">
                                                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="8%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:HiddenField ID="hdncdpsealid" Value='<%# Eval("cdpsealid") %>' runat="server" />
                                                                                <asp:Label ID="lblStopName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("stopname") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Seal No" SortExpression="SealNo">
                                                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="8%" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDSBName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("sealno") %>'></asp:Label>
                                                                                <%--   <asp:Label ID="lblDepSlipNo" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("depslipno") %>'></asp:Label>
                                                                                       <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>--%>
                                                                                <asp:HiddenField ID="hdnsealno" Value='<%# Eval("sealno") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="ClientCode" SortExpression="ClientCode">
                                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="TotalAmt" SortExpression="pickupamount">
                                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item"></ItemStyle>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblTotalAmt" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickupamount","{0:n}") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                         <asp:TemplateField HeaderText="DiscAmount" SortExpression="DiscAmount">
                                                                             <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                                 CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                                                             <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item"></ItemStyle>
                                                                             <ItemTemplate>
                                                                                 <asp:Label ID="lblDiscAmount" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickupamount","{0:n}") %>'></asp:Label>
                                                                             </ItemTemplate>
                                                                         </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" align="left" width="80%">
                                    <table style="height: 900px; width: 100%; border-spacing: 0;" cellspacing="0">
                                        <tr>
                                            <td colspan="10"></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 100%; background-color: gray;" valign="top">
                                                <table width="100%" id="divDepoSLip" cellspacing="0" runat="server">
                                                    <tr align="left" style="background: #E3F9F9;">
                                                        <td colspan="12">
                                                            <table id="TableDenomination" runat="server" width="100%" cellpadding="0" border="0">
                                                                <tr align="left" style="color: Black">
                                                                    <td width="10%" align="left" class="style7">&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; Notes
                                                                    </td>
                                                                    <td align="center" class="style8">&nbsp;&nbsp;&nbsp;Deposit Slip
                                                                    </td>
                                                                    <td width="20%" align="left" class="style7">Phy Count
                                                                    </td>
                                                                    <td width="10%" align="left" class="style7">Mutilated
                                                                    </td>
                                                                    <td width="10%" align="left" class="style7">Counter Feit
                                                                    </td>
                                                                    <td align="left" width="10%" class="style7">Short
                                                                    </td>
                                                                    <td align="left" width="10%" class="style7">Excess
                                                                    </td>
                                                                    <td width="10%" align="center" class="style7">Disc.pcs
                                                                    </td>
                                                                    <td width="10%" align="left" class="style7">&nbsp;&nbsp;&nbsp; Disc Amount
                                                                    </td>
                                                                    <td width="10%" align="left" class="style7">&nbsp;&nbsp;&nbsp; Cash Type
                                                                    </td>
                                                                </tr>
                                                                <tr id="Tr1" align="left" style="background: #E3F9F9" runat="server">
                                                                    <td colspan="12" align="center">
                                                                        <div style="overflow: auto; height: 950px;">
                                                                            <table cellspacing="1" cellpadding="0" border="0" style="height: 900px; margin-left: 0px;"
                                                                                class="tableContainer">
                                                                                <tr class="test" align="left" style="background: #E3F9F9">
                                                                                    <td width="5%">
                                                                                        <asp:Label ID="Label19" Width="55px" runat="server" Text="2000 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td width="10%">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee" ReadOnly="true" Enabled="false" class="AllowNumber"
                                                                                            runat="server" Width="80px" MaxLength="9"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee_P" Width="80px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="CalPhyamt() ; Validate2000Amt() ;Cal_Short();Cal_Excess(); Validate2000Amt(); Cal_TP();"
                                                                                            onkeypress="return functionx(event)" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            runat="server" onkeypress="return functionx(event)" onblur="Validate2000Amt(); Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess() "
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="Validate2000Amt(); Cal_CF(); Cal_TP();Cal_Short();Cal_Excess()" runat="server"
                                                                                            onkeypress="return functionx(event)" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" runat="server" onkeypress="return functionx(event)" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="13%" align="left">
                                                                                        <asp:TextBox ID="txtTwoThousandRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" runat="server" onkeypress="return functionx(event)"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwoThousandRupee_TP" BackColor="#E3F9F9" Enabled="false" Width="77px"
                                                                                        Text="0" BorderWidth="0px" runat="server" ForeColor="red" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwoThousandRupee_TA" BackColor="#E3F9F9" Enabled="false" Width="77px"
                                                                                        BorderWidth="0px" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtTwoThousandRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--part 3--%>

                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;
                                                                                    <asp:Label ID="Label2" Width="55px" runat="server" Text="500 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFiveHundredRupee" ReadOnly="true" Enabled="false" Width="80px"
                                                                                            class="AllowNumber" MaxLength="9" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtFiveHundredRupee_P" Width="80px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="CalPhyamt();ValidateAmount500() ;Cal_Short();Cal_Excess();ValidateAmount500() ;Cal_TP()"
                                                                                            onkeypress="return functionx(event)" runat="server" TabIndex="7"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtFiveHundradeRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount500();Cal_M(); Cal_TP(); Cal_Short();Cal_Excess()" runat="server"
                                                                                            onkeypress="return functionx(event)" TabIndex="8" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiveHundradeRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount500(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" runat="server"
                                                                                            onkeypress="return functionx(event)" TabIndex="9" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiveHundradeRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" runat="server" TabIndex="10" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtFiveHundradeRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="1"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiveHundradeRupee_TP" BackColor="#E3F9F9" Width="77px" Text="0"
                                                                                        Enabled="false" BorderWidth="0px" runat="server" ForeColor="red" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiveHundradeRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtFiveHundradeRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>

                                                                                <tr class="test" align="left" style="background: #E3F9F9">
                                                                                    <td width="5%">&nbsp;
                                                                                    <asp:Label ID="Label1" Width="55px" runat="server" Text="200 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td width="10%">
                                                                                        <asp:TextBox ID="txtThousandRupee" ReadOnly="true" Enabled="false" class="AllowNumber"
                                                                                            runat="server" Width="80px" MaxLength="9"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtThousandRupee_P" Width="80px" class="AllowNumber" MaxLength="9"
                                                                                            runat="server" onkeypress="return functionx(event)" onblur=" CalPhyamt(); Cal_Short();Cal_Excess();ValidateAmount();ValidateAmount(); Cal_TP() ;"
                                                                                            TabIndex="2"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtThousandRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            runat="server" onkeypress="return functionx(event)" onblur="ValidateAmount(); Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            TabIndex="3" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtThousandRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount(); Cal_CF(); Cal_TP();Cal_Short();Cal_Excess()" runat="server"
                                                                                            TabIndex="4" onkeypress="return functionx(event)" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtThousandRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            EnableViewState="true" ReadOnly="true" runat="server" TabIndex="5" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="13%" align="left">
                                                                                        <asp:TextBox ID="txtThousandRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            EnableViewState="true" ReadOnly="true" runat="server" TabIndex="6"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtThousandRupee_TP" BackColor="#E3F9F9" Enabled="false" Width="77px"
                                                                                        Text="0" BorderWidth="0px" runat="server" ForeColor="red" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtThousandRupee_TA" BackColor="#E3F9F9" Enabled="false" Width="77px"
                                                                                        BorderWidth="0px" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtThousandRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9" cellspacing="0">
                                                                                    <td>&nbsp;
                                                                                    <asp:Label ID="Label3" Width="55px" runat="server" Text="100 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtHundredRupee" ReadOnly="true" Enabled="false" Width="80px" MaxLength="9"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtHundredRupee_P" Width="80px" MaxLength="9" class="AllowNumber"
                                                                                            onblur="CalPhyamt() ; ValidateAmount100() ;Cal_Short();Cal_Excess(); ValidateAmount100() ;Cal_TP()"
                                                                                            onkeypress="return functionx(event)" runat="server" TabIndex="12"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtHundredRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount100() ; Cal_M(); Cal_TP();Cal_Short();Cal_Excess()" runat="server"
                                                                                            TabIndex="13" onkeypress="return functionx(event)" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtHundredRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount100(); Cal_CF(); Cal_TP(); Cal_Short();Cal_Excess() " onkeypress="return functionx(event)"
                                                                                            runat="server" TabIndex="14" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtHundredRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="16"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtHundredRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="17"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtHundredRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtHundredRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtHundredRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label4" Width="45px" runat="server" Text="50 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFiftyRupee" ReadOnly="true" Enabled="false" Width="80px" MaxLength="9"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtFiftyRupee_P" Width="80px" MaxLength="9" class="AllowNumber"
                                                                                            onblur="CalPhyamt() ;ValidateAmount50() ;Cal_Short();Cal_Excess();ValidateAmount50(); Cal_TP()"
                                                                                            onkeypress="return functionx(event)" runat="server" TabIndex="18"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtFiftyRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount50() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()" runat="server"
                                                                                            onkeypress="return functionx(event)" TabIndex="19" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiftyRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount50(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" runat="server"
                                                                                            onkeypress="return functionx(event)" TabIndex="20" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiftyRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" runat="server" onkeypress="return functionx(event)" TabIndex="21"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtFiftyRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" onkeypress="return functionx(event)" TabIndex="22"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiftyRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiftyRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtFiftyRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label5" Width="45px" runat="server" Text="20 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTwentyRupee" ReadOnly="true" Enabled="false" class="AllowNumber"
                                                                                            Width="80px" MaxLength="9" runat="server" onkeypress="return functionx(event)"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtTwentyRupee_P" Width="80px" class="AllowNumber" MaxLength="9"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmount20() ;Cal_Short();Cal_Excess(); ValidateAmount20() ;Cal_TP()"
                                                                                            runat="server" TabIndex="23"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtTwentyRupee_M" Width="82px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount20(); Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            runat="server" TabIndex="24" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwentyRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount20(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            runat="server" TabIndex="24" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwentyRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="25"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtTwentyRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="26"
                                                                                        Style="margin-top: 0px"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwentyRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwentyRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtTwentyRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label6" Width="45px" runat="server" Text="10 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTenRupee" ReadOnly="true" Width="80px" MaxLength="9" Enabled="false"
                                                                                            class="AllowNumber" runat="server" onkeypress="return functionx(event)"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtTenRupee_P" Width="80px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmount10() ;Cal_Short();Cal_Excess(); ValidateAmount10() ;Cal_TP() "
                                                                                            TabIndex="27"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtTenRupee_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount10(); Cal_M(); Cal_TP() ;Cal_Short(); Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="28" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTenRupee_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount10(); Cal_CF(); Cal_TP(); Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="29" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTenRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="30"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtTenRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="31"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTenRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTenRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtTenRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label7" Width="40" runat="server" Text="5 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFiveRupee" Width="80px" ReadOnly="true" Enabled="false" class="AllowNumber"
                                                                                            MaxLength="9" runat="server" onkeypress="return functionx(event)" TabIndex="35"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtFiveRupee_P" Width="80px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmount5() ;Cal_Short();Cal_Excess(); ValidateAmount5() ;Cal_TP() "
                                                                                            TabIndex="32"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtFiveRupee_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount5() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="33" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiveRupee_CF" Width="89px" class="AllowNumber" MaxLength="9"
                                                                                            onblur="ValidateAmount5(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            runat="server" TabIndex="34" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtFiveRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="35"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtFiveRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="36"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiveRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtFiveRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtFiveRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label8" Width="40px" runat="server" Text="2 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTwoRupee" Width="80px" ReadOnly="true" Enabled="false" MaxLength="9"
                                                                                            class="AllowNumber" runat="server" onkeypress="return functionx(event)"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtTwoRupee_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmount2() ;Cal_Short();Cal_Excess(); ValidateAmount2() ;Cal_TP()"
                                                                                            TabIndex="37"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtTwoRupee_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount2() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="38" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwoRupee_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount2(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="39" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTwoRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="40"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtTwoRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="41"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwoRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTwoRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtTwoRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label9" Width="40px" runat="server" Text="1 Rs"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtOneRupee" Width="80px" ReadOnly="true" Enabled="false" MaxLength="9"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtOneRupee_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmount1() ;Cal_Short();Cal_Excess();ValidateAmount1() ;Cal_TP()"
                                                                                            TabIndex="42"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtOneRupee_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount1() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="43" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtOneRupee_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmount1(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()" onkeypress="return functionx(event)"
                                                                                            TabIndex="44" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtOneRupee_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="45"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtOneRupee_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="46"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtOneRupee_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtOneRupee_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txtOneRupee_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>
                                                                                        <asp:Label ID="Label21" Width="90px" runat="server" Text="20 Rs(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt20Coin" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt20Coin_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin20Rupee() ;Cal_Short();Cal_Excess();ValidateAmountCoin20Rupee()"
                                                                                            TabIndex="47"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt20Coin_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin20Rupee() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess() "
                                                                                            onkeypress="return functionx(event)" TabIndex="48" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt20Coin_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin20Rupee(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="49" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt20Coin_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="50"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
    <td width="13%" align="left">
        <asp:TextBox ID="txt20Coin_Excess" Width="90px" class="AllowNumber" MaxLength="9"
            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="51"></asp:TextBox>
    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="txt20Coin_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
            Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="txt20Coin_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
            Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:DropDownList ID="txt20Coin_DRP" AppendDataBoundItems="true" runat="server">
            <asp:ListItem>--select--</asp:ListItem>
            <asp:ListItem>Loose</asp:ListItem>
            <asp:ListItem>Bundle</asp:ListItem>
            <asp:ListItem>Both</asp:ListItem>
        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>
                                                                                        <asp:Label ID="Label10" Width="90px" runat="server" Text="10 Rs(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt10Coin" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt10Coin_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin10() ;Cal_Short();Cal_Excess();ValidateAmountCoin10()"
                                                                                            TabIndex="47"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt10Coin_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin10() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess() "
                                                                                            onkeypress="return functionx(event)" TabIndex="48" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt10Coin_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin10(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="49" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt10Coin_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="50"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt10Coin_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="51"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt10Coin_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt10Coin_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt10Coin_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>
                                                                                        <asp:Label ID="Label11" Width="82px" runat="server" Text="5 Rs(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt5Coin" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server" Style="margin-bottom: 0px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt5Coin_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin5() ;Cal_Short();Cal_Excess();ValidateAmountCoin5()"
                                                                                            TabIndex="52"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt5Coin_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin5() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="53" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt5Coin_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin5(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="54" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt5Coin_Short" Width="90px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" TabIndex="55" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt5Coin_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="56"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt5Coin_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt5Coin_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt5Coin_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>
                                                                                        <asp:Label ID="Label12" Width="82px" runat="server" Text="2 Rs(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt2Coin" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt2Coin_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin22() ;Cal_Short();Cal_Excess(); ValidateAmountCoin22()"
                                                                                            TabIndex="57"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt2Coin_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin22() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="58" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt2Coin_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin22(); Cal_CF(); Cal_TP() ;Cal_Short() ;Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="59" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt2Coin_Short" Width="90px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" TabIndex="60" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt2Coin_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="61"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt2Coin_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt2Coin_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt2Coin_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>
                                                                                        <asp:Label ID="Label13" Width="82px" runat="server" Text="1 Rs(Coins)" Height="17px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt1Coin" Width="80px" MaxLength="9" ReadOnly="true" Enabled="false"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt1Coin_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin1() ;Cal_Short();Cal_Excess(); ValidateAmountCoin1()"
                                                                                            TabIndex="62"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt1Coin_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin1() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="63" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt1Coin_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin1(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess();ValidateAmountCoin1()"
                                                                                            onkeypress="return functionx(event)" TabIndex="64" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt1Coin_Short" Width="90px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" TabIndex="65" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt1Coin_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="66"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt1Coin_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt1Coin_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt1Coin_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9;visibility:collapse">
                                                                                    <td>
                                                                                        <asp:Label ID="Label14" Width="110px" runat="server" Text="50 Paisa(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt50paisa" Width="80px" MaxLength="9" ReadOnly="true" Enabled="false"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt50paisa_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin50() ;Cal_Short();Cal_Excess(); ValidateAmountCoin50()"
                                                                                            TabIndex="67"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt50paisa_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin50() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="68" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt50paisa_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin50(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess();ValidateAmountCoin50()"
                                                                                            onkeypress="return functionx(event)" TabIndex="69" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt50paisa_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="70"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt50paisa_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="71"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt50paisa_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt50paisa_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt50paisa_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9;visibility:collapse">
                                                                                    <td>
                                                                                        <asp:Label ID="Label15" Width="110px" runat="server" Text="25 Paisa(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt25paisa" Width="80px" MaxLength="9" ReadOnly="true" Enabled="false"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt25paisa_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin25() ;Cal_Short();Cal_Excess();ValidateAmountCoin25()"
                                                                                            TabIndex="72"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt25paisa_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin25(); Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="73" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt25paisa_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin25(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="74" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt25paisa_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="75"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt25paisa_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="76"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt25paisa_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt25paisa_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt25paisa_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9;visibility:collapse">
                                                                                    <td>
                                                                                        <asp:Label ID="Label16" Width="110px" runat="server" Text="20 Paisa(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt20paisa" Width="80px" MaxLength="9" ReadOnly="true" Enabled="false"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt20paisa_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin20() ;Cal_Short();Cal_Excess();ValidateAmountCoin20()  "
                                                                                            TabIndex="77"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt20paisa_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin20() ; Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="78" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt20paisa_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin20(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="79" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt20paisa_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="80"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt20paisa_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="81"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt20paisa_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt20paisa_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt20paisa_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9;visibility:collapse">
                                                                                    <td>
                                                                                        <asp:Label ID="Label17" Width="110px" runat="server" Text="10 Paisa(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt10paisa" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt10paisa_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin10Paisa() ;Cal_Short();Cal_Excess();ValidateAmountCoin10Paisa()"
                                                                                            TabIndex="82"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt10paisa_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin10Paisa(); Cal_M(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="83" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt10paisa_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin10Paisa(); Cal_CF(); Cal_TP() ;Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="84" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt10paisa_Short" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="85"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt10paisa_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="86"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt10paisa_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt10paisa_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt10paisa_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9;visibility:collapse">
                                                                                    <td>
                                                                                        <asp:Label ID="Label18" Width="100px" runat="server" Text="5 Paisa(Coins)"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txt5paisa" Width="80px" MaxLength="9" Enabled="false" ReadOnly="true"
                                                                                            class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txt5paisa_P" Width="80px" MaxLength="9" class="AllowNumber" runat="server"
                                                                                            onkeypress="return functionx(event)" onblur="CalPhyamt() ; ValidateAmountCoin5Paisa() ;Cal_Short();Cal_Excess()"
                                                                                            TabIndex="87"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txt5paisa_M" Width="82px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin5Paisa(); Cal_M(); Cal_TP();Cal_Short();Cal_Excess();ValidateAmountCoin5Paisa()"
                                                                                            onkeypress="return functionx(event)" TabIndex="88" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt5paisa_CF" Width="89px" class="AllowNumber" MaxLength="9" runat="server"
                                                                                            onblur="ValidateAmountCoin5Paisa(); Cal_CF(); Cal_TP();Cal_Short();Cal_Excess()"
                                                                                            onkeypress="return functionx(event)" TabIndex="89" Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txt5paisa_Short" Width="91px" class="AllowNumber" MaxLength="9"
                                                                                            ReadOnly="true" onkeypress="return functionx(event)" runat="server" TabIndex="90"
                                                                                            Style="margin-left: 5px; margin-bottom: 0px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txt5paisa_Excess" Width="90px" class="AllowNumber" MaxLength="9"
                                                                                        ReadOnly="true" runat="server" TabIndex="91"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt5paisa_TP" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txt5paisa_TA" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="6%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:DropDownList ID="txt5paisa_DRP" AppendDataBoundItems="true" runat="server">
                                                                                        <asp:ListItem>--select--</asp:ListItem>
                                                                                        <asp:ListItem>Loose</asp:ListItem>
                                                                                        <asp:ListItem>Bundle</asp:ListItem>
                                                                                        <asp:ListItem>Both</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:Label ID="Label20" Width="100px" runat="server" Text="Total"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTotalAmt" BackColor="#E3F9F9" ReadOnly="true" Width="77px" BorderWidth="0px"
                                                                                            Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="center" class="style1">
                                                                                        <asp:TextBox ID="txtTotal_P" BackColor="#E3F9F9" TabIndex="92" Text="0" Width="77px"
                                                                                            BorderWidth="0px" Enabled="false" runat="server" ForeColor="red" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style1">
                                                                                        <asp:TextBox ID="txtTotal_M" BackColor="#E3F9F9" TabIndex="93" Width="77px" BorderWidth="0px"
                                                                                            runat="server" Enabled="false" ForeColor="red" Text="0" Style="margin-left: 4px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTotal_CF" BackColor="#E3F9F9" TabIndex="94" Width="77px" BorderWidth="0px"
                                                                                            Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="left" class="style9">
                                                                                        <asp:TextBox ID="txtTotal_Short" onblur="Cal_TP()" TabIndex="95" BackColor="#E3F9F9"
                                                                                            Width="77px" Enabled="false" BorderWidth="0px" runat="server" ForeColor="red"
                                                                                            Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    &nbsp;
                                                                                <td width="13%" align="left">
                                                                                    <asp:TextBox ID="txtTotal_Excess" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-left: 10px;"></asp:TextBox>
                                                                                </td>
                                                                                    <td width="13%" align="left">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTotalDiffpcs" BackColor="#E3F9F9" Width="77px" Text="0" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Style="margin-left: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                    <td width="13%" align="center">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                    <asp:TextBox ID="txtTotalDiffAmount" BackColor="#E3F9F9" Width="77px" BorderWidth="0px"
                                                                                        Enabled="false" runat="server" ForeColor="red" Text="0" Style="margin-right: 10px;"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                               <tr align="right" style="background: #E3F9F9">
                                                                                   <td colspan="4" style="font-weight: bold">
                                                                                       Total Notes:
                                                                                       <asp:TextBox ID="lblTotalNotes" ForeColor="red" Width="80px" Enabled="false" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                                                                       Total Coins:
                                                                                       <asp:TextBox ID="lblTotalCoins" ForeColor="red" Width="80px" Enabled="false" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                                                                       Total DepAmt:
                                                                                       <asp:TextBox ID="lblDepAmt" CssClass="dis-amt" ForeColor="red" Width="80px" Enabled="false" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                                                                   </td>
                                                                                   <td colspan="4" style="font-weight: bold">
                                                                                       Disc. pcs:
                                                                                       <asp:TextBox ID="txtDiscpcs" ForeColor="red" Width="80px" Enabled="false" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                                                                       Disc. Amount:
                                                                                       <asp:TextBox ID="txtDiscamt" ForeColor="red" Width="80px" Enabled="false" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                                                                   </td>
                                                                               </tr>

                                                                                <tr align="left" style="background: #E3F9F9">
                                                                                    <td width="25%">
                                                                                        <%--<asp:Label ID="LblCameraNo" BackColor="#E3F9F9" Width="93px" BorderWidth="0px" runat="server"
                                                                                        Text="Camera No *:" Style="margin-right: 10px;" Font-Bold="False"></asp:Label>--%>
                                                                                        <span class="litxt">Camera No <font color="red"><b>*</b></font></span>
                                                                                    </td>
                                                                                    <td colspan="2">
                                                                                        <asp:TextBox ID="txtCameraNo" TabIndex="96" Width="149px" class="AllowNumber" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                    <td colspan="2" valign="middle">
                                                                                        <span class="litxt">Date&Time : <font color="red"><b>*</b></font></span><asp:TextBox
                                                                                            ID="datepicker" TabIndex="97" runat="server" AutoPostBack="false" Width="94px"
                                                                                            Height="22px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td colspan="1">
                                                                                        <asp:TextBox ID="timepicker" TabIndex="98" runat="server" AutoPostBack="false" Height="22px"
                                                                                            Width="82px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td align="right">
                                                                                        <span class="litxt">Remarks : </span>
                                                                                        <%-- <span class="litxt">Remarks : <font color="red"> <b>*</b></font></span>--%>
                                                                                        <%--<asp:Label ID="lblRemarks"  runat="server" ForeColor="Black" AutoPostBack="false"
                                                                                        Text="Remarks:" Style="margin-right: 0px; margin-left: 0px;" Font-Bold="false"
                                                                                        Width="50px"></asp:Label>--%>
                                                                                    </td>
                                                                                    <td colspan="3" align="left">&nbsp;
                                                                                    <asp:TextBox ID="txtRemarks" TextMode="MultiLine" Width="250px" Height="60px" MaxLength="9"
                                                                                        class="AllowNumber" runat="server" TabIndex="99" Style="margin-left: 0px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <asp:HiddenField ID="hdfValue" runat="server" />
                                                                                <asp:HiddenField ID="hdnsealid" runat="server" />
                                                                                <asp:HiddenField ID="hdnaddedon" runat="server" />
                                                                                <tr align="center">
                                                                                    <td></td>
                                                                                    <td></td>
                                                                                    <td colspan="2" align="center">
                                                                                        <asp:Button ID="btnSave" class="checked" runat="Server" Text="SAVE" OnClick="btnSave_Click"
                                                                                            OnClientClick="return ValidateTotalAmount();" Enabled="false" ValidationGroup="demo"
                                                                                            Width="116px" Height="35px" />
                                                                                    </td>
                                                                                    <td colspan="2" align="center">
                                                                                        <asp:Button ID="btnCancel" runat="Server" Text="CANCEL" OnClick="btnCancel_Click "
                                                                                            ValidationGroup="demo" Width="116px" Height="35px" />
                                                                                    </td>
                                                                                </tr>
                                                                             <tr align="center">
    <td colspan="10">
        <asp:Label ID="MessageSavebtn" runat="server" ForeColor="Red" Visible="false" 
            Font-Size="23px"></asp:Label>
    </td>
</tr>

                                                                                

                                                                            </table>
                                                                        </div>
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
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
