<%@ Page Language="C#" AutoEventWireup="true"    MaintainScrollPositionOnPostback ="true" ValidateRequest="false" Debug="false"   EnableSessionState="ReadOnly"  EnableEventValidation="false" CodeFile="CDP_StopEntry_New.aspx.cs"
    Inherits="STOPS_CDP_StopEntry_New" %>


<%@ Register Src="~/UserControls/NoPickup.ascx" TagName="Nopickup" TagPrefix="UNP" %>
<%@ Register Src="~/UserControls/CancelPickup.ascx" TagName="CancelPickup" TagPrefix="UCP" %>
<%@ Register Src="~/UserControls/NillPickup.ascx" TagName="NillPickup" TagPrefix="UNILLP" %>
<%@ Register Src="~/UserControls/HeaderDetails.ascx" TagName="HeaderDetails" TagPrefix="UHD" %>
<%@ Register Src="~/UserControls/Pickup_NB.ascx" TagName="Pickup_NB" TagPrefix="UPICKUPNB" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title></title>
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<%--<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />--%>
<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src="../jquery/jquery.ui.timepicker.js"></script>

    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <style type="text/css">
        .Height
        {
            height: 20px;
        }
        .Height1
        {
            height: 25px;
        }
         .modal
        {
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
        
        .center1
        {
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

        .ui-datepicker
        {
            font-size: 8pt !important;
        }
        .err
        {
            color: red;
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
<script type="text/javascript">

   

    function load() {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(jsFunctions);

//        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
//        function EndRequestHandler(sender, args) {
//            if (args.get_error() != undefined) {
//                args.set_errorHandled(true);
//            }
//        }
    }
   
    function ToggleHeader() {

        $('#SearhHeader').hide(); //css("display", "");


    }
   
        $(function () {
           

                $('#<%=txtDtPickup.ClientID %>').datepicker({
                    dateFormat: "dd/mm/yy",
                    showOn: "button",
                    buttonImage: "../Images/calendar.png",
                    buttonImageOnly: true

                });
            
        });

        $(function () {
            $('#<%=txtDepSlipNo.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
       

        $(function () {
            $('#<%=txtScrachCardNo.ClientID %>').keypress(function (e) {
                if (e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtSealNo.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtpickupAmount.ClientID %>').keypress(function (e) {
                if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        
//        function CallCodeBehind() {
//            PageMethods.FillRightGrid('atul',OnSucess);
//        }
//        function OnSucess(response, userContext, methodName) {
//            alert(response);
//        }
        
        
</script>
<body style="background: #a2c1c1" >
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" EnablePartialRendering="true"  runat="server"></ajaxToolkit:ToolkitScriptManager>
  <%--  <asp:ScriptManager ID="ScriptManager1"      runat="server">
    </asp:ScriptManager>--%>
    <div style="height: 600px">
     
        <table width="100%" border="0" style="height: 600px">
         <tr>
                        <td colspan="6" align="left" bgcolor="#8caee1" valign="top">
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial" color="blue" 
                                size="2">&nbsp;<a href="../Default.aspx" title="Home">Home</a></font>&nbsp;
                                 <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="StopEntry.aspx" title="Stop Entry">Stop Entry</a></font>
                        </td>
                       
                    </tr>
            <tr>
                <td colspan="6">
                    <table width="100%" id="SearhHeader" border="0">
                        <tr style="height: 15px" class="Height">
                            <%--background:#E3F9F9;--%>
                            <td valign="middle" width="16%">
                                Branch:
                            </td>
                            <td valign="middle" width="16%">
                                Bill Cust:
                            </td>
                            <td valign="middle" width="16%">
                                Customer :
                            </td>
                            <td valign="middle" width="16%">
                                Date of Pickup :
                            </td>
                            <td valign="middle" width="16%">
                                Route No :
                            </td>
                            <td valign="middle" width="20%">
                                Stop Name :
                            </td>
                        </tr>
                        <tr style="height: 15px" class="Height">
                            <td valign="middle" width="16%">
                                <asp:DropDownList ID="ddlBranch" runat="server" Height="22px" AutoPostBack="true"  Width="124px" 
                                    onselectedindexchanged="ddlBranch_SelectedIndexChanged">
                                </asp:DropDownList>
                            </td>
                            <td valign="middle" width="16%">
                               
                                        <asp:DropDownList ID="ddlBillingCustomer" AutoPostBack="true" Height="22px" runat="server"
                                            Width="162px" OnSelectedIndexChanged="ddlBillingCustomer_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        
                            </td>
                            <td valign="middle" width="16%">
                                 
                                <asp:UpdatePanel ID="UpdatePanelddlCustomer" runat="server">
                                    <ContentTemplate>
                                <asp:DropDownList ID="ddlCustomer" Width="157px" runat="server" Height="22px">
                                </asp:DropDownList>
                                  </ContentTemplate>
                                    <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID ="ddlBillingCustomer" EventName ="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td valign="middle" width="16%">
                         
                                <asp:TextBox ID="txtDtPickup" runat="server" AutoPostBack="true" Width="94px" OnTextChanged="txtDtPickup_TextChanged"></asp:TextBox>
                               
                            </td>
                            <td valign="middle" width="16%">
                                <asp:UpdatePanel ID="UpdatePanelddlRouteNo" runat="server">
                                    <ContentTemplate>
                                <asp:DropDownList ID="ddlRouteNo" Height="22px" runat="server" Width="151px">
                                   <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                                 </ContentTemplate>
                                <Triggers>
                                <asp:AsyncPostBackTrigger ControlID ="txtDtPickup" EventName ="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID ="ddlBranch" EventName ="SelectedIndexChanged"/>
                                </Triggers>
                                </asp:UpdatePanel> 
                            </td>
                            <td valign="middle" width="20%">
                                <asp:TextBox ID="txtStopName" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 8px" class="Height">
                            <%--background:#E3F9F9;--%>
                            <td valign="middle" width="16%">
                                Dep-Slip No:
                            </td>
                            <td valign="middle" width="16%">
                                Scratch Card No :
                            </td>
                            <td valign="middle" width="16%">
                                Seal No :
                            </td>
                            <td valign="middle" width="16%">
                                Pickup Amount :
                            </td>
                        </tr>
                        <tr style="height: 8px" class="Height">
                            <td valign="middle" width="16%">
                                <asp:TextBox ID="txtDepSlipNo" runat="server" Width="100px"></asp:TextBox>
                            </td>
                            <td valign="middle" width="16%">
                                <asp:TextBox ID="txtScrachCardNo" Width="100px" runat="server"></asp:TextBox>
                            </td>
                            <td valign="middle" width="16%">
                                <asp:TextBox ID="txtSealNo" Width="100px" runat="server"></asp:TextBox>
                            </td>
                            <td valign="middle" width="16%">
                                <asp:TextBox ID="txtpickupAmount" Width="100px" runat="server"></asp:TextBox>
                            </td>
                            <td valign="middle" align="left" colspan="2" width="36%">
                         
                                <asp:Button ID="btnstopnames" runat="server" Text="Search"  OnClick="btnstopnames_Click" />
                               

                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="background: #E3F9F9" class="Height1">
                <td width="16%">
                    Stop Names:
                </td>
                <td width="32%">
                  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                    <asp:RadioButtonList ID="rdbPickupType"  AutoPostBack="true" RepeatDirection="Horizontal"
                        runat="server" OnSelectedIndexChanged="rdbPickupType_SelectedIndexChanged">
                        <asp:ListItem Text="Pick Up"  Value="P"></asp:ListItem>
                        <asp:ListItem Text="Nill Pick Up" Value="NillP"></asp:ListItem>
                        <asp:ListItem Text="No Pick Up" Value="NOP"></asp:ListItem>
                        <asp:ListItem Text="Cancel Pick Up" Value="CP"></asp:ListItem>
                    </asp:RadioButtonList>
                        </ContentTemplate>
                      
                        </asp:UpdatePanel> 
                </td>
                <td width="10%">
                    <asp:Label ID="lblStopName1" runat="server" Text="StopName:"></asp:Label>
                   <asp:UpdatePanel ID="UpdatePane2" runat="server">
                                    <ContentTemplate>
                                     <asp:Label
                        ID="lblStopName2" runat="server" Text=""></asp:Label>
                        </ContentTemplate>
                      
                        </asp:UpdatePanel> 
                </td>
                <td width="15%">
                    <asp:Label ID="lblCustomer" runat="server" Text="Customer:"></asp:Label>
                    <asp:UpdatePanel ID="UpdatePan2" runat="server">
                                    <ContentTemplate>
                    <asp:Label
                        ID="lblCustomer2" runat="server" Text=""></asp:Label>
                         </ContentTemplate>
                      
                        </asp:UpdatePanel> 
                </td>
                <td width="15%">
                    <asp:Label ID="lblBillCust" runat="server" Text="Bill Cust:"></asp:Label>
                          <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                    <asp:Label ID="lblBillCust2" runat="server" Text=""></asp:Label>
                         </ContentTemplate>
                      
                        </asp:UpdatePanel> 
                </td>
                <td width="12%">
                    <asp:Label ID="lblStopDesc" runat="server" Text="StopDesc"></asp:Label>
                        <asp:UpdatePanel ID="UpdatePan3" runat="server">
                                    <ContentTemplate>
                    <asp:Label
                        ID="lblStopDesc2"  runat="server" Text=""></asp:Label>
                         </ContentTemplate>
                      
                        </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="background: #E3F9F9">
                <td valign="top" width="16%">
                
                    <div style="width: 220px; max-height: 450px; overflow: auto">
                         <asp:UpdatePanel ID="UpdatePanelGrid" runat="server">
                                    <ContentTemplate>
                                    <%--  <asp:Repeater ID="GridStopName1"  runat="server" 
                                            onitemcommand="GridStopName1_ItemCommand" >
                                         <HeaderTemplate>
                                            <table style=" border:1px solid #df5015; width:500px" cellpadding="0">
                                                <tr style="background-color:#df5015; color:White">
                                                   <th>Select</th>
                                                   <th>Stop name</th>
                                                   <th>Total Amount</th>
                                                   <th>Client Code</th>
                                                   <th>SubCustCode</th>
                                                   <th>PickupTypeNew</th>
                                                   <th>Route No</th>
                                                   <th>ServiceType</th>
                                                  </tr>
                                         </HeaderTemplate>
                                         <ItemTemplate>
                                            <tr runat="server" id="row">
                                             <td>
                                          
                                          <asp:LinkButton ID="btnselect" runat="server" CommandArgument = '<%# Container.ItemIndex  %>' CommandName="Select">Select</asp:LinkButton>
                                            </td>
                                            <td>
                                            <asp:HiddenField ID="hdndailyrunstopid" Value='<%# Eval("dailyrunstopid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstopid" Value='<%# Eval("stopid") %>' runat="server" />
                                        <asp:HiddenField ID="hdncdpid" Value='<%# Eval("cdpid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnrundate" Value='<%# Eval("rundate") %>' runat="server" />
                                        <asp:HiddenField ID="hdnsrvicetypeid" Value='<%# Eval("srvicetypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdndrservicetypeid" Value='<%# Eval("drservicetypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnoperator" Value='<%# Eval("operator") %>' runat="server" />
                                        <asp:HiddenField ID="hdnisamtrequired" Value='<%# Eval("isamtrequired") %>' runat="server" />
                                        <asp:HiddenField ID="hdnaddedit" Value='<%# Eval("addedit") %>' runat="server" />
                                        <asp:HiddenField ID="hdncdpsealid" Value='<%# Eval("cdpsealid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnsealno" Value='<%# Eval("sealno") %>' runat="server" />
                                        <asp:HiddenField ID="hdnpickuptype" Value='<%# Eval("pickuptype") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstatusid" Value='<%# Eval("statusid") %>' runat="server" />
                                        <asp:HiddenField ID="hdndepslipno" Value='<%# Eval("depslipno") %>' runat="server" />
                                        <asp:HiddenField ID="hdncustomer" Value='<%# Eval("customer") %>' runat="server" />
                                        <asp:HiddenField ID="hdnbillingcustomer" Value='<%# Eval("billingcustomer") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstopdesc" Value='<%# Eval("stopdesc") %>' runat="server" />
                                        <asp:HiddenField ID="hdnUniqueCode" Value='<%# Eval("UniqueCode") %>' runat="server" />
                                        <asp:HiddenField ID="hdndailyrunid" Value='<%# Eval("dailyrunid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnvehicleid" Value='<%# Eval("vehicleid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnarrivaltime" Value='<%# Eval("arrivaltime") %>' runat="server" />
                                        <asp:HiddenField ID="hdndeparturetime" Value='<%# Eval("departuretime") %>' runat="server" />
                                        <asp:HiddenField ID="hdnKm" Value='<%# Eval("km") %>' runat="server" />
                                        <asp:HiddenField ID="hdnlibamount" Value='<%# Eval("libamount") %>' runat="server" />
                                        <asp:HiddenField ID="hdnkmout" Value='<%# Eval("kmout") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstarttime" Value='<%# Eval("starttime") %>' runat="server" />
                                        <asp:HiddenField ID="hdnisclose" Value='<%# Eval("isclose") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstoptypeid" Value='<%# Eval("stoptypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnbilltocustomerid" Value='<%# Eval("billtocustomerid") %>'
                                            runat="server" />
                                        <asp:HiddenField ID="hdnburial_id" Value='<%# Eval("burial_id") %>' runat="server" />
                                        <asp:HiddenField ID="hdnburialaccountid" Value='<%# Eval("burialaccountid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnburialbankbranchid" Value='<%# Eval("burialbankbranchid") %>'
                                            runat="server" />
                                        <asp:Label ID="lblStopName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("stopname") %>'></asp:Label>
                                    
                                            </td>
                                            <td>
                                        <asp:Label ID="lblTotalAmt" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickupamount","{0:n}") %>'></asp:Label>
                                            </td>
                                            <td>
                                               <asp:Label ID="lblClientCodeID" Visible="false" runat="server" CssClass="normalTextBigBold"
                                            Text='<%# Eval("StopClientCodeId") %>'></asp:Label>
                                               <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>
                                 
                                            </td>
                                            <td>
                                             <asp:Label ID="lblSubCustcodeid" Visible="false" runat="server" CssClass="normalTextBigBold"
                                            Text='<%# Eval("subcustcodeid") %>'></asp:Label>
                                        <asp:Label ID="lblSubcustcode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("subcustcode") %>'></asp:Label>
                                   
                                            </td>
                                            <td>
                                                 <asp:Label ID="lblPickupTypeNew" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickuptypenew") %>'></asp:Label>
                                            </td>
                                            <td>
                                              <asp:Label ID="lblRouteNo" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("routeno") %>'></asp:Label>
                                            </td>
                                            <td>
                                            <asp:Label ID="lblServiceType" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("servicetype") %>'></asp:Label>
                                            </td>
                                            </tr>
                                         </ItemTemplate>
                                         <FooterTemplate>
                                            </table>
                                         </FooterTemplate>
                                      </asp:Repeater>--%>
                        <asp:GridView ID="GridStopName" PageSize = "15" AllowPaging="true"  Width="100%" DataKeyNames="cdpid" 
                            HeaderStyle-BackColor="#eeeeee" EnableViewState="true"
                            ShowFooter="true" GridLines="None" AutoGenerateColumns="False" BorderStyle="None"
                            CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                            BorderColor="#ffffff" runat="server" OnRowDataBound="GridStopName_RowDataBound"
                            OnRowCommand="GridStopName_RowCommand" 
                            OnSelectedIndexChanged="GridStopName_SelectedIndexChanged" 
                            onsorting="GridStopName_Sorting" onpageindexchanging="GridStopName_PageIndexChanging">
                            <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                            
                            <PagerStyle CssClass="smlheading"></PagerStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="StopName" SortExpression= "stopname">
                                    <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="8%" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdndailyrunstopid" Value='<%# Eval("dailyrunstopid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstopid" Value='<%# Eval("stopid") %>' runat="server" />
                                        <asp:HiddenField ID="hdncdpid" Value='<%# Eval("cdpid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnrundate" Value='<%# Eval("rundate") %>' runat="server" />
                                        <asp:HiddenField ID="hdnsrvicetypeid" Value='<%# Eval("srvicetypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdndrservicetypeid" Value='<%# Eval("drservicetypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnoperator" Value='<%# Eval("operator") %>' runat="server" />
                                        <asp:HiddenField ID="hdnisamtrequired" Value='<%# Eval("isamtrequired") %>' runat="server" />
                                        <asp:HiddenField ID="hdnaddedit" Value='<%# Eval("addedit") %>' runat="server" />
                                        <asp:HiddenField ID="hdncdpsealid" Value='<%# Eval("cdpsealid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnsealno" Value='<%# Eval("sealno") %>' runat="server" />
                                        <asp:HiddenField ID="hdnpickuptype" Value='<%# Eval("pickuptype") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstatusid" Value='<%# Eval("statusid") %>' runat="server" />
                                        <asp:HiddenField ID="hdndepslipno" Value='<%# Eval("depslipno") %>' runat="server" />
                                        <asp:HiddenField ID="hdncustomer" Value='<%# Eval("customer") %>' runat="server" />
                                        <asp:HiddenField ID="hdnbillingcustomer" Value='<%# Eval("billingcustomer") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstopdesc" Value='<%# Eval("stopdesc") %>' runat="server" />
                                        <asp:HiddenField ID="hdnUniqueCode" Value='<%# Eval("UniqueCode") %>' runat="server" />
                                        <asp:HiddenField ID="hdndailyrunid" Value='<%# Eval("dailyrunid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnvehicleid" Value='<%# Eval("vehicleid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnarrivaltime" Value='<%# Eval("arrivaltime") %>' runat="server" />
                                        <asp:HiddenField ID="hdndeparturetime" Value='<%# Eval("departuretime") %>' runat="server" />
                                        <asp:HiddenField ID="hdnKm" Value='<%# Eval("km") %>' runat="server" />
                                        <asp:HiddenField ID="hdnlibamount" Value='<%# Eval("libamount") %>' runat="server" />
                                        <asp:HiddenField ID="hdnkmout" Value='<%# Eval("kmout") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstarttime" Value='<%# Eval("starttime") %>' runat="server" />
                                        <asp:HiddenField ID="hdnisclose" Value='<%# Eval("isclose") %>' runat="server" />
                                        <asp:HiddenField ID="hdnstoptypeid" Value='<%# Eval("stoptypeid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnbilltocustomerid" Value='<%# Eval("billtocustomerid") %>'
                                            runat="server" />
                                        <asp:HiddenField ID="hdnburial_id" Value='<%# Eval("burial_id") %>' runat="server" />
                                        <asp:HiddenField ID="hdnburialaccountid" Value='<%# Eval("burialaccountid") %>' runat="server" />
                                        <asp:HiddenField ID="hdnburialbankbranchid" Value='<%# Eval("burialbankbranchid") %>'
                                            runat="server" />
                                        <asp:Label ID="lblStopName" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("stopname") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="TotalAmt" SortExpression ="pickupamount">
                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalAmt" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickupamount","{0:n}") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ClientCode" SortExpression ="ClientCode">
                                    <HeaderStyle HorizontalAlign="Left"   ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblClientCodeID" Visible="false" runat="server" CssClass="normalTextBigBold"
                                            Text='<%# Eval("StopClientCodeId") %>'></asp:Label>
                                        <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("ClientCode") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SubCustCode" SortExpression ="subcustcode">
                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                    <asp:Label ID="lblSubCustcodeid" Visible="false" runat="server" CssClass="normalTextBigBold"
                                            Text='<%# Eval("subcustcodeid") %>'></asp:Label>
                                        <asp:Label ID="lblSubcustcode" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("subcustcode") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                              
                                <asp:TemplateField HeaderText="PickupTypeNew" SortExpression ="pickuptypenew">
                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="8" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblPickupTypeNew" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("pickuptypenew") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RouteNo" SortExpression ="routeno">
                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="3" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRouteNo" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("routeno") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ServiceType"  >
                                    <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                        CssClass="grid-header" Width="13%" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblServiceType" runat="server" CssClass="normalTextBigBold" Text='<%# Eval("servicetype") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                         <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server">
                                            <ProgressTemplate>
                                               <div class="modal">
                                                    <div class="center1">
                                                     <asp:Image ID="imgProgress1" ImageUrl="~/Images/progress2.gif" runat="server" />
                                                     </div>
                                                      </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                        </ContentTemplate>
                        <Triggers >
                        <asp:AsyncPostBackTrigger ControlID ="btnstopnames" EventName ="Click" />
              
                       <%-- <asp:PostBackTrigger ControlID ="GridStopName" />--%>
                        </Triggers> 
                        </asp:UpdatePanel> 
                    </div>
                
                </td>
                <td valign="top" align="left" colspan="5" width="84%">
                    <table width="100%" style="height: 445px">
                        <tr align="left" valign="top">
                            <td align="left" valign="top" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanelUSerControl"    runat="server">
                                    <ContentTemplate >
                                <UHD:HeaderDetails ID="UserHeaderdetails"  runat="server" />
                               
                                <UNP:Nopickup ID="UserNoPickup" Visible="false" runat="server" />
                                <UCP:CancelPickup ID="UserCancelPickup" Visible="false" runat="server" />
                                <UNILLP:NillPickup ID="UserNillPickup" Visible="false" runat="server" />
                                  
                                <UPICKUPNB:Pickup_NB ID="UserUPICKUPNB" Visible ="false"  runat="server" />
                                
                                </ContentTemplate>
                                <Triggers >
                                    <asp:PostBackTrigger  ControlID="rdbPickupType" />
                                <asp:AsyncPostBackTrigger ControlID="btnstopnames" EventName ="Click" />
                               <asp:AsyncPostBackTrigger ControlID="GridStopName" EventName ="SelectedIndexChanged" /> 
                         
                              </Triggers>
                                
                                </asp:UpdatePanel> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style ="width:50%" valign="top">
                                <table width="100%" id = "divDepoSLip" runat ="server" >
                                    <tr>
                                        <td align="left">
                                            <asp:Label ID="Label1" CssClass="aaTopHeader" runat="server" Text="Deposit Slip Under this Slip:"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div  runat ="server" style="width: 100%; background:white; height: 150px; overflow: auto">
                                                <asp:UpdatePanel ID="UpdatePanelpickupdetails"  runat="server">
                                    <ContentTemplate >
                                                <asp:GridView ID="GridPickupDetails" Width="100%" 
                                                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                                    ShowFooter="true" AutoGenerateColumns="False" GridLines="None"  
                                                    BorderStyle="None" CellPadding="2"
                                                    CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" 
                                                    AllowSorting="True" BorderColor="#ffffff"
                                                    runat="server" onrowdatabound="GridPickupDetails_RowDataBound" 
                                                    onselectedindexchanged="GridPickupDetails_SelectedIndexChanged">
                                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                                    <RowStyle BackColor ="White" Font-Italic ="true"  />
                                                    <AlternatingRowStyle BackColor ="LightGoldenrodYellow" Font-Italic ="true" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Deposit-Slip No">
                                                            
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDepoSlipNo" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("depslipno") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Scratch Card No">
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="30%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="30%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblScratchCardNo" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("scratchcardno") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Seal No">
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="20%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                 <asp:Label ID="LblCdpidSealId" runat="server" Visible = "false"   CssClass="normalTextSmaller" Text='<%# Eval("cdpsealid") %>'></asp:Label>
                                                                <asp:Label ID="lblSealNo" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("sealno") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="PickupAmount">
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPickupamount" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("DetailPickupAmount","{0:n}") %>'></asp:Label>
                                                            <%--       <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/edit.png" ToolTip="Edit" runat="server" />--%>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                                 </ContentTemplate>
                                <Triggers >
                                 <asp:PostBackTrigger  ControlID="rdbPickupType" />
                                <asp:AsyncPostBackTrigger ControlID="btnstopnames" EventName ="Click" />
                               <asp:AsyncPostBackTrigger ControlID="GridStopName" EventName ="SelectedIndexChanged" /> 
                                <asp:AsyncPostBackTrigger ControlID="GridPickupDetails" EventName="SelectedIndexChanged" />
                              </Triggers>
                                
                                </asp:UpdatePanel> 
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" style ="width:50%" align="left">
                                <table width="100%" id ="DivRouteSheetInfo" runat ="server" >
                                    <tr>
                                        <td align="left">
                                            <asp:Label ID="Label2" runat="server" CssClass="aaTopHeader" Text="Completed Stops in route:"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div style="width: 100%; background:white; height: 150px; overflow:auto">
                                            <asp:UpdatePanel ID="UpdatePanelroutedetails"  runat="server">
                                    <ContentTemplate >
                                                <asp:GridView ID="GridRouteSheetInfoAll" Width="100%" 
                                                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                                    ShowFooter="true" AutoGenerateColumns="False" GridLines="None"  CellPadding="2"
                                                    CellSpacing="0" Font-Names="verdana" BorderWidth="1px" 
                                                    AllowSorting="True" BorderColor="#ffffff"  
                                                    runat="server" onrowdatabound="GridRouteSheetInfoAll_RowDataBound">
                                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                                    <RowStyle BackColor ="White"  Font-Italic ="true"  />
                                                    <AlternatingRowStyle BackColor="LightGoldenrodYellow"  Font-Italic ="true"  />
                                                    <EmptyDataTemplate >
                                                        <asp:Label ID="Label3" runat="server" Text="There is not Record"></asp:Label>
                                                    </EmptyDataTemplate>
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="STOP/ATM" >
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="25%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                            
                                                                <asp:Label ID="lblStop_ATM" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("atmnumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            
                                                            
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Arrival Time" >
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="34%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="34%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbArrivalTime" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("arrivaltime","{0:dd/MM/yyyy hh:mm:ss tt}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Deprture Time" >
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="33%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="33%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDepartureTime" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("DepartureTime","{0:dd/MM/yyyy hh:mm:ss tt}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="KM">
                                                            <HeaderStyle HorizontalAlign="Left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px"
                                                                CssClass="grid-header" Width="8%" VerticalAlign="Middle"></HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblKM" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("km") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                                  </ContentTemplate>
                                <Triggers >
                                    <asp:PostBackTrigger  ControlID="rdbPickupType" />
                                <asp:AsyncPostBackTrigger ControlID="btnstopnames" EventName ="Click" />
                               <asp:AsyncPostBackTrigger ControlID="GridStopName" EventName ="SelectedIndexChanged" /> 
                              
                              </Triggers>
                                
                                </asp:UpdatePanel> 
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
        <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>
    </div>
    </form>
</body>
</html>
