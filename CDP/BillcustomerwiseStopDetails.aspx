<%@ Page Language="C#" MaintainScrollPositionOnPostback="true" AutoEventWireup="true"
    CodeFile="BillcustomerwiseStopDetails.aspx.cs" Inherits="BillcustomerwiseStopDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="DropDownCheckBoxes" Namespace="Saplin.Controls" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    <link rel="stylesheet" href="/resources/demos/style.css">
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <script type="text/javascript">

    <script type="text/javascript">


        $(document).ready(function () {
            $(function () {
                $("#" + '<%=TxtfrmDate.ClientID%>').datepicker();
            });
        });

        $(document).ready(function () {
            $(function () {
                $("#" + '<%=TxtTodate.ClientID%>').datepicker();
            });
        });


        $(document).ready(function () {
            $("#<%= txtDate.ClientID %>").datepicker({ dateFormat: "dd/mm/yy" });
        });



        $(function () {

            $("[id*=imgOrdersShow]").each(function () {

                if ($(this)[0].src.indexOf("minus1") != -1) {

                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");

                    $(this).next().remove();

                }

            });

            $("[id*=imgProductsShow]").each(function () {

                if ($(this)[0].src.indexOf("minus1") != -1) {

                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");

                    $(this).next().remove();

                }

            });


            $("[id*=OrdersShow2]").each(function () {

                if ($(this)[0].src.indexOf("minus1") != -1) {

                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");

                    $(this).next().remove();

                }

            });

            $("[id*=ProductsShow2]").each(function () {

                if ($(this)[0].src.indexOf("minus1") != -1) {

                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");

                    $(this).next().remove();

                }

            });

        });

    </script>
    <%-- <style type="text/css">
        .Grid td
        {
            background-color: #A1DCF2;
            color: black;
            font-size: 10pt;
            line-height: 200%;
        }
        
        .Grid th
        {
            background-color: #3AC0F2;
            color: White;
            font-size: 10pt;
            line-height: 200%;
        }
        
        .ChildGrid td
        {
            background-color: #eee !important;
            color: black;
            font-size: 10pt;
            line-height: 200%;
        }
        
        .ChildGrid th
        {
            background-color: #6C6C6C !important;
            color: White;
            font-size: 10pt;
            line-height: 200%;
        }
        
        .Nested_ChildGrid td
        {
            background-color: #fff !important;
            color: black;
            font-size: 10pt;
            line-height: 200%;
        }
        
        .Nested_ChildGrid th
        {
            background-color: #2B579A !important;
            color: White;
            font-size: 10pt;
            line-height: 200%;
        }
    </style>--%>
    <style type="text/css">
        .Grid td
        {
            font-size: 6pt;
        }
        
        .Grid th
        {
            font-size: 12pt;
        }
        
        .Grid2 th
        {
            font-size: 10pt;
        }
        .Grid td
        {
            font-size: 8pt;
        }
        
        .ChildGrid td
        {
            font-size: 10pt;
        }
        
        .ChildGrid th
        {
            font-size: 10pt;
            font-weight: bold;
            color: Black;
        }
        
        .Nested_ChildGrid td
        {
            font-size: 10pt;
        }
        
        .Nested_ChildGrid th
        {
            font-size: 10pt;
        }
        
        .Grid a:link
        {
            font-weight: bold;
            text-decoration: none;
        }
        
        .Grid2 a:link
        {
            font-weight: bold;
            text-decoration: none;
        }
        
        .hidden-field
        {
            display: none;
        }
        
        .grid-alternate-item1
        {
            background-color: #6699FF;
        }
        .grid-alternate-item2
        {
            background-color: #CCFFFF;
        }
        .style1
        {
            height: 28px;
        }
        .style2
        {
            width: 100%;
            height: 250px;
        }
    </style>
</head>
<body topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
    <%--    <asp:ScriptManager ID="ScriptManager1" runat="server" >
    </asp:ScriptManager>--%>
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" valign="top">
                            <asp:Image runat="server" ID="imglogo" ImageUrl="Images/logo.gif" />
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
                            <img alt="" hspace="0" src="Images/arrow1.gif" border="0" /><font face="arial" size="2">&nbsp;<a
                                href="default.aspx" title="Home">Home</a></font>&nbsp;
                            <img alt="" hspace="0" src="Images/arrow1.gif" border="0" /><font face="arial" size="2">&nbsp;<a
                                href="BillcustomerwiseStopDetails.aspx" title="Home">Pickup Monitoring</a></font>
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
        <tr id="rdbpendingamdcompleted" runat="server">
            <td height="15px" width="70%" style="border-bottom: 1pt solid black;">
                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                    AutoPostBack="True" Height="19px" Width="500px" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged"
                    Font-Bold="True">
                    <asp:ListItem Selected="True" Value="1">Pending</asp:ListItem>
                    <asp:ListItem Value="2">Completed</asp:ListItem>
                    <asp:ListItem Value="3">Not Added In Route</asp:ListItem>
                    <asp:ListItem Value="4">Miss pickUp</asp:ListItem>
                </asp:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td id="CommanDesign" runat="server">
                <table cellspacing="2" cellpadding="0" height="20px" width="100%">
                    <tr>
                        <td width="6%">
                            Branch:
                        </td>
                        <td width="6%">
                            <asp:DropDownList ID="ddlBranchName" Width="160px" runat="server" DataTextField="branchname"
                                DataValueField="branchid" AutoPostBack="True" OnSelectedIndexChanged="ddlBranchName_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td align="center" class="smlheading" width="11%">
                            Billing Customer :
                        </td>
                        <td width="10%">
                            <asp:DropDownList ID="ddlBilltocustomer" Width="160px" runat="server" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid" OnSelectedIndexChanged="ddlBilltocustomer_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td align="center" class="smlheading" width="9%">
                            Customer :
                        </td>
                        <td width="10%">
                            <asp:DropDownList ID="ddlCustomerName" Width="160px" runat="server" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td align="center" class="smlheading" width="3%">
                            Date :
                        </td>
                        <td width="5%">
                            <asp:TextBox ID="txtDate" runat="server" Width="149px"></asp:TextBox>
                        </td>
                        <td width="8%" align="center">
                            Stop Name :
                        </td>
                        <td width="10%">
                            <asp:TextBox ID="txtstopname" runat="server" Width="149px"></asp:TextBox>
                        </td>
                        <td width="8%" align="center">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
                        </td>
                        <td width="8%" align="center">
                            <asp:Button ID="btnexporttoexcel" runat="server" Text="Export to Excel" Height="22px"
                                OnClick="btnexporttoexcel_Click" />
                        </td>
                    </tr>
                    <tr id="completedtr" runat="server">
                        <td width="6%">
                            DepositSlip No. :
                        </td>
                        <td width="6%">
                            <asp:TextBox ID="txtdepositslipno" runat="server" Width="149px"></asp:TextBox>
                        </td>
                        <td align="center" class="smlheading" width="11%">
                            Client Code :
                        </td>
                        <td width="10%">
                            <asp:TextBox ID="txtclientcode" runat="server" Width="149px"></asp:TextBox>
                        </td>
                        <td align="center" class="smlheading" width="9%">
                            Scratch No :
                        </td>
                        <td width="10%">
                            <asp:TextBox ID="txtscratchno" runat="server" Width="149px"></asp:TextBox>
                        </td>
                        <td align="center" class="smlheading" width="3%">
                            Category :
                        </td>
                        <td width="5%">
                            <asp:DropDownList ID="drpcategory" Width="160px" runat="server">
                                <asp:ListItem Selected="True" Value="1">--All--</asp:ListItem>
                                <asp:ListItem Value="2">With Photo</asp:ListItem>
                                <asp:ListItem Value="3">Without Photo</asp:ListItem>
                                <asp:ListItem Value="4">Modified Data</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="center" class="smlheading" width="3%">
                            Shortage :
                        </td>
                        <td width="5%">
                            <asp:DropDownList ID="drpshortage" Width="160px" runat="server">
                                <asp:ListItem Selected="True" Value="1">--All--</asp:ListItem>
                                <asp:ListItem Value="2">With Shortage</asp:ListItem>
                                <asp:ListItem Value="3">Without Shortage</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="misspickup" runat="server" height="10px">
            <td>
                <asp:RadioButtonList ID="RdNillNullAll" runat="server" RepeatDirection="Horizontal"
                    AutoPostBack="True" Height="10px" Width="350px" Font-Bold="True" OnSelectedIndexChanged="RdNillNullAll_SelectedIndexChanged">
                    <asp:ListItem Selected="True" Value="1">Nil Pickup</asp:ListItem>
                    <asp:ListItem Value="2">No Pickup</asp:ListItem>
                    <asp:ListItem Value="3">Both</asp:ListItem>
                </asp:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="3" cellpadding="0" width="100%">
                    <tr id="misspickupcontent" runat="server">
                        <td class="style1">
                            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td width="15%">
                                    <asp:Label ID="Label5" Text="Branch:" runat="server"></asp:Label>
                                </td>
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="34%">
                                    <asp:Label ID="Label6" Text="Billing Customer :"  runat="server"></asp:Label>
                                </td>
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="33%">
                                    <asp:Label ID="Label7" Text="Customer :"  runat="server"></asp:Label>
                                </td>
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="15%">
                                    <asp:Label ID="Label8" Text="Stop Name :" runat="server"></asp:Label>
                                </td>
                            </tr>
                                <tr>
                                <td width="15%">
                                    <asp:DropDownList ID="ddlmisspickupbranch" runat="server" DataTextField="branchname"
                                        DataValueField="branchid" AutoPostBack="True">
                                    </asp:DropDownList>
                                </td>
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="34%">
                                    
                                    <asp:DropDownCheckBoxes ID="ddlbillCust" SelectBoxWidth="25%" DropDownBoxBoxWidth="25%"
                                        DropDownBoxBoxHeight="150px" runat="server" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                        AddJQueryReference="True" UseButtons="True" UseSelectAllNode="True" OnSelectedIndexChanged="ddlbillCust_SelectedIndexChanged"
                                        AutoPostBack="true" Style="top: 1px; left: -386px; width: 150px; right: 345px;">
                                        <Texts SelectBoxCaption="Select Bill To Customer" />
                                    </asp:DropDownCheckBoxes>        
                                </td>
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="33%">
                            <asp:DropDownCheckBoxes ID="ddlcustName" SelectBoxWidth="150px" DropDownBoxBoxWidth="150px"
                                DropDownBoxBoxHeight="150px" runat="server" DataTextField="customername" DataValueField="customerid"
                                AddJQueryReference="True" UseButtons="True" UseSelectAllNode="True" AutoPostBack="true"
                                Style="top: -9px; width: 200px; left: -370px; right: 370px;">
                                <Texts SelectBoxCaption="Select Customer" />
                            </asp:DropDownCheckBoxes>
                                </td >
                                <td width="1%">
                                    &nbsp;
                                </td>
                                <td width="15%">
                                    <asp:TextBox ID="TextBox1" runat="server" Width="150px"></asp:TextBox>
                                </td>
                                </tr>
                            </table>                     
                            
                           
                        </td>
                    </tr>
                    <tr id="misspickBranchName" runat="server">
                        <td>
                            From Date:
                            <asp:TextBox ID="TxtfrmDate" runat="server" Width="140px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Label4" Text="To Date :" Width="120px" Font-Names="arial" runat="server"></asp:Label>
                            <asp:TextBox ID="TxtTodate" runat="server" Width="140px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="BtnNewSearch" runat="server" Text="Search" Height="22px" OnClick="BtnNewSearch_Click" />
                            <asp:Button ID="BtnNewExportExcel" runat="server" Text="Export to Excel" Height="22px"
                                OnClick="BtnNewExportExcel_Click" Width="150px" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="Pendinggridtr" runat="server">
            <td valign="top" align="center" class="style2">
                <asp:Label ID="lblTitleParentGriddayendprocess" class="smlheading" Style="margin-left: 10px;
                    font-weight: bold" runat="server" Text="Pending Stop Summary"></asp:Label>
                <%--  <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                    <ContentTemplate>--%>
                <div style="margin-bottom: 12pt; vertical-align: top;">
                    <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="false" CssClass="Grid"
                        Width="100%" DataKeyNames="billtocustomerid" HeaderStyle-BackColor="#eeeeee"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found." GridLines="Horizontal"
                        AllowSorting="true" OnSorting="gvCustomers_Sorting">
                        <AlternatingRowStyle CssClass="grid-alternate-item" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgOrdersShow" runat="server" OnClick="Show_Hide_OrdersGrid"
                                        Height="22px" ImageUrl="Images/plus1.png" CommandArgument="Show" />
                                    <asp:Panel ID="pnlOrders" runat="server" Visible="false" Style="position: relative">
                                        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false" PageSize="20"
                                            HeaderStyle-BackColor="#6699FF" Width="100%" AllowPaging="true" OnPageIndexChanging="OnOrdersGrid_PageIndexChanging"
                                            CssClass="ChildGrid" GridLines="Horizontal" DataKeyNames="Branchid">
                                            <AlternatingRowStyle CssClass="grid-alternate-item1" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgProductsShow" runat="server" OnClick="Show_Hide_ProductsGrid"
                                                            Height="22px" ImageUrl="Images/plus1.png" CommandArgument="Show" />
                                                        <asp:Panel ID="pnlProducts" runat="server" Visible="false" Style="position: relative">
                                                            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false" PageSize="20"
                                                                HeaderStyle-BackColor="#CCFFFF" GridLines="Horizontal" Width="100%" AllowPaging="true"
                                                                OnPageIndexChanging="OnProductsGrid_PageIndexChanging" CssClass="Nested_ChildGrid">
                                                                <AlternatingRowStyle CssClass="grid-alternate-item2" />
                                                                <Columns>
                                                                    <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                                        DataField="stopname" HeaderText="Stop Name" />
                                                                    <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                                                        DataField="stopdesc" HeaderText="Stop Desc" />
                                                                    <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                                                        DataField="customername" HeaderText="Service Customer" />
                                                                    <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                                        DataField="servicetype" HeaderText="Service Type" />
                                                                    <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                                                        DataField="routeno" HeaderText="Route No" />
                                                                    <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                                                        DataField="Employename" HeaderText="Custodian Name" />
                                                                    <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                                                        DataField="cellnumber" HeaderText="Cell Number" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField ItemStyle-Width="25%" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"
                                                    DataField="branchname" HeaderText="Branch" />
                                                <asp:BoundField ItemStyle-Width="25%" ItemStyle-HorizontalAlign="Center" DataField="TotalStop"
                                                    HeaderText="Total Stops" />
                                                <asp:BoundField ItemStyle-Width="25%" ItemStyle-HorizontalAlign="Center" DataField="Completed_Stop"
                                                    HeaderText="Completed Stops" />
                                                <asp:BoundField ItemStyle-Width="25%" ItemStyle-HorizontalAlign="Center" DataField="Pending_Stop"
                                                    HeaderText="Pending Stops" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                SortExpression="billtocustomer" DataField="billtocustomer" HeaderText="Billing Customer" />
                            <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                SortExpression="TotalStop" DataField="TotalStop" HeaderText="Total Stops" />
                            <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                SortExpression="Completed_Stop" DataField="Completed_Stop" HeaderText="Completed Stops" />
                            <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                SortExpression="Pending_Stop" DataField="Pending_Stop" HeaderText="Pending Stops" />
                        </Columns>
                    </asp:GridView>
                </div>
                <%--</ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                    </Triggers>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
        <tr id="Completedgridtr" runat="server">
            <td style="height: 250px; width: 100%;" valign="top" align="center">
                <asp:Label ID="Label1" class="smlheading" Style="margin-left: 10px; font-weight: bold"
                    runat="server" Text="Completed Stop Summary"></asp:Label>
                <div style="margin-bottom: 12pt; vertical-align: top;">
                    <asp:GridView ID="gvCustomers2" runat="server" AutoGenerateColumns="false" CssClass="Grid2"
                        AllowPaging="true" AllowSorting="True" Width="100%" DataKeyNames="dailyrunstopid"
                        GridLines="Horizontal" HeaderStyle-BackColor="#eeeeee" OnPageIndexChanging="gvCustomers2_PageIndexChanging"
                        PageSize="40" ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found." OnSorting="gvCustomers2_Sorting">
                        <AlternatingRowStyle CssClass="grid-alternate-item" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="OrdersShow2" runat="server" OnClick="Show_Hide_OrdersGrid2"
                                        Height="22px" ImageUrl="Images/plus1.png" CommandArgument="Show" />
                                    <asp:Panel ID="pnlOrders2" runat="server" Visible="false" Style="position: relative">
                                        <asp:GridView ID="gvOrders2" runat="server" AutoGenerateColumns="false" PageSize="20"
                                            HeaderStyle-BackColor="#6699FF" Width="100%" AllowPaging="true" OnPageIndexChanging="OnOrdersGrid2_PageIndexChanging"
                                            CssClass="ChildGrid" GridLines="Horizontal" DataKeyNames="cdpid" OnRowCommand="gvOrders2_RowCommand">
                                            <AlternatingRowStyle CssClass="grid-alternate-item1" />
                                            <Columns>
                                                <%--<asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="ProductsShow2" runat="server" OnClick="Show_Hide_ProductsGrid2"
                                                            Height="22px" ImageUrl="Images/plus1.png" CommandArgument="Show" />
                                                        <asp:Panel ID="pnlProducts2" runat="server" Visible="false" Style="position: relative">
                                                            <asp:GridView ID="gvProducts2" runat="server" AutoGenerateColumns="false" PageSize="20"
                                                                HeaderStyle-BackColor="#eeeeee" GridLines="Horizontal" Width="100%" AllowPaging="true"
                                                                OnPageIndexChanging="OnProductsGrid2_PageIndexChanging" CssClass="Nested_ChildGrid">
                                                                <AlternatingRowStyle CssClass="grid-alternate-item" />
                                                                <Columns>
                                                                    <asp:BoundField ItemStyle-Width="50%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                                        DataField="sealno" HeaderText="Seal No" />
                                                                    <asp:BoundField ItemStyle-Width="50%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                                                        DataField="pickupamount" HeaderText="Pickup Amount" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgbtnView" runat="server" AlternateText="View" Style="cursor: pointer;
                                                            cursor: hand; margin-left: 5px;" ImageUrl="Images/icon_detail.gif" CommandName="view"
                                                            CommandArgument="<%# Container.DataItemIndex %>" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"
                                                    DataField="depslipno" HeaderText="Deposit Slip No" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="scratchcardno"
                                                    HeaderText="Scratch Card No" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="sealno"
                                                    HeaderText="Seal No" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="ClientCode"
                                                    HeaderText="Client Code" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="pickupamount"
                                                    HeaderText="pickup Amount" />
                                                <asp:BoundField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"
                                                    ItemStyle-CssClass="hidden-field" HeaderStyle-CssClass="hidden-field" DataField="cdpid"
                                                    HeaderText="cdpid" />
                                                <asp:BoundField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left"
                                                    ItemStyle-CssClass="hidden-field" HeaderStyle-CssClass="hidden-field" DataField="billtocustomerid"
                                                    HeaderText="billtocustomerid" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="Addedon"
                                                    HeaderText="Added On" />
                                                <asp:BoundField ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" DataField="modifiedon"
                                                    HeaderText="Modified On" />
                                                <asp:BoundField ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center" DataField="addedby"
                                                    HeaderText="Added By" />
                                                <asp:BoundField ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center" DataField="modifiedby"
                                                    HeaderText="Modified By" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="stopname" DataField="stopname" HeaderText="Stop Name" />
                            <asp:BoundField ItemStyle-Width="17%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="stopdesc" DataField="stopdesc" HeaderText="Stop Desc" />
                            <asp:BoundField ItemStyle-Width="13%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="billtocustomer" DataField="billtocustomer" HeaderText="Billing Customer" />
                            <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                SortExpression="customername" DataField="customername" HeaderText="Service Customer" />
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="Entryfrom" DataField="Entryfrom" HeaderText="Entry From" />
                            <%--<asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="enrtyon" DataField="enrtyon" HeaderText="Added On" />--%>
                            <%--    <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="SnorkelReadedOn" DataField="SnorkelReadedOn" HeaderText="SnorkelReadedOn" />
                            <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="snorkelfilename" DataField="snorkelfilename" HeaderText="SnorkelFileName" />--%>
                            <asp:BoundField ItemStyle-Width="14%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="noofdeposlip" DataField="noofdeposlip" HeaderText="No.Of Depositslip" />
                            <asp:BoundField ItemStyle-Width="6%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="withphoto" DataField="withphoto" HeaderText="With Photo" />
                            <asp:BoundField ItemStyle-Width="14%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="servicetype" DataField="servicetype" HeaderText="Service Type" />
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="Amount" DataField="Amount" HeaderText="Amount" />
                        </Columns>
                    </asp:GridView>
                </div>
            </td>
        </tr>
        <tr id="Notaddedinroutetr" runat="server">
            <td style="height: 250px; width: 100%;" valign="top" align="center">
                <asp:Label ID="Label2" class="smlheading" Style="margin-left: 10px; font-weight: bold"
                    runat="server" Text="Stops Not Added In Route"></asp:Label>
                <div style="margin-bottom: 12pt; vertical-align: top;">
                    <asp:GridView ID="gvNotAddedInRoute" runat="server" AutoGenerateColumns="false" CssClass="Grid"
                        AllowPaging="true" AllowSorting="True" Width="100%" DataKeyNames="stopid" GridLines="Horizontal"
                        HeaderStyle-BackColor="#eeeeee" OnPageIndexChanging="gvNotAddedInRoute_PageIndexChanging"
                        PageSize="40" ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found." OnSorting="gvNotAddedInRoute_Sorting">
                        <AlternatingRowStyle CssClass="grid-alternate-item" />
                        <Columns>
                            <asp:BoundField ItemStyle-Width="12%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="branchname" DataField="branchname" HeaderText="Branch Name" />
                            <asp:BoundField ItemStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="stopname" DataField="stopname" HeaderText="Stop Name" />
                            <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="stopdesc" DataField="stopdesc" HeaderText="Stop Desc." />
                            <asp:BoundField ItemStyle-Width="12%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                SortExpression="billtocustomer" DataField="billtocustomer" HeaderText="Billing Customer" />
                            <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                SortExpression="customername" DataField="customername" HeaderText="Service Customer" />
                            <asp:BoundField ItemStyle-Width="8%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="servicetype" DataField="servicetype" HeaderText="Service Type" />
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="frequency" DataField="frequency" HeaderText="Frequency" />
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="lastpickupdate" DataField="lastpickupdate" HeaderText="Last Pickup Date" />
                            <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="lastdepslipno" DataField="lastdepslipno" HeaderText="Last Depslip No" />
                            <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="lastpickupamount" DataField="lastpickupamount" HeaderText="Last Pickup Amount" />
                            <%--<asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="enrtyon" DataField="enrtyon" HeaderText="Added On" />--%>
                            <%--    <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="SnorkelReadedOn" DataField="SnorkelReadedOn" HeaderText="SnorkelReadedOn" />
                            <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="snorkelfilename" DataField="snorkelfilename" HeaderText="SnorkelFileName" />--%>
                        </Columns>
                    </asp:GridView>
                </div>
            </td>
        </tr>
        <tr id="MissPickupGrd" runat="server">
            <td style="height: 250px; width: 500%;" valign="top" align="center">
                <asp:Label ID="Label3" class="smlheading" Style="margin-left: 10px; font-weight: bold"
                    runat="server" Text="Missed Pickup Details"></asp:Label>
                <asp:GridView ID="GrdMisspickup" runat="server" AutoGenerateColumns="false" CssClass="Grid"
                    AllowPaging="true" AllowSorting="True" Width="100%" GridLines="Horizontal" HeaderStyle-BackColor="#eeeeee"
                    PageSize="40" OnPageIndexChanging="GrdMisspickup_PageIndexChanging">
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <Columns>
                        <asp:BoundField ItemStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                            DataField="zonename" HeaderText="Zone" />
                        <asp:BoundField ItemStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                            DataField="branchname" HeaderText="Branch" />
                        <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                            DataField="stopname" HeaderText="Stop Name" />
                        <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                            DataField="rundate" HeaderText="Date" />
                        <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                            DataField="billtocustomer" HeaderText="Bill to Customer" />
                        <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="customername" HeaderText="Customer" />
                        <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="stopdesc" HeaderText="Stop Description" />
                        <asp:BoundField ItemStyle-Width="12%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="depslipno" HeaderText="Dep Slip" />
                        <asp:BoundField ItemStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="sealno" HeaderText="Seal" Visible ="false" />
                            <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="billingstopname" HeaderText="On/Beat Call" />
                        <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="ClientCode" HeaderText="Client Code" />
                        <asp:BoundField ItemStyle-Width="50%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="servicetype" HeaderText="Service Type" />
                        <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="routeno" HeaderText="Route No" />
                        <asp:BoundField ItemStyle-Width="25%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="scratchcardno" HeaderText="Scratch Card" />
                        <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn2000" HeaderText="2000" Visible ="false" />
                        <asp:BoundField ItemStyle-Width="12%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn1000" HeaderText="1000" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn500" HeaderText="500" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="18%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn100" HeaderText="100" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn50" HeaderText="50" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="22%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn20" HeaderText="20" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="24%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn10" HeaderText="10" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn5" HeaderText="5" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="26%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="dsn2" HeaderText="2" Visible ="false"  />
                        <asp:BoundField ItemStyle-Width="30%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            DataField="pickupamount" HeaderText="Total Pickup Amount" Visible ="false" />
                        <%--<asp:BoundField ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="enrtyon" DataField="enrtyon" HeaderText="Added On" />--%>
                        <%--    <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="SnorkelReadedOn" DataField="SnorkelReadedOn" HeaderText="SnorkelReadedOn" />
                            <asp:BoundField ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                SortExpression="snorkelfilename" DataField="snorkelfilename" HeaderText="SnorkelFileName" />--%>
                    </Columns>
                </asp:GridView>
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
    <%--<asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="ProductsShow2" runat="server" OnClick="Show_Hide_ProductsGrid2"
                                                            Height="22px" ImageUrl="Images/plus1.png" CommandArgument="Show" />
                                                        <asp:Panel ID="pnlProducts2" runat="server" Visible="false" Style="position: relative">
                                                            <asp:GridView ID="gvProducts2" runat="server" AutoGenerateColumns="false" PageSize="20"
                                                                HeaderStyle-BackColor="#eeeeee" GridLines="Horizontal" Width="100%" AllowPaging="true"
                                                                OnPageIndexChanging="OnProductsGrid2_PageIndexChanging" CssClass="Nested_ChildGrid">
                                                                <AlternatingRowStyle CssClass="grid-alternate-item" />
                                                                <Columns>
                                                                    <asp:BoundField ItemStyle-Width="50%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                                        DataField="sealno" HeaderText="Seal No" />
                                                                    <asp:BoundField ItemStyle-Width="50%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                                                                        DataField="pickupamount" HeaderText="Pickup Amount" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
    </form>
</body>
</html>
